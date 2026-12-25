using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

internal sealed class RequestExpressions<TArg>(
    IReadOnlyList<string> expressions,
    IReadOnlyDictionary<string, string> names,
    IAttributeExpressionValueTracker<TArg> valueTracker
)
{
    internal string this[int index] => expressions[index];

    // DynamoDB rejects empty names, and a pipeline can change the dictionary, so it is never shared between requests.
    internal Dictionary<string, string>? Names() => names.Count is 0 ? null : new(names);

    // DynamoDB rejects empty values.
    internal Dictionary<string, AttributeValue>? Values(TArg arg)
    {
        var values = new Dictionary<string, AttributeValue>(valueTracker.AccessedValues(arg));

        return values.Count is 0 ? null : values;
    }
}
