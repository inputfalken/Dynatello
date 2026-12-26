using System.Runtime.CompilerServices;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Queries items by key. Each step returns a new handler.
/// </summary>
public sealed record QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> : IQueryRequestHandler<TArg, T>
    where TReferences : IAttributeExpressionNameTracker
    where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
{
    private readonly string _tableName;
    private readonly Func<QueryRequest, CancellationToken, Task<QueryResponse>> _send;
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
        _send = options.Sender<QueryRequest, QueryResponse>(static (x, y, z) => x.QueryAsync(y, z));
        _marshaller = marshaller;
        _keyCondition = keyCondition;
        Expressions = marshaller.BuildExpressions([keyCondition]);
    }

    private Func<TReferences, TArgumentReferences, string>? FilterBuilder { get; init; }

    private RequestExpressions<TArg> Expressions { get; init; }

    private string? IndexName { get; init; }

    private QuerySettings Settings { get; init; } = new();

    /// <summary>
    /// Leaves out items that do not match, after they are read. Several filters are combined with AND.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="filter"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Filter(
        Func<TReferences, TArgumentReferences, string> filter
    )
    {
        ArgumentNullException.ThrowIfNull(filter);

        var combined = FilterBuilder.And(filter);
        return this with { FilterBuilder = combined, Expressions = _marshaller.BuildExpressions([_keyCondition, combined]) };
    }

    /// <inheritdoc cref="QueryRequest.IndexName" />
    /// <exception cref="ArgumentNullException"><paramref name="indexName"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> OnIndex(string indexName)
    {
        ArgumentNullException.ThrowIfNull(indexName);

        return this with { IndexName = indexName };
    }

    /// <summary>
    /// Changes optional settings, for example <c>x =&gt; x with { ConsistentRead = ... }</c>. Other settings are kept.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<QuerySettings, QuerySettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = configure(Settings) };
    }

    /// <summary>
    /// Builds the request for the first page without sending it.
    /// </summary>
    public QueryRequest Build(TArg arg) =>
        new()
        {
            TableName = _tableName,
            IndexName = IndexName,
            KeyConditionExpression = Expressions[0],
            FilterExpression = FilterBuilder is null ? null : Expressions[1],
            ExpressionAttributeNames = Expressions.Names(),
            ExpressionAttributeValues = Expressions.Values(arg),
            Limit = Settings.PageSize,
            ConsistentRead = Settings.ConsistentRead,
            ScanIndexForward = Settings.ScanIndexForward,
            Select = Settings.Select,
            ReturnConsumedCapacity = Settings.ReturnConsumedCapacity,
        };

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

    /// <inheritdoc />
    public async Task<QueryPage<T>> SendPage(
        TArg arg,
        IReadOnlyDictionary<string, AttributeValue>? startKey,
        CancellationToken cancellationToken
    )
    {
        var response = await SendRequest(arg, startKey, cancellationToken).ConfigureAwait(false);

        return new(
            [.. (response.Items ?? []).Select(_marshaller.Unmarshall)],
            response.LastEvaluatedKey is { Count: > 0 } key ? key : null
        );
    }

    private async IAsyncEnumerable<IEnumerable<Dictionary<string, AttributeValue>>> Pages(
        TArg arg,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        Dictionary<string, AttributeValue>? startKey = null;
        do
        {
            var response = await SendRequest(arg, startKey, cancellationToken).ConfigureAwait(false);

            yield return response.Items ?? [];

            startKey = response.LastEvaluatedKey;
        } while (startKey is { Count: > 0 });
    }

    private Task<QueryResponse> SendRequest(
        TArg arg,
        IReadOnlyDictionary<string, AttributeValue>? startKey,
        CancellationToken cancellationToken
    )
    {
        // A pipeline can change the request, so every page gets its own, with its own start key.
        var request = Build(arg);
        request.ExclusiveStartKey = startKey?.ToDictionary(
            x => x.Key,
            // DynamoDB only allows these types in a key.
            x => new AttributeValue { S = x.Value.S, N = x.Value.N, B = x.Value.B is { } bytes ? new(bytes.ToArray()) : null }
        );

        return _send(request, cancellationToken);
    }
}
