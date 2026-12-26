using Amazon.DynamoDBv2;

namespace Dynatello;

/// <summary>
/// Provides the client and pipelines that request handlers use. Can be shared between tables.
/// </summary>
public sealed class HandlerOptions
{
    // PublicationOnly retries when creating the client fails, instead of caching the exception.
    private static readonly Lazy<AmazonDynamoDBClient> DefaultClient = new(
        () => new AmazonDynamoDBClient(),
        LazyThreadSafetyMode.PublicationOnly
    );

    /// <summary>
    /// Gets or initializes the client that sends the requests. Defaults to a shared <see cref="AmazonDynamoDBClient"/> created on first use.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public IAmazonDynamoDB AmazonDynamoDB
    {
        get => field ?? DefaultClient.Value;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or initializes the pipelines around every request, where the first is the outermost.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public IReadOnlyList<IRequestPipeline> RequestPipelines
    {
        get;
        init => field = [.. value ?? throw new ArgumentNullException(nameof(value))];
    } = [];
}
