using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Gets one item, or <see langword="null"/> when it does not exist. Each step returns a new handler.
/// </summary>
/// <typeparam name="T">The type of the item.</typeparam>
/// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
public sealed record GetRequestHandler<T, TArg> : IDynamoRequestHandler<TArg, T?>
    where T : class
{
    private readonly string _tableName;
    private readonly Func<GetItemRequest, CancellationToken, Task<GetItemResponse>> _send;
    private readonly Func<TArg, Dictionary<string, AttributeValue>> _key;
    private readonly Func<Dictionary<string, AttributeValue>, T> _unmarshall;

    internal GetRequestHandler(
        string tableName,
        HandlerOptions options,
        Func<TArg, Dictionary<string, AttributeValue>> key,
        Func<Dictionary<string, AttributeValue>, T> unmarshall
    )
    {
        _tableName = tableName;
        _send = options.Sender<GetItemRequest, GetItemResponse>(static (x, y, z) => x.GetItemAsync(y, z));
        _key = key;
        _unmarshall = unmarshall;
    }

    private RequestSettings<TArg, GetSettings> Settings { get; init; } = new(new());

    /// <summary>
    /// Changes optional settings, for example <c>x => x with { ConsistentRead = true }</c>. Other settings are kept.
    /// </summary>
    /// <param name="configure">A function that returns the changed settings.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public GetRequestHandler<T, TArg> Configure(Func<GetSettings, GetSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure(configure) };
    }

    /// <summary>
    /// Changes optional settings based on the argument, for example <c>(x, arg) => x with { ConsistentRead = arg.MustBeLatest }</c>. Other settings are kept.
    /// </summary>
    /// <remarks>
    /// This function and later <c>Configure</c> functions run for every request, so they must only depend on their parameters.
    /// </remarks>
    /// <param name="configure">A function that returns the changed settings from the earlier settings and the argument.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public GetRequestHandler<T, TArg> Configure(Func<GetSettings, TArg, GetSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure(configure) };
    }

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    /// <param name="arg">The argument that the request is built from.</param>
    /// <returns>The request, before any pipeline runs.</returns>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument cannot be converted.</exception>
    public GetItemRequest Build(TArg arg)
    {
        var key = _key(arg);
        var settings = Settings.For(arg);

        return new()
        {
            TableName = _tableName,
            Key = key,
            ConsistentRead = settings.ConsistentRead,
            ReturnConsumedCapacity = settings.ReturnConsumedCapacity,
        };
    }

    /// <inheritdoc />
    /// <returns>A task that, when awaited, produces the item, or <see langword="null"/> when it does not exist.</returns>
    public async Task<T?> SendAsync(TArg arg, CancellationToken cancellationToken)
    {
        var response = await _send(Build(arg), cancellationToken).ConfigureAwait(false);

        return response.Item is { Count: > 0 } item ? _unmarshall(item) : null;
    }
}
