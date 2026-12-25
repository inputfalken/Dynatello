using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Optional settings for saving, updating or deleting an item. DynamoDB decides the settings that are left out.
/// </summary>
public sealed record WriteSettings
{
    /// <summary>
    /// Selects the item to return. Sending returns null when this is left out or when there is no item to return.
    /// </summary>
    /// <remarks>
    /// Put and delete support only <c>NONE</c> and <c>ALL_OLD</c>. <c>UPDATED_OLD</c> and <c>UPDATED_NEW</c> return only the
    /// updated attributes, so sending throws after the update when another member is not nullable.
    /// </remarks>
    public ReturnValue? ReturnValues { get; init; }

    /// <inheritdoc cref="PutItemRequest.ReturnValuesOnConditionCheckFailure" />
    public ReturnValuesOnConditionCheckFailure? ReturnValuesOnConditionCheckFailure { get; init; }

    /// <summary>
    /// Requests the consumed capacity, which a pipeline can read from the response.
    /// </summary>
    public ReturnConsumedCapacity? ReturnConsumedCapacity { get; init; }

    /// <summary>
    /// Requests item collection metrics, which a pipeline can read from the response.
    /// </summary>
    public ReturnItemCollectionMetrics? ReturnItemCollectionMetrics { get; init; }
}
