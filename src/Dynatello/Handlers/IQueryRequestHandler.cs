using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Defines a handler that sends a query to DynamoDB and returns the matching items, all at once, as a stream or one page at a time.
/// </summary>
/// <typeparam name="TArg">The type of the argument that the query is built from.</typeparam>
/// <typeparam name="T">The type of the items.</typeparam>
public interface IQueryRequestHandler<in TArg, T> : IDynamoRequestHandler<TArg, IReadOnlyList<T>>
{
    /// <summary>
    /// Returns the items while they are read. The next page is requested only when it is needed.
    /// </summary>
    /// <remarks>
    /// Stopping early can still read a whole page. To get only the first items, add <c>Take</c> to the query instead.
    /// </remarks>
    /// <param name="arg">The argument that the query is built from.</param>
    /// <param name="cancellationToken">The token that cancels the query.</param>
    /// <returns>The matching items from every page.</returns>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument or an item cannot be converted.</exception>
    public IAsyncEnumerable<T> StreamAsync(TArg arg, CancellationToken cancellationToken);

    /// <summary>
    /// Returns one page, for example to continue in a later call. Set <see cref="QuerySettings.PageSize"/> to limit its size.
    /// </summary>
    /// <param name="arg">The argument of the query, which must be the same for every page. Only the page size may change.</param>
    /// <param name="startKey">The <see cref="QueryPage{T}.NextKey"/> of the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">The token that cancels the request.</param>
    /// <returns>A task that, when awaited, produces the page.</returns>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument or an item cannot be converted.</exception>
    public Task<QueryPage<T>> SendPageAsync(
        TArg arg,
        IReadOnlyDictionary<string, AttributeValue>? startKey,
        CancellationToken cancellationToken
    );
}
