using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Saves one item. Each step returns a new handler.
/// </summary>
public sealed record PutRequestHandler<T, TReferences, TArgumentReferences> : IRequestHandler<T, T?>
    where T : class
    where TReferences : IAttributeExpressionNameTracker
    where TArgumentReferences : IAttributeExpressionValueTracker<T>
{
    private readonly string _tableName;
    private readonly Func<PutItemRequest, CancellationToken, Task<PutItemResponse>> _send;
    private readonly IDynamoDBMarshaller<T, T, TReferences, TArgumentReferences> _marshaller;

    internal PutRequestHandler(
        string tableName,
        HandlerOptions options,
        IDynamoDBMarshaller<T, T, TReferences, TArgumentReferences> marshaller
    )
    {
        ArgumentNullException.ThrowIfNull(marshaller);
        _tableName = tableName;
        _send = options.Sender<PutItemRequest, PutItemResponse>(static (x, y, z) => x.PutItemAsync(y, z));
        _marshaller = marshaller;
    }

    private Func<TReferences, TArgumentReferences, string>? ConditionBuilder { get; init; }

    private RequestExpressions<T>? Expressions { get; init; }

    private WriteSettings Settings { get; init; } = new();

    /// <summary>
    /// Requires <paramref name="condition"/> to be true for the existing item. Several conditions are combined with AND.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="condition"/> is <see langword="null"/>.</exception>
    public PutRequestHandler<T, TReferences, TArgumentReferences> Condition(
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
    public PutRequestHandler<T, TReferences, TArgumentReferences> Configure(Func<WriteSettings, WriteSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = configure(Settings) };
    }

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="arg"/> is <see langword="null"/>.</exception>
    public PutItemRequest Build(T arg) =>
        new()
        {
            TableName = _tableName,
            Item = _marshaller.Marshall(arg),
            ConditionExpression = Expressions?[0],
            ExpressionAttributeNames = Expressions?.Names(),
            ExpressionAttributeValues = Expressions?.Values(arg),
            ReturnValues = Settings.ReturnValues,
            ReturnValuesOnConditionCheckFailure = Settings.ReturnValuesOnConditionCheckFailure,
            ReturnConsumedCapacity = Settings.ReturnConsumedCapacity,
            ReturnItemCollectionMetrics = Settings.ReturnItemCollectionMetrics,
        };

    /// <inheritdoc />
    public async Task<T?> Send(T arg, CancellationToken cancellationToken)
    {
        var response = await _send(Build(arg), cancellationToken).ConfigureAwait(false);

        return response.Attributes is { Count: > 0 } attributes ? _marshaller.Unmarshall(attributes) : null;
    }
}
