namespace Dynatello;

/// <summary>
/// Sends a request to DynamoDB and returns the converted response.
/// </summary>
public interface IRequestHandler<in TArg, T>
{
    /// <summary>
    /// Sends the request built from <paramref name="arg"/>. Exceptions from the client are not handled.
    /// </summary>
    public Task<T> Send(TArg arg, CancellationToken cancellationToken);
}
