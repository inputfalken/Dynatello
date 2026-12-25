using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Optional settings for getting an item. DynamoDB decides the settings that are left out.
/// </summary>
public sealed record GetSettings
{
    /// <inheritdoc cref="GetItemRequest.ConsistentRead" />
    public bool? ConsistentRead { get; init; }

    /// <summary>
    /// Requests the consumed capacity, which a pipeline can read from the response.
    /// </summary>
    public ReturnConsumedCapacity? ReturnConsumedCapacity { get; init; }
}
