namespace Dynatello;

/// <summary>
/// Sends a query to DynamoDB and returns every matching item, either at once or as a stream.
/// </summary>
public interface IQueryRequestHandler<in TArg, T> : IRequestHandler<TArg, IReadOnlyList<T>>
{
    /// <summary>
    /// Returns the items while they are read. The next page is requested only when it is needed.
    /// </summary>
    public IAsyncEnumerable<T> Stream(TArg arg, CancellationToken cancellationToken);
}
