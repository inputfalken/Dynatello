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

    private Func<TReferences, TArgumentReferences, string>? ConditionBuilder { get; init; }

    private RequestExpressions<TArg>? Expressions { get; init; }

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
    )
    {
        ArgumentNullException.ThrowIfNull(condition);

        var combined = ConditionBuilder.And(condition.Checked(nameof(condition)));
        return this with { ConditionBuilder = combined, Expressions = _marshaller.BuildExpressions([combined]) };
    }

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
    /// <exception cref="ArgumentException">A setting from the argument has a value that is not allowed.</exception>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument cannot be converted.</exception>
    public PutItemRequest Build(TArg arg)
    {
        ArgumentNullException.ThrowIfNull(arg);
        var item = _marshaller.Marshall(_item(arg));
        var values = Expressions?.Values(arg);
        var settings = Settings.For(arg);

        return new()
        {
            TableName = _tableName,
            Item = item,
            ConditionExpression = Expressions?[0],
            ExpressionAttributeNames = Expressions?.Names(),
            ExpressionAttributeValues = values,
            ReturnValues = settings.ReturnValues,
            ReturnValuesOnConditionCheckFailure = settings.ReturnValuesOnConditionCheckFailure,
            ReturnConsumedCapacity = settings.ReturnConsumedCapacity,
            ReturnItemCollectionMetrics = settings.ReturnItemCollectionMetrics,
        };
    }

    /// <inheritdoc />
    /// <returns>A task that, when awaited, produces the item selected by <see cref="WriteSettings.ReturnValues"/>, or <see langword="null"/> when there is none.</returns>
    public async Task<T?> SendAsync(TArg arg, CancellationToken cancellationToken)
    {
        var response = await _send(Build(arg), cancellationToken).ConfigureAwait(false);

        return response.Attributes is { Count: > 0 } attributes ? _marshaller.Unmarshall(attributes) : null;
    }
}
