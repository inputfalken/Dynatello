using Amazon.DynamoDBv2.Model;

namespace Dynatello;

internal readonly record struct RequestExpressions(
    string? Main,
    string? Condition,
    Dictionary<string, string>? Names,
    Dictionary<string, AttributeValue>? Values
);
