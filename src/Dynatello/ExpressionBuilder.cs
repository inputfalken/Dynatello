using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

internal sealed class ExpressionBuilder<T, TArg, TReferences, TArgumentReferences>
    where TReferences : IAttributeExpressionNameTracker
    where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
{
    private readonly IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> _marshaller;
    private readonly ExpressionFunction<TArg, TReferences, TArgumentReferences>? _main;
    private readonly ExpressionFunction<TArg, TReferences, TArgumentReferences>[] _conditions;
    private readonly bool _runsPerRequest;
    private readonly string? _frozenMain;
    private readonly string? _frozenCondition;
    private readonly Dictionary<string, string> _frozenNames = [];
    private readonly TArgumentReferences _frozenValues;

    internal ExpressionBuilder(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        ExpressionFunction<TArg, TReferences, TArgumentReferences>? main,
        params ExpressionFunction<TArg, TReferences, TArgumentReferences>[] conditions
    )
    {
        _marshaller = marshaller;
        _main = main;
        _conditions = conditions;
        _runsPerRequest = main is { RunsPerRequest: true } || conditions.Any(x => x.RunsPerRequest);

        var names = marshaller.AttributeExpressionNameTracker();
        _frozenValues = marshaller.AttributeExpressionValueTracker();
        _frozenMain = main?.Freeze(names, _frozenValues, _frozenNames);
        foreach (var condition in conditions)
            _frozenCondition = _frozenCondition.And(condition.Freeze(names, _frozenValues, _frozenNames));
    }

    internal ExpressionBuilder<T, TArg, TReferences, TArgumentReferences> And(
        ExpressionFunction<TArg, TReferences, TArgumentReferences> condition
    ) => new(_marshaller, _main, [.. _conditions, condition]);

    internal RequestExpressions Build(TArg arg)
    {
        // DynamoDB rejects empty names and values, and a pipeline can change them, so every request gets its own or none.
        var usedNames = _frozenNames.Count is 0 ? null : new Dictionary<string, string>(_frozenNames);
        Dictionary<string, AttributeValue>? usedValues = null;
        foreach (var (placeholder, value) in _frozenValues.AccessedValues(arg))
            (usedValues ??= []).Add(placeholder, value);

        if (_runsPerRequest is false)
            return new(_frozenMain, _frozenCondition, usedNames, usedValues);

        var names = _marshaller.AttributeExpressionNameTracker();
        var values = _marshaller.AttributeExpressionValueTracker();
        usedNames ??= [];
        var main = _frozenMain ?? _main?.Build(names, values, arg, usedNames);
        var condition = _frozenCondition;
        foreach (var function in _conditions)
            condition = condition.And(function.Build(names, values, arg, usedNames));

        foreach (var (placeholder, value) in values.AccessedValues(arg))
            (usedValues ??= []).Add(placeholder.RenameValues(), value);

        return new(main, condition, usedNames.Count is 0 ? null : usedNames, usedValues);
    }
}
