using System.Runtime.CompilerServices;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Queries items by key. Each step returns a new handler.
/// </summary>
/// <typeparam name="T">The type of the items.</typeparam>
/// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
/// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
/// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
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
        Func<TReferences, TArgumentReferences, FormattableString> keyCondition
    )
    {
        ArgumentNullException.ThrowIfNull(marshaller);
        ArgumentNullException.ThrowIfNull(keyCondition);
        _tableName = tableName;
        _send = options.Sender<QueryRequest, QueryResponse>(static (x, y, z) => x.QueryAsync(y, z));
        _marshaller = marshaller;
        _keyCondition = keyCondition.Checked(nameof(keyCondition));
        Expressions = marshaller.BuildExpressions([_keyCondition]);
    }

    private Func<TReferences, TArgumentReferences, string>? FilterBuilder { get; init; }

    private RequestExpressions<TArg> Expressions { get; init; }

    private string? IndexName { get; init; }

    private RequestSettings<TArg, QuerySettings> Settings { get; init; } = new(new());

    /// <summary>
    /// Leaves out items that do not match, after they are read. Several filters are combined with AND.
    /// </summary>
    /// <remarks>
    /// Items that are left out still consume capacity and count towards <see cref="QuerySettings.PageSize"/>.
    /// </remarks>
    /// <param name="filter">A function that builds the filter from the attribute names and the values of the argument.</param>
    /// <returns>A new handler with the filter.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="filter"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The function returns <see langword="null"/>, or its braces contain anything other than names, values and <see cref="FormattableString"/> parts.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Filter(
        Func<TReferences, TArgumentReferences, FormattableString> filter
    )
    {
        ArgumentNullException.ThrowIfNull(filter);

        var combined = FilterBuilder.And(filter.Checked(nameof(filter)));
        return this with { FilterBuilder = combined, Expressions = _marshaller.BuildExpressions([_keyCondition, combined]) };
    }

    /// <summary>
    /// Queries a local or global secondary index instead of the table.
    /// </summary>
    /// <remarks>
    /// The index must include every member that is not nullable, otherwise the items cannot be converted.
    /// A local index can also return the whole item when <see cref="QuerySettings.Select"/> is <c>ALL_ATTRIBUTES</c>.
    /// </remarks>
    /// <param name="indexName">The name of the index.</param>
    /// <returns>A new handler that queries the index.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="indexName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="indexName"/> is empty.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> OnIndex(string indexName)
    {
        ArgumentException.ThrowIfNullOrEmpty(indexName);

        return this with { IndexName = indexName };
    }

    /// <summary>
    /// Changes optional settings, for example <c>x => x with { ScanIndexForward = false }</c>. Other settings are kept.
    /// </summary>
    /// <param name="configure">A function that returns the changed settings.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<QuerySettings, QuerySettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure(configure) };
    }

    /// <summary>
    /// Changes optional settings based on the argument, for example <c>(x, arg) => x with { PageSize = arg.PageSize }</c>. Other settings are kept.
    /// </summary>
    /// <remarks>
    /// This function and later <c>Configure</c> functions run for every request, so they must only depend on their parameters.
    /// A value from the argument that is not allowed throws when the request is built or sent.
    /// </remarks>
    /// <param name="configure">A function that returns the changed settings from the earlier settings and the argument.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<QuerySettings, TArg, QuerySettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure(configure) };
    }

    /// <summary>
    /// Builds the request for the first page without sending it.
    /// </summary>
    /// <param name="arg">The argument that the request is built from.</param>
    /// <returns>The request for the first page, before any pipeline runs.</returns>
    /// <exception cref="ArgumentException">A setting from the argument has a value that is not allowed.</exception>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument cannot be converted.</exception>
    public QueryRequest Build(TArg arg)
    {
        var values = Expressions.Values(arg);
        var settings = Settings.For(arg);

        return new()
        {
            TableName = _tableName,
            IndexName = IndexName,
            KeyConditionExpression = Expressions[0],
            FilterExpression = FilterBuilder is null ? null : Expressions[1],
            ExpressionAttributeNames = Expressions.Names(),
            ExpressionAttributeValues = values,
            Limit = settings.PageSize,
            ConsistentRead = settings.ConsistentRead,
            ScanIndexForward = settings.ScanIndexForward,
            Select = settings.Select,
            ReturnConsumedCapacity = settings.ReturnConsumedCapacity,
        };
    }

    /// <inheritdoc />
    /// <returns>A task that, when awaited, produces the matching items from every page, or an empty list when there are none.</returns>
    public async Task<IReadOnlyList<T>> SendAsync(TArg arg, CancellationToken cancellationToken)
    {
        var list = new List<T>();
        await foreach (var page in Pages(arg, cancellationToken).ConfigureAwait(false))
            list.AddRange(page.Select(_marshaller.Unmarshall));

        return list;
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<T> StreamAsync(TArg arg, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var page in Pages(arg, cancellationToken).ConfigureAwait(false))
        foreach (var item in page)
            yield return _marshaller.Unmarshall(item);
    }

    /// <inheritdoc />
    public async Task<QueryPage<T>> SendPageAsync(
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
