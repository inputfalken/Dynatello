using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

internal static class MarshallerExtensions
{
    internal static Func<TArg, Dictionary<string, AttributeValue>> ComposeKeys<TArg>(
        this IDynamoDBKeyMarshaller source,
        Func<TArg, object> partitionKey,
        Func<TArg, object>? rangeKey
    )
    {
        ArgumentNullException.ThrowIfNull(partitionKey);

        return rangeKey is null
            ? x => source.PartitionKey(partitionKey(x))
            : x => source.Keys(partitionKey(x), rangeKey(x));
    }

    internal static Func<TReferences, TArgumentReferences, string> And<TReferences, TArgumentReferences>(
        this Func<TReferences, TArgumentReferences, string>? first,
        Func<TReferences, TArgumentReferences, string> second
    )
    {
        ArgumentNullException.ThrowIfNull(second);

        return first is null ? second : (x, y) => $"({first(x, y)}) AND ({second(x, y)})";
    }

    // DynamoDB rejects empty expression attribute names and values.
    internal static Dictionary<string, TValue>? NullIfEmpty<TValue>(this Dictionary<string, TValue> source) =>
        source.Count is 0 ? null : source;
}
