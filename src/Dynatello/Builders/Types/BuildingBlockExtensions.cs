using DynamoDBGenerator;

namespace Dynatello.Builders.Types;

/// <summary>
///
/// </summary>
public static class BuildingBlockExtensions
{
    extension<T, TArg, TReferences, TArgumentReferences>(
        KeyConditionExpression<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        /// <summary>
        ///
        /// </summary>
        public KeyConditionedFilterExpression<T, TArg, TReferences, TArgumentReferences> WithFilterExpression(
            Func<TReferences, TArgumentReferences, string> filter
        )
        {
            return new KeyConditionedFilterExpression<T, TArg, TReferences, TArgumentReferences>(
                source.Builder,
                source.Condition,
                filter
            );
        }
    }

    extension<T, TArg, TReferences, TArgumentReferences>(
        IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        /// <summary>
        ///
        /// </summary>
        public KeyConditionExpression<T, TArg, TReferences, TArgumentReferences> WithKeyConditionExpression(
            Func<TReferences, TArgumentReferences, string> condition
        )
        {
            return new KeyConditionExpression<T, TArg, TReferences, TArgumentReferences>(
                source,
                condition
            );
        }

        /// <summary>
        ///
        /// </summary>
        public UpdateExpression<T, TArg, TReferences, TArgumentReferences> WithUpdateExpression(
            Func<TReferences, TArgumentReferences, string> updateExpression
        )
        {
            return new UpdateExpression<T, TArg, TReferences, TArgumentReferences>(
                in source,
                in updateExpression
            );
        }

        /// <summary>
        ///
        /// </summary>
        public ConditionExpression<T, TArg, TReferences, TArgumentReferences> WithConditionExpression(
            Func<TReferences, TArgumentReferences, string> condition
        )
        {
            return new ConditionExpression<T, TArg, TReferences, TArgumentReferences>(
                in source,
                in condition
            );
        }
    }

    extension<T, TArg, TReferences, TArgumentReferences>(
        UpdateExpression<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        /// <summary>
        ///
        /// </summary>
        public ConditionalUpdateExpression<T, TArg, TReferences, TArgumentReferences> WithConditionExpression(
            Func<TReferences, TArgumentReferences, string> condition
        )
        {
            return new ConditionalUpdateExpression<T, TArg, TReferences, TArgumentReferences>(
                in source.Builder,
                in source.Update,
                condition
            );
        }
    }

    extension<T, TArg, TReferences, TArgumentReferences>(
        ConditionExpression<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        /// <summary>
        ///
        /// </summary>
        public ConditionalUpdateExpression<T, TArg, TReferences, TArgumentReferences> WithUpdateExpression(
            Func<TReferences, TArgumentReferences, string> update
        )
        {
            return new ConditionalUpdateExpression<T, TArg, TReferences, TArgumentReferences>(
                in source.Builder,
                in update,
                in source.Condition
            );
        }
    }
}
