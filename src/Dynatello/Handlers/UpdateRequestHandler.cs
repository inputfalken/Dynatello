using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Updates one item. Each step returns a new handler.
/// </summary>
/// <typeparam name="T">The type of the item.</typeparam>
/// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
/// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
/// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
public sealed record UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> : IDynamoRequestHandler<TArg, T?>
    where T : class
    where TReferences : IAttributeExpressionNameTracker
    where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
{
    private readonly string _tableName;
    private readonly Func<UpdateItemRequest, CancellationToken, Task<UpdateItemResponse>> _send;
    private readonly IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> _marshaller;
    private readonly Func<TArg, Dictionary<string, AttributeValue>> _key;

    internal UpdateRequestHandler(
        string tableName,
        HandlerOptions options,
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        ExpressionFunction<TArg, TReferences, TArgumentReferences> update,
        Func<TArg, Dictionary<string, AttributeValue>> key
    )
    {
        _tableName = tableName;
        _send = options.Sender<UpdateItemRequest, UpdateItemResponse>(static (x, y, z) => x.UpdateItemAsync(y, z));
        _marshaller = marshaller;
        _key = key;
        Expressions = new(marshaller, update);
    }

    private ExpressionBuilder<T, TArg, TReferences, TArgumentReferences> Expressions { get; init; }

    private bool ItemMustExist { get; init; }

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
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Condition(
        Func<TReferences, TArgumentReferences, FormattableString> condition
    ) => this with { Expressions = Expressions.And(new(condition, nameof(condition))) };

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
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Condition(
        Func<TReferences, TArgumentReferences, TArg, FormattableString> condition
    ) => this with { Expressions = Expressions.And(new(condition, nameof(condition))) };

    /// <summary>
    /// Requires the item to exist, so that the update cannot create an incomplete item. Can be combined with conditions.
    /// </summary>
    /// <remarks>
    /// Sending throws a <see cref="ConditionalCheckFailedException"/> when the item does not exist.
    /// </remarks>
    /// <returns>A new handler that only updates an existing item.</returns>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> MustExist() => this with { ItemMustExist = true };

    /// <summary>
    /// Changes optional settings, for example <c>x => x with { ReturnValues = ReturnValue.ALL_OLD }</c>. Other settings are kept.
    /// </summary>
    /// <param name="configure">A function that returns the changed settings.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<WriteSettings, WriteSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure(configure) };
    }

    /// <summary>
    /// Changes optional settings based on the argument, for example <c>(x, arg) => x with { ReturnValues = arg.ReturnItem ? ReturnValue.ALL_OLD : null }</c>. Other settings are kept.
    /// </summary>
    /// <remarks>
    /// This function and later <c>Configure</c> functions run for every request, so they must only depend on their parameters.
    /// A value from the argument that is not allowed throws when the request is built or sent.
    /// </remarks>
    /// <param name="configure">A function that returns the changed settings from the earlier settings and the argument.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<WriteSettings, TArg, WriteSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure(configure) };
    }

    /// <summary>
    /// Returns the item as it is after the update. This is the last step, so add <c>MustExist()</c>, conditions and settings before it.
    /// </summary>
    /// <remarks>
    /// Without <c>MustExist()</c>, the update can create an incomplete item. If the item cannot be converted, sending throws, but the change is saved.
    /// </remarks>
    /// <returns>A new handler that returns the updated item.</returns>
    public UpdateReturnNewRequestHandler<T, TArg> ReturnNew()
    {
        var update = Configure(static x => x with { ReturnValues = ReturnValue.ALL_NEW });

        return new(update.Build, update.SendAsync);
    }

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    /// <param name="arg">The argument that the request is built from.</param>
    /// <returns>The request, before any pipeline runs.</returns>
    /// <exception cref="ArgumentException">A function that gets the argument itself returns <see langword="null"/> instead of an expression, puts anything other than names, values and <see cref="FormattableString"/> parts in braces, or returns a setting that is not allowed.</exception>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument cannot be converted.</exception>
    public UpdateItemRequest Build(TArg arg)
    {
        var expressions = Expressions.Build(arg);
        var key = _key(arg);
        if (ItemMustExist)
            expressions = expressions.RequireItem(key);

        var settings = Settings.For(arg);

        return new()
        {
            TableName = _tableName,
            UpdateExpression = expressions.Main,
            ConditionExpression = expressions.Condition,
            ExpressionAttributeNames = expressions.Names,
            ExpressionAttributeValues = expressions.Values,
            Key = key,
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
