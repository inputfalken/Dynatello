using Amazon.DynamoDBv2;

namespace Dynatello;

/// <summary>
/// Provides optional settings for getting an item. DynamoDB decides the settings that are left out.
/// </summary>
public sealed record GetSettings
{
    /// <summary>
    /// Gets or initializes a value that indicates whether strongly consistent reads are used. The default is eventually consistent reads.
    /// </summary>
    public bool? ConsistentRead { get; init; }

    /// <summary>
    /// Gets or initializes the level of detail for the consumed capacity, which a pipeline can read from the response.
    /// </summary>
    public ReturnConsumedCapacity? ReturnConsumedCapacity { get; init; }
}
