using System.Buffers;
using System.Globalization;
using System.Text.RegularExpressions;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

internal static partial class MarshallerExtensions
{
    private static readonly SearchValues<char> LettersAndDigits =
        SearchValues.Create("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz");

    [GeneratedRegex(@":p(?=\d)")]
    private static partial Regex TrackedValue { get; }

    extension<T, TArg, TReferences, TArgumentReferences>(IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller)
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        internal Func<TArg, Dictionary<string, AttributeValue>> ComposeKeys(
            Func<TArg, object> partitionKey,
            Func<TArg, object>? rangeKey
        )
        {
            ArgumentNullException.ThrowIfNull(partitionKey);

            var hasRangeKey = marshaller.AttributeExpressionNameTracker().RangeKey is not null;
            if (hasRangeKey && rangeKey is null)
                throw new ArgumentException($"'{typeof(T)}' has a range key. Select it from the argument too, or change [DynamoDBRangeKey] to [DynamoDBProperty] if the table has none.", nameof(rangeKey));
            if (hasRangeKey is false && rangeKey is not null)
                throw new ArgumentException($"'{typeof(T)}' has no range key. Add [DynamoDBRangeKey] to its member, or leave out this function.", nameof(rangeKey));

            var keys = marshaller.PrimaryKeyMarshaller;

            return rangeKey is null
                ? x => keys.PartitionKey(partitionKey(x))
                : x => keys.Keys(partitionKey(x), rangeKey(x));
        }
    }

    extension(FormattableString expression)
    {
        internal string Checked(IReadOnlyDictionary<string, string> names, string paramName)
        {
            var arguments = expression.GetArguments();
            var texts = new string[arguments.Length];
            for (var i = 0; i < texts.Length; i++)
                texts[i] = arguments[i] is FormattableString part
                    ? part.Checked(names, paramName)
                    : arguments[i]?.ToString() switch
                    {
                        { } text when IsValue(text) || IsName(text) => text,
                        _ => throw new ArgumentException(
                            $"Only names and values from the first two parameters can be used in braces, but {{{i}}} in '{expression.Format}' is something else. " +
                            "Add other values to the argument. A method that builds a part of the expression must return FormattableString, and a list position needs FormattableStringFactory.Create.",
                            paramName
                        ),
                    };

            return string.Format(CultureInfo.InvariantCulture, expression.Format, texts);

            static bool IsValue(string text) =>
                text is [':', _, ..] && text.AsSpan(1).ContainsAnyExcept(LettersAndDigits) is false;

            bool IsName(string text) =>
                names.ContainsKey(text) || text.Split('.').All(names.ContainsKey);
        }
    }

    extension(string expression)
    {
        // Every tracker starts with the same placeholders, so the values of a request need other names than the frozen ones.
        internal string RenameValues() => TrackedValue.Replace(expression, ":rp");
    }

    extension(string? first)
    {
        internal string? And(string? second)
        {
            return (first, second) is ({ } x, { } y) ? $"{Group(x)} AND {Group(y)}" : first ?? second;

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
