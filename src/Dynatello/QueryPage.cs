using System.Collections.Immutable;
using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// One page of a query.
/// </summary>
/// <param name="Items">The items of the page. Can be empty even when there are more pages.</param>
/// <param name="NextKey">The key to continue with, or null after the last page. The next page can be empty.</param>
public readonly record struct QueryPage<T>(
    ImmutableArray<T> Items,
    IReadOnlyDictionary<string, AttributeValue>? NextKey
);
