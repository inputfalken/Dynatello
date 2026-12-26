using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Optional settings for a query. DynamoDB decides the settings that are left out.
/// </summary>
public sealed record QuerySettings
{
    /// <summary>
    /// The maximum number of items to evaluate per page, called Limit in DynamoDB. <c>Send</c> still reads all pages,
    /// so a small page mainly helps <c>SendPage</c> or a stream that stops early.
    /// </summary>
    public int? PageSize { get; init; }

    /// <inheritdoc cref="QueryRequest.ConsistentRead" />
    public bool? ConsistentRead { get; init; }

    /// <inheritdoc cref="QueryRequest.ScanIndexForward" />
    public bool? ScanIndexForward { get; init; }

    /// <summary>
    /// The attributes to return. <c>COUNT</c> returns no items when the query is sent.
    /// </summary>
    public Select? Select { get; init; }

    /// <summary>
    /// Requests the consumed capacity, which a pipeline can read from the response.
    /// </summary>
    public ReturnConsumedCapacity? ReturnConsumedCapacity { get; init; }
}
