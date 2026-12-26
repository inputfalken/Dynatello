using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Deletes one item. Each step returns a new handler.
/// </summary>
public sealed record DeleteRequestHandler<T, TArg, TReferences, TArgumentReferences> : IRequestHandler<TArg, T?>
    where T : class
    where TReferences : IAttributeExpressionNameTracker
    where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
{
    private readonly string _tableName;
    private readonly Func<DeleteItemRequest, CancellationToken, Task<DeleteItemResponse>> _send;
    private readonly IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> _marshaller;
    private readonly Func<TArg, Dictionary<string, AttributeValue>> _key;

    internal DeleteRequestHandler(
        string tableName,
        HandlerOptions options,
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TArg, Dictionary<string, AttributeValue>> key
    )
    {
        _tableName = tableName;
        _send = options.Sender<DeleteItemRequest, DeleteItemResponse>(static (x, y, z) => x.DeleteItemAsync(y, z));
        _marshaller = marshaller;
        _key = key;
    }

    private Func<TReferences, TArgumentReferences, string>? ConditionBuilder { get; init; }

    private RequestExpressions<TArg>? Expressions { get; init; }

    private WriteSettings Settings { get; init; } = new();

    /// <summary>
    /// Requires <paramref name="condition"/> to be true for the existing item. Several conditions are combined with AND.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="condition"/> is <see langword="null"/>.</exception>
    public DeleteRequestHandler<T, TArg, TReferences, TArgumentReferences> Condition(
        Func<TReferences, TArgumentReferences, string> condition
    )
    {
        ArgumentNullException.ThrowIfNull(condition);

        var combined = ConditionBuilder.And(condition);
        return this with { ConditionBuilder = combined, Expressions = _marshaller.BuildExpressions([combined]) };
    }

    /// <summary>
    /// Changes optional settings, for example <c>x =&gt; x with { ReturnValues = ... }</c>. Other settings are kept.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public DeleteRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<WriteSettings, WriteSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = configure(Settings) };
    }

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    public DeleteItemRequest Build(TArg arg) =>
        new()
        {
            TableName = _tableName,
            ConditionExpression = Expressions?[0],
            ExpressionAttributeNames = Expressions?.Names(),
            ExpressionAttributeValues = Expressions?.Values(arg),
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
