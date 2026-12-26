using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Sends a query to DynamoDB and returns every matching item, at once, as a stream or one page at a time.
/// </summary>
public interface IQueryRequestHandler<in TArg, T> : IRequestHandler<TArg, IReadOnlyList<T>>
{
    /// <summary>
    /// Returns the items while they are read. The next page is requested only when it is needed.
    /// </summary>
    public IAsyncEnumerable<T> Stream(TArg arg, CancellationToken cancellationToken);

    /// <summary>
    /// Returns one page, for example to continue in a later call. Set <see cref="QuerySettings.PageSize"/> to limit its size.
    /// </summary>
    /// <param name="arg">The argument of the query, which must be the same for every page.</param>
    /// <param name="startKey">The <see cref="QueryPage{T}.NextKey"/> of the previous page, or null for the first page.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    public Task<QueryPage<T>> SendPage(
        TArg arg,
        IReadOnlyDictionary<string, AttributeValue>? startKey,
        CancellationToken cancellationToken
    );
}
