namespace Dynatello;

/// <summary>
/// Defines a handler that sends a request to DynamoDB and returns the converted response.
/// </summary>
/// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
/// <typeparam name="T">The type that the response is converted to.</typeparam>
public interface IDynamoRequestHandler<in TArg, T>
{
    /// <summary>
    /// Sends the request built from <paramref name="arg"/>. Exceptions from the client are not handled.
    /// </summary>
    /// <param name="arg">The argument that the request is built from.</param>
    /// <param name="cancellationToken">The token that cancels the request.</param>
    /// <returns>A task that, when awaited, produces the converted response.</returns>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">
    /// The argument or the response cannot be converted.
    /// </exception>
    public Task<T> SendAsync(TArg arg, CancellationToken cancellationToken);
}
