using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Provides optional settings for saving, updating or deleting an item. DynamoDB decides the settings that are left out.
/// </summary>
public sealed record WriteSettings
{
    /// <summary>
    /// Gets or initializes which item to return. Sending returns <see langword="null"/> when this is left out or when there is no item to return.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><term><c>ALL_OLD</c></term><description>The item before the request.</description></item>
    /// <item><term><c>ALL_NEW</c></term><description>The item after the update. Not supported by put and delete.</description></item>
    /// <item>
    /// <term><c>UPDATED_OLD</c>, <c>UPDATED_NEW</c></term>
    /// <description>
    /// The updated attributes. Not supported by put and delete. Sending throws after the update when another member is not nullable.
    /// </description>
    /// </item>
    /// </list>
    /// </remarks>
    public ReturnValue? ReturnValues { get; init; }

    /// <summary>
    /// Gets or initializes whether a failed condition returns the existing item in <see cref="ConditionalCheckFailedException.Item"/>.
    /// Set to <c>ALL_OLD</c> to return it.
    /// </summary>
    public ReturnValuesOnConditionCheckFailure? ReturnValuesOnConditionCheckFailure { get; init; }

    /// <summary>
    /// Gets or initializes the level of detail for the consumed capacity, which a pipeline can read from the response.
    /// </summary>
    public ReturnConsumedCapacity? ReturnConsumedCapacity { get; init; }

    /// <summary>
    /// Gets or initializes whether to request item collection metrics, which a pipeline can read from the response.
    /// </summary>
    public ReturnItemCollectionMetrics? ReturnItemCollectionMetrics { get; init; }
}
