using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;
using DynamoDBGenerator.Extensions;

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
    private readonly HandlerOptions _options;
    private readonly IDynamoDBMarshaller<T, T, TReferences, TArgumentReferences> _marshaller;

    internal PutRequestHandler(
        string tableName,
        HandlerOptions options,
        IDynamoDBMarshaller<T, T, TReferences, TArgumentReferences> marshaller
    )
    {
        ArgumentNullException.ThrowIfNull(marshaller);
        _tableName = tableName;
        _options = options;
        _marshaller = marshaller;
    }

    private Func<TReferences, TArgumentReferences, string>? ConditionExpression { get; init; }

    private WriteSettings Settings { get; init; } = new();

    /// <summary>
    /// Requires <paramref name="condition"/> to be true for the existing item. Several conditions are combined with AND.
    /// </summary>
    public PutRequestHandler<T, TReferences, TArgumentReferences> Condition(
        Func<TReferences, TArgumentReferences, string> condition
    ) => this with { ConditionExpression = ConditionExpression.And(condition) };

    /// <summary>
    /// Changes optional settings, for example <c>x =&gt; x with { ReturnValues = ... }</c>. Other settings are kept.
    /// </summary>
    public PutRequestHandler<T, TReferences, TArgumentReferences> Configure(Func<WriteSettings, WriteSettings> configure) =>
        this with { Settings = configure(Settings) };

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    public PutItemRequest Build(T arg)
    {
        var expression = ConditionExpression is null
            ? null
            : _marshaller.ToAttributeExpression(arg, ConditionExpression);

        return new()
        {
            TableName = _tableName,
            Item = _marshaller.Marshall(arg),
            ConditionExpression = expression?.Expressions[0],
            ExpressionAttributeNames = expression?.Names.NullIfEmpty(),
            ExpressionAttributeValues = expression?.Values.NullIfEmpty(),
            ReturnValues = Settings.ReturnValues,
            ReturnValuesOnConditionCheckFailure = Settings.ReturnValuesOnConditionCheckFailure,
            ReturnConsumedCapacity = Settings.ReturnConsumedCapacity,
            ReturnItemCollectionMetrics = Settings.ReturnItemCollectionMetrics,
        };
    }

    /// <inheritdoc />
    public async Task<T?> Send(T arg, CancellationToken cancellationToken)
    {
        var response = await _options
            .SendRequest(Build(arg), static (x, y, z) => x.PutItemAsync(y, z), cancellationToken)
            .ConfigureAwait(false);

        return response.Attributes is { Count: > 0 } attributes ? _marshaller.Unmarshall(attributes) : null;
    }
}
