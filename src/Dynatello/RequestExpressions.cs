using Amazon.DynamoDBv2.Model;

namespace Dynatello;

internal readonly record struct RequestExpressions(
    string? Main,
    string? Condition,
    Dictionary<string, string>? Names,
    Dictionary<string, AttributeValue>? Values
)
{
    internal RequestExpressions RequireItem(Dictionary<string, AttributeValue> key)
    {
        var names = Names ?? [];
        // A member can have any name, so take a placeholder that is free.
        var placeholder = Enumerable.Range(0, names.Count + 1).Select(x => $"#key{x}").First(x => names.ContainsKey(x) is false);

        return this with
        {
            Condition = Condition.And($"attribute_exists({placeholder})"),
            Names = new(names) { [placeholder] = key.Keys.First() },
        };
    }
}
