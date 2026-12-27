using Amazon.DynamoDBv2;

namespace Dynatello;

/// <summary>
/// Provides optional settings for a query. DynamoDB decides the settings that are left out.
/// </summary>
public sealed record QuerySettings
{
    /// <summary>
    /// Gets or initializes the maximum number of items to evaluate per page, called Limit in DynamoDB.
    /// </summary>
    /// <remarks>
    /// <see cref="IDynamoRequestHandler{TArg, T}.SendAsync"/> still reads all pages, so a small page mainly helps
    /// <see cref="IQueryRequestHandler{TArg, T}.SendPageAsync"/> or a stream that stops early.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is less than 1.</exception>
    public int? PageSize
    {
        get;
        init => field = value is < 1
            ? throw new ArgumentOutOfRangeException(nameof(value), value, "A page must have room for at least 1 item.")
            : value;
    }

    /// <summary>
    /// Gets or initializes a value that indicates whether strongly consistent reads are used. The default is eventually consistent reads.
    /// Global secondary indexes do not support strongly consistent reads.
    /// </summary>
    public bool? ConsistentRead { get; init; }

    /// <summary>
    /// Gets or initializes a value that indicates whether items are sorted by range key in ascending order. The default is <see langword="true"/>.
    /// </summary>
    public bool? ScanIndexForward { get; init; }

    /// <summary>
    /// Gets or initializes the attributes to return.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The value is <c>COUNT</c>, which returns no items, or <c>SPECIFIC_ATTRIBUTES</c>, which needs the names of the attributes.
    /// </exception>
    public Select? Select
    {
        get;
        init
        {
            if (value == Amazon.DynamoDBv2.Select.COUNT)
                throw new ArgumentOutOfRangeException(nameof(value), value, "To count items, set COUNT on the request from Build, send it with the client and add up every page.");

            if (value == Amazon.DynamoDBv2.Select.SPECIFIC_ATTRIBUTES)
                throw new ArgumentOutOfRangeException(nameof(value), value, "To return only some attributes, set ProjectionExpression on the request in a pipeline.");

            field = value;
        }
    }

    /// <summary>
    /// Gets or initializes the level of detail for the consumed capacity, which a pipeline can read from the response.
    /// </summary>
    public ReturnConsumedCapacity? ReturnConsumedCapacity { get; init; }
}
