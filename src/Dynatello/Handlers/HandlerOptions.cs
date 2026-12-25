using Amazon.DynamoDBv2;

namespace Dynatello;

/// <summary>
/// The client and pipelines that request handlers use. Can be shared between tables.
/// </summary>
public sealed class HandlerOptions
{
    // PublicationOnly retries when creating the client fails, instead of caching the exception.
    private static readonly Lazy<AmazonDynamoDBClient> DefaultClient = new(
        () => new AmazonDynamoDBClient(),
        LazyThreadSafetyMode.PublicationOnly
    );
    private readonly IAmazonDynamoDB? _client;
    private readonly IReadOnlyList<IRequestPipeline> _pipelines = [];

    /// <summary>
    /// The client that sends the requests. Defaults to a shared <see cref="AmazonDynamoDBClient"/> created on first use.
    /// </summary>
    public IAmazonDynamoDB AmazonDynamoDB
    {
        get => _client ?? DefaultClient.Value;
        init => _client = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The pipelines around every request, where the first is the outermost.
    /// </summary>
    public IReadOnlyList<IRequestPipeline> RequestPipelines
    {
        get => _pipelines;
        init => _pipelines = [.. value];
    }
}
