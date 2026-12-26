using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Updates one item. Each step returns a new handler.
/// </summary>
public sealed record UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> : IRequestHandler<TArg, T?>
    where T : class
    where TReferences : IAttributeExpressionNameTracker
    where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
{
    private readonly string _tableName;
    private readonly Func<UpdateItemRequest, CancellationToken, Task<UpdateItemResponse>> _send;
    private readonly IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> _marshaller;
    private readonly Func<TReferences, TArgumentReferences, string> _update;
    private readonly Func<TArg, Dictionary<string, AttributeValue>> _key;

    internal UpdateRequestHandler(
        string tableName,
        HandlerOptions options,
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TReferences, TArgumentReferences, string> update,
        Func<TArg, Dictionary<string, AttributeValue>> key
    )
    {
        ArgumentNullException.ThrowIfNull(update);
        _tableName = tableName;
        _send = options.Sender<UpdateItemRequest, UpdateItemResponse>(static (x, y, z) => x.UpdateItemAsync(y, z));
        _marshaller = marshaller;
        _update = update;
        _key = key;
        Expressions = marshaller.BuildExpressions([update]);
    }

    private Func<TReferences, TArgumentReferences, string>? ConditionBuilder { get; init; }

    private RequestExpressions<TArg> Expressions { get; init; }

    private WriteSettings Settings { get; init; } = new();

    /// <summary>
    /// Requires <paramref name="condition"/> to be true for the existing item. Several conditions are combined with AND.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="condition"/> is <see langword="null"/>.</exception>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Condition(
        Func<TReferences, TArgumentReferences, string> condition
    )
    {
        ArgumentNullException.ThrowIfNull(condition);

        var combined = ConditionBuilder.And(condition);
        return this with { ConditionBuilder = combined, Expressions = _marshaller.BuildExpressions([_update, combined]) };
    }

    /// <summary>
    /// Changes optional settings, for example <c>x =&gt; x with { ReturnValues = ... }</c>. Other settings are kept.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<WriteSettings, WriteSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = configure(Settings) };
    }

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    public UpdateItemRequest Build(TArg arg) =>
        new()
        {
            TableName = _tableName,
            UpdateExpression = Expressions[0],
            ConditionExpression = ConditionBuilder is null ? null : Expressions[1],
            ExpressionAttributeNames = Expressions.Names(),
            ExpressionAttributeValues = Expressions.Values(arg),
            Key = _key(arg),
            ReturnValues = Settings.ReturnValues,
            ReturnValuesOnConditionCheckFailure = Settings.ReturnValuesOnConditionCheckFailure,
            ReturnConsumedCapacity = Settings.ReturnConsumedCapacity,
            ReturnItemCollectionMetrics = Settings.ReturnItemCollectionMetrics,
        };

    /// <inheritdoc />
    public async Task<T?> Send(TArg arg, CancellationToken cancellationToken)
    {
        var response = await _send(Build(arg), cancellationToken).ConfigureAwait(false);

        return response.Attributes is { Count: > 0 } attributes ? _marshaller.Unmarshall(attributes) : null;
    }
}
