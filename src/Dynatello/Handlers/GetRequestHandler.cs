using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Gets one item, or null when it does not exist. Each step returns a new handler.
/// </summary>
public sealed record GetRequestHandler<T, TArg> : IRequestHandler<TArg, T?>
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

    private GetSettings Settings { get; init; } = new();

    /// <summary>
    /// Changes optional settings, for example <c>x =&gt; x with { ConsistentRead = ... }</c>. Other settings are kept.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public GetRequestHandler<T, TArg> Configure(Func<GetSettings, GetSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = configure(Settings) };
    }

    /// <summary>
    /// Builds the request without sending it.
    /// </summary>
    public GetItemRequest Build(TArg arg) =>
        new()
        {
            TableName = _tableName,
            Key = _key(arg),
            ConsistentRead = Settings.ConsistentRead,
            ReturnConsumedCapacity = Settings.ReturnConsumedCapacity,
        };

    /// <inheritdoc />
    public async Task<T?> Send(TArg arg, CancellationToken cancellationToken)
    {
        var response = await _send(Build(arg), cancellationToken).ConfigureAwait(false);

        return response.Item is { Count: > 0 } item ? _unmarshall(item) : null;
    }
}
