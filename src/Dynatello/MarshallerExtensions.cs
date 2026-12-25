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

            return new(expressions, names.AccessedNames().ToDictionary(), values);
        }
    }

    extension<TReferences, TArgumentReferences>(Func<TReferences, TArgumentReferences, string>? first)
    {
        internal Func<TReferences, TArgumentReferences, string> And(
            Func<TReferences, TArgumentReferences, string> second
        )
        {
            ArgumentNullException.ThrowIfNull(second);

            return first is null ? second : (x, y) => $"{Group(first(x, y))} AND {Group(second(x, y))}";

            // DynamoDB rejects redundant parentheses.
            static string Group(string expression) =>
                IsGroup(expression.AsSpan().Trim()) ? expression : $"({expression})";

            static bool IsGroup(ReadOnlySpan<char> expression)
            {
                var depth = 0;
                for (var i = 0; i < expression.Length; i++)
                {
                    depth += expression[i] switch { '(' => 1, ')' => -1, _ => 0 };
                    if (depth is 0)
                        return i == expression.Length - 1;
                }

                return false;
            }
        }
    }
}
