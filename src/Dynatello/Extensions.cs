using DynamoDBGenerator;
using Dynatello.Builders;

namespace Dynatello;

/// <summary>
/// Contains static extension methods from
/// </summary>
public static class Extensions
{
    extension<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> item
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        /// <summary>
        /// Creates a <see cref="TableAccess{T,TArg,TReferences,TArgumentReferences}"/>.
        /// </summary>
        public ITableAccess<T, TArg, TReferences, TArgumentReferences> OnTable(string tableName)
        {
            return new TableAccess<T, TArg, TReferences, TArgumentReferences>(in tableName, in item);
        }
    }

    extension<T, TArg, TReferences, TArgumentReferences>(
        ITableAccess<T, TArg, TReferences, TArgumentReferences> item
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        /// <summary>
        /// Creates a <see cref="IRequestBuilderFactory{T, TArg, TReferences, TArgumentReferences}"/> that's used setting up request builders.
        /// </summary>
        public IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences> ToRequestBuilderFactory()
        {
            if (item is TableAccess<T, TArg, TReferences, TArgumentReferences> tableAccess)
                return tableAccess;

            throw new NotImplementedException("Custom implementation of ITableAccess.");
        }
    }
}
