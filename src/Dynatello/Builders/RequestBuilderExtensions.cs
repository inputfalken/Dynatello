using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;
using Dynatello.Builders.Types;

namespace Dynatello.Builders;

/// <summary>
/// Contains extension methods to create request builders.
/// </summary>
public static class RequestBuilderExtensions
{
    extension<T, TArg, TReferences, TArgumentReferences>(
        KeyConditionedFilterExpression<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        /// <summary>
        ///
        /// </summary>
        public QueryRequestBuilder<TArg> ToQueryRequestBuilder()
        {
            return new QueryRequestBuilder<TArg>(
                source.Builder.TableAccess.Marshaller.ComposeAttributeExpression(
                    source.Condition,
                    source.Filter
                ),
                source.Builder.TableAccess.TableName
            );
        }
    }

    extension<T, TArg, TReferences, TArgumentReferences>(
        KeyConditionExpression<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        /// <summary>
        ///
        /// </summary>
        public QueryRequestBuilder<TArg> ToQueryRequestBuilder()
        {
            return new QueryRequestBuilder<TArg>(
                source.Builder.TableAccess.Marshaller.ComposeAttributeExpression(
                    source.Condition,
                    null
                ),
                source.Builder.TableAccess.TableName
            );
        }
    }

    extension<T, TArg, TReferences, TArgumentReferences>(
        IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
        where TArg : notnull
    {
        /// <summary>
        ///
        /// </summary>
        public GetRequestBuilder<TArg> ToGetRequestBuilder()
        {
            return new GetRequestBuilder<TArg>(
                source.TableAccess.TableName,
                source.TableAccess.Marshaller.PrimaryKeyMarshaller.ComposeKeys<TArg>(y => y, null)
            );
        }

        /// <summary>
        ///
        /// </summary>
        public DeleteRequestBuilder<TArg> ToDeleteRequestBuilder()
        {
            return new DeleteRequestBuilder<TArg>(
                source.TableAccess.TableName,
                source.TableAccess.Marshaller.PrimaryKeyMarshaller.ComposeKeys<TArg>(y => y, null),
                null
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
        public GetRequestBuilder<TArg> ToGetRequestBuilder<TPartition>(
            Func<TArg, TPartition> partitionKeySelector
        )
            where TPartition : notnull
        {
            return new GetRequestBuilder<TArg>(
                source.TableAccess.TableName,
                source.TableAccess.Marshaller.PrimaryKeyMarshaller.ComposeKeys<TArg>(
                    y => partitionKeySelector(y),
                    null
                )
            );
        }

        /// <summary>
        ///
        /// </summary>
        public GetRequestBuilder<TArg> ToGetRequestBuilder<TPartition, TRange>(
            Func<TArg, TPartition> partitionKeySelector,
            Func<TArg, TRange> rangeKeySelector
        )
            where TPartition : notnull
            where TRange : notnull
        {
            return new GetRequestBuilder<TArg>(
                source.TableAccess.TableName,
                source.TableAccess.Marshaller.PrimaryKeyMarshaller.ComposeKeys<TArg>(
                    y => partitionKeySelector(y),
                    y => rangeKeySelector(y)
                )
            );
        }

        /// <summary>
        ///
        /// </summary>
        public DeleteRequestBuilder<TArg> ToDeleteRequestBuilder<TPartition>(
            Func<TArg, TPartition> partitionKeySelector
        )
            where TPartition : notnull
        {
            return new DeleteRequestBuilder<TArg>(
                source.TableAccess.TableName,
                source.TableAccess.Marshaller.PrimaryKeyMarshaller.ComposeKeys<TArg>(
                    y => partitionKeySelector(y),
                    null
                ),
                null
            );
        }

        /// <summary>
        ///
        /// </summary>
        public DeleteRequestBuilder<TArg> ToDeleteRequestBuilder<TPartition, TRange>(
            Func<TArg, TPartition> partitionKeySelector,
            Func<TArg, TRange> rangeKeySelector
        )
            where TPartition : notnull
            where TRange : notnull
        {
            return new DeleteRequestBuilder<TArg>(
                source.TableAccess.TableName,
                source.TableAccess.Marshaller.PrimaryKeyMarshaller.ComposeKeys<TArg>(
                    y => partitionKeySelector(y),
                    y => rangeKeySelector(y)
                ),
                null
            );
        }
    }

    extension<T, TArg, TReferences, TArgumentReferences>(
        ConditionExpression<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
        where TArg : notnull
    {
        /// <summary>
        ///
        /// </summary>
        public DeleteRequestBuilder<TArg> ToDeleteRequestBuilder()
        {
            return new DeleteRequestBuilder<TArg>(
                source.Builder.TableAccess.TableName,
                source.Builder.TableAccess.Marshaller.PrimaryKeyMarshaller.ComposeKeys<TArg>(
                    y => y,
                    null
                ),
                source.Builder.TableAccess.Marshaller.ComposeAttributeExpression(null, source.Condition)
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
        public DeleteRequestBuilder<TArg> ToDeleteRequestBuilder<TPartition>(
            Func<TArg, TPartition> partitionKeySelector
        )
            where TPartition : notnull
        {
            return new DeleteRequestBuilder<TArg>(
                source.Builder.TableAccess.TableName,
                source.Builder.TableAccess.Marshaller.PrimaryKeyMarshaller.ComposeKeys<TArg>(
                    y => partitionKeySelector(y),
                    null
                ),
                source.Builder.TableAccess.Marshaller.ComposeAttributeExpression(null, source.Condition)
            );
        }

        /// <summary>
        ///
        /// </summary>
        public DeleteRequestBuilder<TArg> ToDeleteRequestBuilder<TPartition, TRange>(
            Func<TArg, TPartition> partitionKeySelector,
            Func<TArg, TRange> rangeKeySelector
        )
            where TPartition : notnull
            where TRange : notnull
        {
            return new DeleteRequestBuilder<TArg>(
                source.Builder.TableAccess.TableName,
                source.Builder.TableAccess.Marshaller.PrimaryKeyMarshaller.ComposeKeys<TArg>(
                    y => partitionKeySelector(y),
                    y => rangeKeySelector(y)
                ),
                source.Builder.TableAccess.Marshaller.ComposeAttributeExpression(null, source.Condition)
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
        public UpdateRequestBuilder<TArg> ToUpdateItemRequestBuilder(
            Func<IDynamoDBKeyMarshaller, TArg, Dictionary<string, AttributeValue>> keySelector
        )
        {
            return new UpdateRequestBuilder<TArg>(
                source.Builder.TableAccess.Marshaller.ComposeAttributeExpression(source.Update, null),
                source.Builder.TableAccess.TableName,
                keySelector,
                source.Builder.TableAccess.Marshaller.PrimaryKeyMarshaller
            );
        }
    }

    extension<T, TArg, TReferences, TArgumentReferences>(
        ConditionalUpdateExpression<T, TArg, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        /// <summary>
        ///
        /// </summary>
        public UpdateRequestBuilder<TArg> ToUpdateItemRequestBuilder(
            Func<IDynamoDBKeyMarshaller, TArg, Dictionary<string, AttributeValue>> keySelector
        )
        {
            return new UpdateRequestBuilder<TArg>(
                source.Builder.TableAccess.Marshaller.ComposeAttributeExpression(
                    source.Update,
                    source.Condition
                ),
                source.Builder.TableAccess.TableName,
                keySelector,
                source.Builder.TableAccess.Marshaller.PrimaryKeyMarshaller
            );
        }
    }

    extension<T, TReferences, TArgumentReferences>(
        IRequestBuilderFactory<T, T, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<T>
    {
        /// <summary>
        ///
        /// </summary>
        public PutRequestBuilder<T> ToPutRequestBuilder()
        {
            return new PutRequestBuilder<T>(
                null,
                source.TableAccess.Marshaller.Marshall,
                source.TableAccess.TableName
            );
        }
    }

    extension<T, TReferences, TArgumentReferences>(
        ConditionExpression<T, T, TReferences, TArgumentReferences> source
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<T>
    {
        /// <summary>
        ///
        /// </summary>
        public PutRequestBuilder<T> ToPutRequestBuilder()
        {
            return new PutRequestBuilder<T>(
                source.Builder.TableAccess.Marshaller.ComposeAttributeExpression(
                    null,
                    source.Condition
                ),
                source.Builder.TableAccess.Marshaller.Marshall,
                source.Builder.TableAccess.TableName
            );
        }
    }
}
