using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

internal static class MarshallerExtensions
{
    extension(IDynamoDBKeyMarshaller source)
    {
        internal Func<TArg, Dictionary<string, AttributeValue>> ComposeKeys<TArg>(
            Func<TArg, object> partitionKey,
            Func<TArg, object>? rangeKey
        )
        {
            ArgumentNullException.ThrowIfNull(partitionKey);

            return rangeKey is null
                ? x => source.PartitionKey(partitionKey(x))
                : x => source.Keys(partitionKey(x), rangeKey(x));
        }
    }

    extension<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        internal RequestExpressions<TArg> BuildExpressions(
            IEnumerable<Func<TReferences, TArgumentReferences, string>> builders
        )
        {
            var names = source.AttributeExpressionNameTracker();
            var values = source.AttributeExpressionValueTracker();
            // The trackers only know what is used after the expressions are built.
            string[] expressions = [.. builders.Select(x => x(names, values))];

            return new(expressions, new(names.AccessedNames()), values);
        }
    }

    extension<TReferences, TArgumentReferences>(Func<TReferences, TArgumentReferences, string>? first)
    {
        internal Func<TReferences, TArgumentReferences, string> And(
            Func<TReferences, TArgumentReferences, string> second
        )
        {
            ArgumentNullException.ThrowIfNull(second);

            return first is null ? second : (x, y) => $"({first(x, y)}) AND ({second(x, y)})";
        }
    }
}
