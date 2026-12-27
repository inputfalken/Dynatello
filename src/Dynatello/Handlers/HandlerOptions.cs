using Amazon.DynamoDBv2;

namespace Dynatello;

/// <summary>
/// Provides the client and pipelines that request handlers use. Can be shared between tables.
/// </summary>
public sealed class HandlerOptions
{
    /// <summary>
    /// Gets or initializes the client that sends the requests.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public required IAmazonDynamoDB AmazonDynamoDB
    {
        get;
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
