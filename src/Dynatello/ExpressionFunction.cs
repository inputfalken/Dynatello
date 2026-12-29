using DynamoDBGenerator;

namespace Dynatello;

internal sealed class ExpressionFunction<TArg, TReferences, TArgumentReferences>
    where TReferences : IAttributeExpressionNameTracker
{
    private readonly Func<TReferences, TArgumentReferences, FormattableString>? _frozen;
    private readonly Func<TReferences, TArgumentReferences, TArg, FormattableString>? _perRequest;
    private readonly string _paramName;

    internal ExpressionFunction(Func<TReferences, TArgumentReferences, FormattableString> function, string paramName)
    {
        ArgumentNullException.ThrowIfNull(function, paramName);
        _frozen = function;
        _paramName = paramName;
    }

    internal ExpressionFunction(Func<TReferences, TArgumentReferences, TArg, FormattableString> function, string paramName)
    {
        ArgumentNullException.ThrowIfNull(function, paramName);
        _perRequest = function;
        _paramName = paramName;
    }

    internal bool RunsPerRequest => _perRequest is not null;

    internal string? Freeze(TReferences names, TArgumentReferences values, Dictionary<string, string> usedNames) =>
        _frozen is null ? null : Format(_frozen(names, values), names, usedNames);

    internal string? Build(TReferences names, TArgumentReferences values, TArg arg, Dictionary<string, string> usedNames) =>
        _perRequest is null ? null : Format(_perRequest(names, values, arg), names, usedNames).RenameValues();

    private string Format(FormattableString? expression, TReferences names, Dictionary<string, string> usedNames)
    {
        // The tracker only knows what is used after the function has run.
        foreach (var (placeholder, name) in names.AccessedNames())
            usedNames[placeholder] = name;

        var text = expression?.Checked(usedNames, _paramName);
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("The function must return an expression that is not empty.", _paramName);

        return text;
    }
}
