using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Creates request handlers for one table. Handlers are immutable and meant to be created once and reused.
/// </summary>
/// <remarks>
/// <para>
/// Expressions are built when the handler is created. A function that gets the argument itself runs for every request instead,
/// so it must only depend on its parameters. Only use it when the expression itself changes, because it is slower, and mistakes
/// in it are only found when a request is built or sent.
/// </para>
/// <para>
/// Only names and values can be used in braces, so add every other value to the argument, also constants. Read names and values
/// only inside the expression that is returned, because DynamoDB refuses unused ones. A method that builds a part of an
/// expression must return <see cref="FormattableString"/>. Put the part in parentheses when it contains <c>OR</c>.
/// </para>
/// <para>
/// The argument can be read more than once for a request, so a sequence in it must give the same items every time.
/// </para>
/// <para>
/// Never use text from a user in an expression, because text that equals a used name, such as <c>#Id</c>, or that looks like
/// a value, such as <c>:p1</c>, is not refused.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// [DynamoDBMarshaller(AccessName = "Save")]
/// [DynamoDBMarshaller(AccessName = "ById", ArgumentType = typeof(string))]
/// public partial record Order([property: DynamoDBHashKey] string Id, string CustomerId, decimal Total);
///
/// var orders = new DynamoTable("Orders", new() { AmazonDynamoDB = client });
/// var create = orders.Put(Order.Save).MustBeNew();
/// var get = orders.Get(Order.ById, id => id);
///
/// await create.SendAsync(new Order("1", "c1", 50m), cancellationToken);
/// Order? order = await get.SendAsync("1", cancellationToken);
/// </code>
/// </example>
/// <param name="tableName">The name of the table.</param>
/// <param name="options">The client and pipelines for every handler of the table.</param>
/// <exception cref="ArgumentNullException"><paramref name="tableName"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
/// <exception cref="ArgumentException"><paramref name="tableName"/> is empty.</exception>
public sealed class DynamoTable(string tableName, HandlerOptions options)
{
    private readonly string _tableName = tableName switch
    {
        null => throw new ArgumentNullException(nameof(tableName)),
        "" => throw new ArgumentException("The table must have a name.", nameof(tableName)),
        _ => tableName,
    };
    private readonly HandlerOptions _options = options ?? throw new ArgumentNullException(nameof(options));

