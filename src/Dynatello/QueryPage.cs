using System.Collections.Immutable;
using Amazon.DynamoDBv2.Model;

namespace Dynatello;

/// <summary>
/// Represents one page of a query.
/// </summary>
/// <typeparam name="T">The type of the items.</typeparam>
/// <param name="Items">The items of the page. Can be empty even when there are more pages.</param>
/// <param name="NextKey">The key to continue with, or <see langword="null"/> after the last page. The next page can be empty.</param>
public readonly record struct QueryPage<T>(
    ImmutableArray<T> Items,
    IReadOnlyDictionary<string, AttributeValue>? NextKey
)
{
    /// <summary>
    /// Gets or initializes the items of the page. Can be empty even when there are more pages.
    /// </summary>
    public ImmutableArray<T> Items
    {
        get => field.IsDefault ? [] : field;
        init;
    } = Items;
}
