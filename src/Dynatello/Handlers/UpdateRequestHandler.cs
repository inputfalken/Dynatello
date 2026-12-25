using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;
using DynamoDBGenerator.Extensions;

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
    private readonly HandlerOptions _options;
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
        _options = options;
        _marshaller = marshaller;
        _update = update;
        _key = key;
    }

    private Func<TReferences, TArgumentReferences, string>? ConditionExpression { get; init; }

    private WriteSettings Settings { get; init; } = new();

    /// <summary>
    /// Requires <paramref name="condition"/> to be true for the existing item. Several conditions are combined with AND.
    /// </summary>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Condition(
        Func<TReferences, TArgumentReferences, string> condition
    ) => this with { ConditionExpression = ConditionExpression.And(condition) };

    /// <summary>
    /// Changes optional settings, for example <c>x =&gt; x with { ReturnValues = ... }</c>. Other settings are kept.
    /// </summary>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<WriteSettings, WriteSettings> configure) =>
        this with { Settings = configure(Settings) };

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    public UpdateItemRequest Build(TArg arg)
    {
        var expression = ConditionExpression is null
            ? _marshaller.ToAttributeExpression(arg, _update)
            : _marshaller.ToAttributeExpression(arg, _update, ConditionExpression);

        return new()
        {
            TableName = _tableName,
            Key = _key(arg),
            UpdateExpression = expression.Expressions[0],
            ConditionExpression = ConditionExpression is null ? null : expression.Expressions[1],
            ExpressionAttributeNames = expression.Names.NullIfEmpty(),
            ExpressionAttributeValues = expression.Values.NullIfEmpty(),
            ReturnValues = Settings.ReturnValues,
            ReturnValuesOnConditionCheckFailure = Settings.ReturnValuesOnConditionCheckFailure,
            ReturnConsumedCapacity = Settings.ReturnConsumedCapacity,
            ReturnItemCollectionMetrics = Settings.ReturnItemCollectionMetrics,
        };
    }

    /// <inheritdoc />
    public async Task<T?> Send(TArg arg, CancellationToken cancellationToken)
    {
        var response = await _options
            .SendRequest(Build(arg), static (x, y, z) => x.UpdateItemAsync(y, z), cancellationToken)
            .ConfigureAwait(false);

        return response.Attributes is { Count: > 0 } attributes ? _marshaller.Unmarshall(attributes) : null;
    }
}
