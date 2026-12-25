using System.Runtime.CompilerServices;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;
using DynamoDBGenerator.Extensions;

namespace Dynatello;

/// <summary>
/// Queries items by key. Each step returns a new handler.
/// </summary>
public sealed record QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> : IQueryRequestHandler<TArg, T>
    where TReferences : IAttributeExpressionNameTracker
    where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
{
    private readonly string _tableName;
    private readonly HandlerOptions _options;
    private readonly IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> _marshaller;
    private readonly Func<TReferences, TArgumentReferences, string> _keyCondition;

    internal QueryRequestHandler(
        string tableName,
        HandlerOptions options,
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TReferences, TArgumentReferences, string> keyCondition
    )
    {
        ArgumentNullException.ThrowIfNull(marshaller);
        ArgumentNullException.ThrowIfNull(keyCondition);
        _tableName = tableName;
        _options = options;
        _marshaller = marshaller;
        _keyCondition = keyCondition;
    }

    private Func<TReferences, TArgumentReferences, string>? FilterExpression { get; init; }

    private string? IndexName { get; init; }

    private QuerySettings Settings { get; init; } = new();

    /// <summary>
    /// Leaves out items that do not match, after they are read. Several filters are combined with AND.
    /// </summary>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Filter(
        Func<TReferences, TArgumentReferences, string> filter
    ) => this with { FilterExpression = FilterExpression.And(filter) };

    /// <inheritdoc cref="QueryRequest.IndexName" />
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> OnIndex(string indexName) =>
        this with { IndexName = indexName };

    /// <summary>
    /// Changes optional settings, for example <c>x =&gt; x with { ConsistentRead = ... }</c>. Other settings are kept.
    /// </summary>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<QuerySettings, QuerySettings> configure) =>
        this with { Settings = configure(Settings) };

    /// <summary>
    /// Builds the request for the first page without sending it.
    /// </summary>
    public QueryRequest Build(TArg arg)
    {
        var expression = FilterExpression is null
            ? _marshaller.ToAttributeExpression(arg, _keyCondition)
            : _marshaller.ToAttributeExpression(arg, _keyCondition, FilterExpression);

        return new()
        {
            TableName = _tableName,
            IndexName = IndexName,
            KeyConditionExpression = expression.Expressions[0],
            FilterExpression = FilterExpression is null ? null : expression.Expressions[1],
            ExpressionAttributeNames = expression.Names.NullIfEmpty(),
            ExpressionAttributeValues = expression.Values.NullIfEmpty(),
            Limit = Settings.PageSize,
            ConsistentRead = Settings.ConsistentRead,
            ScanIndexForward = Settings.ScanIndexForward,
            Select = Settings.Select,
            ReturnConsumedCapacity = Settings.ReturnConsumedCapacity,
        };
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<T>> Send(TArg arg, CancellationToken cancellationToken)
    {
        var list = new List<T>();
        await foreach (var page in Pages(arg, cancellationToken).ConfigureAwait(false))
            list.AddRange(page.Select(_marshaller.Unmarshall));

        return list;
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<T> Stream(TArg arg, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var page in Pages(arg, cancellationToken).ConfigureAwait(false))
        foreach (var item in page)
            yield return _marshaller.Unmarshall(item);
    }

    private async IAsyncEnumerable<IEnumerable<Dictionary<string, AttributeValue>>> Pages(
        TArg arg,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var request = Build(arg);
        do
        {
            var response = await _options
                .SendRequest(request, static (x, y, z) => x.QueryAsync(y, z), cancellationToken)
                .ConfigureAwait(false);

            yield return response.Items ?? [];

            request.ExclusiveStartKey = response.LastEvaluatedKey;
        } while (request.ExclusiveStartKey is { Count: > 0 });
    }
}