    /// <summary>
    /// Creates a handler that returns every item matching <paramref name="keyCondition"/>.
    /// </summary>
    /// <remarks>
    /// The argument is read again for each page, so it must stay the same until the last page is read.
    /// </remarks>
    /// <typeparam name="T">The type of the items.</typeparam>
    /// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
    /// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
    /// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
    /// <param name="marshaller">The marshaller that is generated for the type, such as <c>Order.FindByCustomer</c>.</param>
    /// <param name="keyCondition">A function that builds the key condition from the attribute names and the values of the argument.</param>
    /// <returns>The new handler.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> or <paramref name="keyCondition"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The function returns <see langword="null"/> or an empty expression, or its braces contain anything other than names, values and <see cref="FormattableString"/> parts.</exception>
    /// <example>
    /// <code>
    /// // FindByCustomer has ArgumentType = typeof((string CustomerId, decimal MinTotal))
    /// var byCustomer = orders
    ///     .Query(Order.FindByCustomer, (db, arg) => $"{db.CustomerId} = {arg.CustomerId}")
    ///     .Filter((db, arg) => $"{db.Total} >= {arg.MinTotal}")
    ///     .OnIndex("ByCustomer");
    /// </code>
    /// </example>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Query<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TReferences, TArgumentReferences, FormattableString> keyCondition
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        return new(_tableName, _options, marshaller, new(keyCondition, nameof(keyCondition)));
    }

    /// <summary>
    /// Creates a handler that chooses the key condition based on the argument, and returns every item matching it.
    /// </summary>
    /// <remarks>
    /// The function runs for every page, so mistakes in it are only found then. Choose the expression with <c>switch</c>, and never put values of the argument itself in braces.
    /// The argument must stay the same, and the function must return the same expression, until the last page is read.
    /// </remarks>
    /// <typeparam name="T">The type of the items.</typeparam>
    /// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
    /// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
    /// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
    /// <param name="marshaller">The marshaller that is generated for the type, such as <c>Order.FindByCustomer</c>.</param>
    /// <param name="keyCondition">A function that builds the key condition from the attribute names, the values of the argument and the argument itself. Every choice must use the key of the same table or index.</param>
    /// <returns>The new handler.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> or <paramref name="keyCondition"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Query<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TReferences, TArgumentReferences, TArg, FormattableString> keyCondition
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        return new(_tableName, _options, marshaller, new(keyCondition, nameof(keyCondition)));
    }

    /// <summary>
    /// Creates a handler that returns the item with the key, or <see langword="null"/> when it does not exist.
    /// </summary>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
    /// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
    /// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
    /// <param name="marshaller">The marshaller that is generated for the type, such as <c>Order.ById</c>.</param>
    /// <param name="partitionKey">A function that selects the partition key from the argument, with the same type as in <typeparamref name="T"/>.</param>
    /// <param name="rangeKey">A function that selects the range key from the argument, with the same type as in <typeparamref name="T"/>. Required when <typeparamref name="T"/> has a range key, and not allowed otherwise.</param>
    /// <returns>The new handler.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> or <paramref name="partitionKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><typeparamref name="T"/> has a range key, but <paramref name="rangeKey"/> is left out, or the other way around.</exception>
    /// <exception cref="InvalidOperationException"><typeparamref name="T"/> has no partition key.</exception>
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
            marshaller.ComposeKeys(partitionKey, rangeKey),
            marshaller.Unmarshall
        );
    }

    /// <summary>
    /// Creates a handler that saves an item and replaces any existing item with the same key.
    /// </summary>
    /// <remarks>
    /// Sending returns <see langword="null"/> unless <see cref="WriteSettings.ReturnValues"/> is set to <c>ALL_OLD</c>.
    /// Add <c>MustBeNew()</c> to never replace an item.
    /// </remarks>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
    /// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="T"/>.</typeparam>
    /// <param name="marshaller">The marshaller that is generated for the type, such as <c>Order.Save</c>. Its <c>ArgumentType</c> must be left out.</param>
    /// <returns>The new handler.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> is <see langword="null"/>.</exception>
    public PutRequestHandler<T, T, TReferences, TArgumentReferences> Put<T, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, T, TReferences, TArgumentReferences> marshaller
    )
        where T : class
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<T>
    {
        return new(_tableName, _options, marshaller, static x => x);
    }

    /// <summary>
    /// Creates a handler that saves an item from the argument and replaces any existing item with the same key.
    /// </summary>
    /// <remarks>
    /// Use it when a condition or a setting needs values that are not saved in the item.
    /// Sending returns <see langword="null"/> unless <see cref="WriteSettings.ReturnValues"/> is set to <c>ALL_OLD</c>.
    /// Add <c>MustBeNew()</c> to never replace an item.
    /// </remarks>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
    /// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
    /// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
    /// <param name="marshaller">The marshaller that is generated for the type, such as <c>Order.Replace</c>.</param>
    /// <param name="item">A function that selects the item from the argument.</param>
    /// <returns>The new handler.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> or <paramref name="item"/> is <see langword="null"/>.</exception>
    /// <example>
    /// <code>
    /// // Replace has ArgumentType = typeof((Order Order, decimal ExpectedTotal))
    /// var replace = orders
    ///     .Put(Order.Replace, arg => arg.Order)
    ///     .Condition((db, arg) => $"{db.Total} = {arg.ExpectedTotal}");
    /// </code>
    /// </example>
    public PutRequestHandler<T, TArg, TReferences, TArgumentReferences> Put<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TArg, T> item
    )
        where T : class
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        return new(_tableName, _options, marshaller, item);
    }

    /// <summary>
    /// Creates a handler that updates the item with the key.
    /// </summary>
    /// <remarks>
    /// Sending returns <see langword="null"/> unless the item is asked for, for example with <c>ReturnNew()</c>.
    /// DynamoDB can create the item when it does not exist. Add <c>MustExist()</c> to prevent that.
    /// </remarks>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
    /// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
    /// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
    /// <param name="marshaller">The marshaller that is generated for the type, such as <c>Order.ChangeTotal</c>.</param>
    /// <param name="update">A function that builds the update expression from the attribute names and the values of the argument.</param>
    /// <param name="partitionKey">A function that selects the partition key from the argument, with the same type as in <typeparamref name="T"/>.</param>
    /// <param name="rangeKey">A function that selects the range key from the argument, with the same type as in <typeparamref name="T"/>. Required when <typeparamref name="T"/> has a range key, and not allowed otherwise.</param>
    /// <returns>The new handler.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/>, <paramref name="update"/> or <paramref name="partitionKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The function returns <see langword="null"/> or an empty expression, or its braces contain anything other than names, values and <see cref="FormattableString"/> parts.</exception>
    /// <exception cref="ArgumentException"><typeparamref name="T"/> has a range key, but <paramref name="rangeKey"/> is left out, or the other way around.</exception>
    /// <exception cref="InvalidOperationException"><typeparamref name="T"/> has no partition key.</exception>
    /// <example>
    /// <code>
    /// // ChangeTotal has ArgumentType = typeof((string Id, decimal Total))
    /// var changeTotal = orders
    ///     .Update(Order.ChangeTotal, (db, arg) => $"SET {db.Total} = {arg.Total}", arg => arg.Id)
    ///     .MustExist();
    /// </code>
    /// </example>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Update<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TReferences, TArgumentReferences, FormattableString> update,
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
            new(update, nameof(update)),
            marshaller.ComposeKeys(partitionKey, rangeKey)
        );
    }

    /// <summary>
    /// Creates a handler that chooses the update expression based on the argument, and updates the item with the key.
    /// </summary>
    /// <remarks>
    /// The function runs for every request, so mistakes in it are only found then. Choose the expression with <c>switch</c>, and never put values of the argument itself in braces.
    /// DynamoDB can create the item when it does not exist. Add <c>MustExist()</c> to prevent that.
    /// </remarks>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
    /// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
    /// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
    /// <param name="marshaller">The marshaller that is generated for the type, such as <c>Order.ChangeTotal</c>.</param>
    /// <param name="update">A function that builds the update expression from the attribute names, the values of the argument and the argument itself.</param>
    /// <param name="partitionKey">A function that selects the partition key from the argument, with the same type as in <typeparamref name="T"/>.</param>
    /// <param name="rangeKey">A function that selects the range key from the argument, with the same type as in <typeparamref name="T"/>. Required when <typeparamref name="T"/> has a range key, and not allowed otherwise.</param>
    /// <returns>The new handler.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/>, <paramref name="update"/> or <paramref name="partitionKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><typeparamref name="T"/> has a range key, but <paramref name="rangeKey"/> is left out, or the other way around.</exception>
    /// <exception cref="InvalidOperationException"><typeparamref name="T"/> has no partition key.</exception>
    /// <example>
    /// <code>
    /// // Order also has string? Note, and ChangeNote has ArgumentType = typeof((string Id, string? Note))
    /// var changeNote = orders
    ///     .Update(
    ///         Order.ChangeNote,
    ///         (db, arg, input) => input.Note switch
    ///         {
    ///             null => $"REMOVE {db.Note}",
    ///             _ => $"SET {db.Note} = {arg.Note}",
    ///         },
    ///         arg => arg.Id
    ///     )
    ///     .MustExist();
    /// </code>
    /// </example>
    public UpdateRequestHandler<T, TArg, TReferences, TArgumentReferences> Update<T, TArg, TReferences, TArgumentReferences>(
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        Func<TReferences, TArgumentReferences, TArg, FormattableString> update,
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
            new(update, nameof(update)),
            marshaller.ComposeKeys(partitionKey, rangeKey)
        );
    }

    /// <summary>
    /// Creates a handler that deletes the item with the key.
    /// </summary>
    /// <remarks>
    /// Sending returns <see langword="null"/> unless <see cref="WriteSettings.ReturnValues"/> is set to <c>ALL_OLD</c>.
    /// </remarks>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
    /// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
    /// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
    /// <param name="marshaller">The marshaller that is generated for the type, such as <c>Order.ById</c>.</param>
    /// <param name="partitionKey">A function that selects the partition key from the argument, with the same type as in <typeparamref name="T"/>.</param>
    /// <param name="rangeKey">A function that selects the range key from the argument, with the same type as in <typeparamref name="T"/>. Required when <typeparamref name="T"/> has a range key, and not allowed otherwise.</param>
    /// <returns>The new handler.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="marshaller"/> or <paramref name="partitionKey"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><typeparamref name="T"/> has a range key, but <paramref name="rangeKey"/> is left out, or the other way around.</exception>
    /// <exception cref="InvalidOperationException"><typeparamref name="T"/> has no partition key.</exception>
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
            marshaller.ComposeKeys(partitionKey, rangeKey)
        );
    }
}
