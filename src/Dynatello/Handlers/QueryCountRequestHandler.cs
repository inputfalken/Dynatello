using System.Numerics;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Counts the items that match a query.
/// </summary>
/// <typeparam name="TCount">The type of the number, <see cref="int"/> or <see cref="long"/>.</typeparam>
/// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
public sealed class QueryCountRequestHandler<TCount, TArg> : IDynamoRequestHandler<TArg, TCount>
    where TCount : IBinaryInteger<TCount>
{
    private readonly Func<TArg, QueryRequest> _query;
    private readonly Func<QueryRequest, IReadOnlyDictionary<string, AttributeValue>?, CancellationToken, Task<QueryResponse>> _send;

    internal QueryCountRequestHandler(
        Func<TArg, QueryRequest> query,
        Func<QueryRequest, IReadOnlyDictionary<string, AttributeValue>?, CancellationToken, Task<QueryResponse>> send
    )
    {
        _query = query;
        _send = send;
    }

    /// <summary>
    /// Builds the request for the first page without sending it.
    /// </summary>
    /// <param name="arg">The argument that the request is built from.</param>
    /// <returns>The request for the first page, before any pipeline runs.</returns>
    /// <exception cref="ArgumentException">A function that gets the argument itself returns <see langword="null"/> instead of an expression, puts anything other than names, values and <see cref="FormattableString"/> parts in braces, or returns a setting that is not allowed.</exception>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument cannot be converted.</exception>
    public QueryRequest Build(TArg arg)
    {
        var request = _query(arg);
        request.Select = Select.COUNT;
        request.Limit = null;

        return request;
    }

    /// <returns>A task that, when awaited, produces the number of matching items from every page.</returns>
    /// <inheritdoc />
    /// <exception cref="OverflowException">The number is too large for <typeparamref name="TCount"/>.</exception>
    /// <exception cref="InvalidOperationException">A pipeline or a test client returns a response without <c>Count</c>.</exception>
    public async Task<TCount> SendAsync(TArg arg, CancellationToken cancellationToken)
    {
        var count = TCount.Zero;
        Dictionary<string, AttributeValue>? startKey = null;
        do
        {
            var response = await _send(Build(arg), startKey, cancellationToken).ConfigureAwait(false);
            count = checked(count + TCount.CreateChecked(response.Count ?? throw new InvalidOperationException("The response must have a Count.")));
            startKey = response.LastEvaluatedKey;
        } while (startKey is { Count: > 0 });

        return count;
    }
}
