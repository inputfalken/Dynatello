using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Saves one item. Each step returns a new handler.
/// </summary>
/// <typeparam name="T">The type of the item.</typeparam>
/// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
/// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
/// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
public sealed record PutRequestHandler<T, TArg, TReferences, TArgumentReferences> : IDynamoRequestHandler<TArg, T?>
    where T : class
    where TReferences : IAttributeExpressionNameTracker
    where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
{
    private readonly string _tableName;
    private readonly Func<PutItemRequest, CancellationToken, Task<PutItemResponse>> _send;
    private readonly IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> _marshaller;
    private readonly Func<TArg, T> _item;

    internal PutRequestHandler(
        string tableName,
        HandlerOptions options,
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TArg, T> item
    )
    {
        ArgumentNullException.ThrowIfNull(marshaller);
        ArgumentNullException.ThrowIfNull(item);
        _tableName = tableName;
        _send = options.Sender<PutItemRequest, PutItemResponse>(static (x, y, z) => x.PutItemAsync(y, z));
        _marshaller = marshaller;
        _item = item;
    }

    private ExpressionBuilder<T, TArg, TReferences, TArgumentReferences>? Expressions { get; init; }

    private RequestSettings<TArg, WriteSettings> Settings { get; init; } = new(new());

    /// <summary>
    /// Requires <paramref name="condition"/> to be true for the existing item. Several conditions are combined with AND.
    /// </summary>
    /// <remarks>
    /// The condition is also checked when no item exists. Sending throws a <see cref="ConditionalCheckFailedException"/> when the condition is false.
    /// </remarks>
    /// <param name="condition">A function that builds the condition from the attribute names and the values of the argument.</param>
    /// <returns>A new handler with the condition.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="condition"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The function returns <see langword="null"/>, or its braces contain anything other than names, values and <see cref="FormattableString"/> parts.</exception>
    public PutRequestHandler<T, TArg, TReferences, TArgumentReferences> Condition(
        Func<TReferences, TArgumentReferences, FormattableString> condition
    ) => With(new(condition, nameof(condition)));

    /// <summary>
    /// Chooses a condition based on the argument, and requires it to be true for the existing item. Several conditions are combined with AND.
    /// </summary>
    /// <remarks>
    /// The function runs for every request, so mistakes in it are only found then. Choose the expression with <c>switch</c>, and never put values of the argument itself in braces.
    /// Read names and values only inside the expression that is returned, because DynamoDB refuses unused ones.
    /// </remarks>
    /// <param name="condition">A function that builds the condition from the attribute names, the values of the argument and the argument itself.</param>
    /// <returns>A new handler with the condition.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="condition"/> is <see langword="null"/>.</exception>
    public PutRequestHandler<T, TArg, TReferences, TArgumentReferences> Condition(
        Func<TReferences, TArgumentReferences, TArg, FormattableString> condition
    ) => With(new(condition, nameof(condition)));

    /// <summary>
    /// Requires that no item with the same key exists, so that the put cannot replace an item.
    /// </summary>
    /// <remarks>
    /// Sending throws a <see cref="ConditionalCheckFailedException"/> when an item with the same key exists.
    /// </remarks>
    /// <returns>A new handler that only saves new items.</returns>
    /// <exception cref="InvalidOperationException"><typeparamref name="T"/> has no partition key.</exception>
    public PutRequestHandler<T, TArg, TReferences, TArgumentReferences> MustBeNew() =>
        // DynamoDB only checks the item with the same whole key, so this also works with a range key.
        Condition(static (db, _) => $"attribute_not_exists({db.PartitionKey})");

    /// <summary>
    /// Changes optional settings, for example <c>x => x with { ReturnValues = ReturnValue.ALL_OLD }</c>. Other settings are kept.
    /// </summary>
    /// <param name="configure">A function that returns the changed settings.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><see cref="WriteSettings.ReturnValues"/> is <c>ALL_NEW</c>, which only updates support.</exception>
    public PutRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<WriteSettings, WriteSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure(x => configure(x).EnsureNotAllNew(nameof(configure))) };
    }

    /// <summary>
    /// Changes optional settings based on the argument, for example <c>(x, arg) => x with { ReturnValues = arg.ReturnItem ? ReturnValue.ALL_OLD : null }</c>. Other settings are kept.
    /// </summary>
    /// <remarks>
    /// This function and later <c>Configure</c> functions run for every request, so they must only depend on their parameters.
    /// A value from the argument that is not allowed, such as <c>ALL_NEW</c>, throws when the request is built or sent.
    /// </remarks>
    /// <param name="configure">A function that returns the changed settings from the earlier settings and the argument.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public PutRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<WriteSettings, TArg, WriteSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure((x, arg) => configure(x, arg).EnsureNotAllNew(nameof(configure))) };
    }

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    /// <param name="arg">The argument that the request is built from.</param>
    /// <returns>The request, before any pipeline runs.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="arg"/> or its item is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A function that gets the argument itself returns <see langword="null"/> instead of an expression, puts anything other than names, values and <see cref="FormattableString"/> parts in braces, or returns a setting that is not allowed.</exception>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument cannot be converted.</exception>
    public PutItemRequest Build(TArg arg)
    {
        ArgumentNullException.ThrowIfNull(arg);
        var item = _marshaller.Marshall(_item(arg));
        var expressions = Expressions?.Build(arg);
        var settings = Settings.For(arg);

        return new()
        {
            TableName = _tableName,
            Item = item,
            ConditionExpression = expressions?.Condition,
            ExpressionAttributeNames = expressions?.Names,
            ExpressionAttributeValues = expressions?.Values,
            ReturnValues = settings.ReturnValues,
            ReturnValuesOnConditionCheckFailure = settings.ReturnValuesOnConditionCheckFailure,
            ReturnConsumedCapacity = settings.ReturnConsumedCapacity,
            ReturnItemCollectionMetrics = settings.ReturnItemCollectionMetrics,
        };
    }

    /// <returns>A task that, when awaited, produces the item selected by <see cref="WriteSettings.ReturnValues"/>, or <see langword="null"/> when there is none.</returns>
    /// <inheritdoc />
    public async Task<T?> SendAsync(TArg arg, CancellationToken cancellationToken)
    {
        var response = await _send(Build(arg), cancellationToken).ConfigureAwait(false);

        return response.Attributes is { Count: > 0 } attributes ? _marshaller.Unmarshall(attributes) : null;
    }

    private PutRequestHandler<T, TArg, TReferences, TArgumentReferences> With(ExpressionFunction<TArg, TReferences, TArgumentReferences> condition) =>
        this with { Expressions = Expressions?.And(condition) ?? new(_marshaller, main: null, condition) };
}
