using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Creates request handlers for one table. Handlers are immutable and meant to be created once and reused.
/// </summary>
/// <remarks>
/// Expressions are built when the handler is created, so use the argument for values that change between requests.
/// </remarks>
/// <param name="tableName">The name of the table.</param>
/// <param name="options">The client and pipelines for every handler of the table. A default client is used when left out.</param>
/// <exception cref="ArgumentNullException"><paramref name="tableName"/> is <see langword="null"/>.</exception>
public sealed class DynamoTable(string tableName, HandlerOptions? options = null)
{
    private readonly string _tableName = tableName ?? throw new ArgumentNullException(nameof(tableName));
    private readonly HandlerOptions _options = options ?? new();

    /// <summary>
    /// Creates a handler that returns every item matching <paramref name="keyCondition"/>.
    /// </summary>
    /// <remarks>
    /// The argument is read again for each page, so it must stay the same until the last page is read.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> or <paramref name="keyCondition"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Query<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TReferences, TArgumentReferences, string> keyCondition
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        return new(_tableName, _options, marshaller, keyCondition);
    }

    /// <summary>
    /// Creates a handler that returns the item with the key, or null when it does not exist.
    /// </summary>
    /// <remarks>
    /// <paramref name="rangeKey"/> is required when the table has a range key.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> or <paramref name="partitionKey"/> is <see langword="null"/>.</exception>
    public GetRequestHandler<T, TArg> Get<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TArg, object> partitionKey,
        Func<TArg, object>? rangeKey = null
    )
        where T : class
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        ArgumentNullException.ThrowIfNull(marshaller);

        return new(
            _tableName,
            _options,
            marshaller.PrimaryKeyMarshaller.ComposeKeys(partitionKey, rangeKey),
            marshaller.Unmarshall
        );
    }

    /// <summary>
    /// Creates a handler that saves an item and replaces any existing item with the same key.
    /// </summary>
    /// <remarks>
    /// Requires a marshaller without a separate argument type.
    /// Sending returns null unless <see cref="WriteSettings.ReturnValues"/> is set to <c>ALL_OLD</c>.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> is <see langword="null"/>.</exception>
    public PutRequestHandler<T, TReferences, TArgumentReferences> Put<T, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, T, TReferences, TArgumentReferences> marshaller
    )
        where T : class
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<T>
    {
        return new(_tableName, _options, marshaller);
    }

    /// <summary>
    /// Creates a handler that updates the item with the key.
    /// </summary>
    /// <remarks>
    /// Sending returns null unless <see cref="WriteSettings.ReturnValues"/> is set, for example to <c>ALL_NEW</c>.
    /// DynamoDB creates the item when it does not exist, unless a condition such as <c>attribute_exists</c> prevents it.
    /// <paramref name="rangeKey"/> is required when the table has a range key.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/>, <paramref name="update"/> or <paramref name="partitionKey"/> is <see langword="null"/>.</exception>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Update<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TReferences, TArgumentReferences, string> update,
        Func<TArg, object> partitionKey,
        Func<TArg, object>? rangeKey = null
    )
        where T : class
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        ArgumentNullException.ThrowIfNull(marshaller);

        return new(
            _tableName,
            _options,
            marshaller,
            update,
            marshaller.PrimaryKeyMarshaller.ComposeKeys(partitionKey, rangeKey)
        );
    }

    /// <summary>
    /// Creates a handler that deletes the item with the key.
    /// </summary>
    /// <remarks>
    /// Sending returns null unless <see cref="WriteSettings.ReturnValues"/> is set to <c>ALL_OLD</c>.
    /// <paramref name="rangeKey"/> is required when the table has a range key.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> or <paramref name="partitionKey"/> is <see langword="null"/>.</exception>
    public DeleteRequestHandler<T, TArg, TReferences, TArgumentReferences> Delete<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TArg, object> partitionKey,
        Func<TArg, object>? rangeKey = null
    )
        where T : class
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        ArgumentNullException.ThrowIfNull(marshaller);

        return new(
            _tableName,
            _options,
            marshaller,
            marshaller.PrimaryKeyMarshaller.ComposeKeys(partitionKey, rangeKey)
        );
    }
}
