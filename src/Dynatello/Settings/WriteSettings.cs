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
    /// <item><term><c>ALL_NEW</c></term><description>The item after the update, like <c>ReturnNew()</c>. Not supported by put and delete.</description></item>
    /// </list>
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is <c>UPDATED_OLD</c> or <c>UPDATED_NEW</c>, which only return some of the attributes.</exception>
    public ReturnValue? ReturnValues
    {
        get;
        init => field = value == ReturnValue.UPDATED_OLD || value == ReturnValue.UPDATED_NEW
            ? throw new ArgumentOutOfRangeException(nameof(value), value, "Use ReturnNew() on an update, or ALL_OLD, to return the whole item.")
            : value;
    }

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

    internal WriteSettings EnsureNotAllNew(string paramName) =>
        ReturnValues == ReturnValue.ALL_NEW
            ? throw new ArgumentException("Only updates support ALL_NEW. Use ALL_OLD to return the item before the request.", paramName)
            : this;
}
