using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Updates one item and returns it as it is after the update.
/// </summary>
/// <typeparam name="T">The type of the item.</typeparam>
/// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
public sealed class UpdateReturnNewRequestHandler<T, TArg> : IDynamoRequestHandler<TArg, T>
    where T : class
{
    private readonly Func<TArg, UpdateItemRequest> _build;
    private readonly Func<TArg, CancellationToken, Task<T?>> _send;

    internal UpdateReturnNewRequestHandler(
        Func<TArg, UpdateItemRequest> build,
        Func<TArg, CancellationToken, Task<T?>> send
    )
    {
        _build = build;
        _send = send;
    }

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    /// <param name="arg">The argument that the request is built from.</param>
    /// <returns>The request, before any pipeline runs.</returns>
    /// <exception cref="ArgumentException">A function that gets the argument itself returns <see langword="null"/> instead of an expression, puts anything other than names, values and <see cref="FormattableString"/> parts in braces, or returns a setting that is not allowed.</exception>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument cannot be converted.</exception>
    public UpdateItemRequest Build(TArg arg) => _build(arg);

    /// <returns>A task that, when awaited, produces the item after the update.</returns>
    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The response has no item, for example because the update only removes attributes and the item does not exist.</exception>
    public async Task<T> SendAsync(TArg arg, CancellationToken cancellationToken) =>
        await _send(arg, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("The response has no item. An update that only removes attributes does not create an item, so use MustExist() when it must exist.");
}
