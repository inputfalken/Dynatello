using Amazon.DynamoDBv2;

namespace Dynatello;

/// <summary>
/// Represents the request that passes through the pipelines.
/// </summary>
/// <param name="Request">The request to send. A replacement must have the same type.</param>
/// <param name="CancellationToken">The token that the request is sent with.</param>
public sealed record RequestContext(AmazonDynamoDBRequest Request, CancellationToken CancellationToken);
