using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Returns the first items that match a query.
/// </summary>
/// <typeparam name="T">The type of the items.</typeparam>
/// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
public sealed class QueryTakeRequestHandler<T, TArg> : IDynamoRequestHandler<TArg, IReadOnlyList<T>>
{
    private readonly Func<TArg, QueryRequest> _query;
    private readonly Func<QueryRequest, IReadOnlyDictionary<string, AttributeValue>?, CancellationToken, Task<QueryResponse>> _send;
    private readonly Func<Dictionary<string, AttributeValue>, T> _unmarshall;
    private readonly Func<TArg, int> _count;

    internal QueryTakeRequestHandler(
        Func<TArg, QueryRequest> query,
        Func<QueryRequest, IReadOnlyDictionary<string, AttributeValue>?, CancellationToken, Task<QueryResponse>> send,
        Func<Dictionary<string, AttributeValue>, T> unmarshall,
        Func<TArg, int> count
    )
    {
        _query = query;
        _send = send;
        _unmarshall = unmarshall;
        _count = count;
    }

    /// <summary>
    /// Builds the request for the first page without sending it.
    /// </summary>
    /// <param name="arg">The argument that the request is built from.</param>
    /// <returns>The request for the first page, before any pipeline runs.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The number of items from the argument is less than 1.</exception>
    /// <exception cref="ArgumentException">A function that gets the argument itself returns <see langword="null"/> instead of an expression, puts anything other than names, values and <see cref="FormattableString"/> parts in braces, or returns a setting that is not allowed.</exception>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument cannot be converted.</exception>
    public QueryRequest Build(TArg arg)
    {
        var request = _query(arg);
        request.Limit = CountFor(arg);

        return request;
    }

    /// <returns>A task that, when awaited, produces the first matching items, or an empty list when there are none.</returns>
    /// <inheritdoc />
    public async Task<IReadOnlyList<T>> SendAsync(TArg arg, CancellationToken cancellationToken)
    {
        var request = Build(arg);
        var count = CountFor(arg);
        var factor = 1d;
        var items = new List<T>();
        Dictionary<string, AttributeValue>? startKey = null;
        while (true)
        {
            var response = await _send(request, startKey, cancellationToken).ConfigureAwait(false);
            items.AddRange((response.Items ?? []).Take(count - items.Count).Select(_unmarshall));
            startKey = response.LastEvaluatedKey;
            if (items.Count == count || startKey is not { Count: > 0 })
                return items;

            // A filter can leave items out, so read more each time instead of sending many small requests.
            factor = response.ScannedCount - response.Items?.Count is 0 ? 1 : factor * 2;
            request = _query(arg);
            request.Limit = int.CreateSaturating((count - items.Count) * factor);
        }
    }

    private int CountFor(TArg arg)
    {
        var count = _count(arg);
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);

        return count;
    }
}
