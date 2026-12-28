using System.Runtime.CompilerServices;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;

namespace Dynatello;

/// <summary>
/// Queries items by key. Each step returns a new handler.
/// </summary>
/// <typeparam name="T">The type of the items.</typeparam>
/// <typeparam name="TArg">The type of the argument that the request is built from.</typeparam>
/// <typeparam name="TReferences">The generated type with the attribute names of <typeparamref name="T"/>.</typeparam>
/// <typeparam name="TArgumentReferences">The generated type with the values of <typeparamref name="TArg"/>.</typeparam>
public sealed record QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> : IQueryRequestHandler<TArg, T>
    where TReferences : IAttributeExpressionNameTracker
    where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
{
    private readonly string _tableName;
    private readonly Func<QueryRequest, CancellationToken, Task<QueryResponse>> _send;
    private readonly IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> _marshaller;

    internal QueryRequestHandler(
        string tableName,
        HandlerOptions options,
        IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> marshaller,
        ExpressionFunction<TArg, TReferences, TArgumentReferences> keyCondition
    )
    {
        ArgumentNullException.ThrowIfNull(marshaller);
        _tableName = tableName;
        _send = options.Sender<QueryRequest, QueryResponse>(static (x, y, z) => x.QueryAsync(y, z));
        _marshaller = marshaller;
        Expressions = new(marshaller, keyCondition);
    }

    private ExpressionBuilder<T, TArg, TReferences, TArgumentReferences> Expressions { get; init; }

    private string? IndexName { get; init; }

    private RequestSettings<TArg, QuerySettings> Settings { get; init; } = new(new());

    /// <summary>
    /// Leaves out items that do not match, after they are read. Several filters are combined with AND.
    /// </summary>
    /// <remarks>
    /// Items that are left out still consume capacity and count towards <see cref="QuerySettings.PageSize"/>.
    /// </remarks>
    /// <param name="filter">A function that builds the filter from the attribute names and the values of the argument.</param>
    /// <returns>A new handler with the filter.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="filter"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The function returns <see langword="null"/>, or its braces contain anything other than names, values and <see cref="FormattableString"/> parts.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Filter(
        Func<TReferences, TArgumentReferences, FormattableString> filter
    ) => this with { Expressions = Expressions.And(new(filter, nameof(filter))) };

    /// <summary>
    /// Chooses a filter based on the argument, and leaves out items that do not match, after they are read. Several filters are combined with AND.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Use the argument itself only to choose the expression, for example with <c>switch</c>, and never put its values in braces.
    /// Text from a user that looks like a name or a value, such as <c>#Id</c> or <c>:p1</c>, is not refused.
    /// </para>
    /// <para>
    /// The function runs for every request, which is slower, and mistakes in it are only found when a request is built.
    /// Prefer the overload without the argument itself when it is enough. The function must return the same expression for every page.
    /// </para>
    /// </remarks>
    /// <param name="filter">A function that builds the filter from the attribute names, the values of the argument and the argument itself.</param>
    /// <returns>A new handler with the filter.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="filter"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Filter(
        Func<TReferences, TArgumentReferences, TArg, FormattableString> filter
    ) => this with { Expressions = Expressions.And(new(filter, nameof(filter))) };

    /// <summary>
    /// Queries a local or global secondary index instead of the table.
    /// </summary>
    /// <remarks>
    /// The index must include every member that is not nullable, otherwise the items cannot be converted.
    /// A local index can also return the whole item when <see cref="QuerySettings.Select"/> is <c>ALL_ATTRIBUTES</c>.
    /// </remarks>
    /// <param name="indexName">The name of the index.</param>
    /// <returns>A new handler that queries the index.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="indexName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="indexName"/> is empty.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> OnIndex(string indexName)
    {
        ArgumentException.ThrowIfNullOrEmpty(indexName);

        return this with { IndexName = indexName };
    }

    /// <summary>
    /// Changes optional settings, for example <c>x => x with { ScanIndexForward = false }</c>. Other settings are kept.
    /// </summary>
    /// <param name="configure">A function that returns the changed settings.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<QuerySettings, QuerySettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure(configure) };
    }

    /// <summary>
    /// Changes optional settings based on the argument, for example <c>(x, arg) => x with { PageSize = arg.PageSize }</c>. Other settings are kept.
    /// </summary>
    /// <remarks>
    /// This function and later <c>Configure</c> functions run for every request, so they must only depend on their parameters.
    /// A value from the argument that is not allowed throws when the request is built or sent.
    /// </remarks>
    /// <param name="configure">A function that returns the changed settings from the earlier settings and the argument.</param>
    /// <returns>A new handler with the changed settings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
    public QueryRequestHandler<T, TArg, TReferences, TArgumentReferences> Configure(Func<QuerySettings, TArg, QuerySettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return this with { Settings = Settings.Configure(configure) };
    }

    /// <summary>
    /// Builds the request for the first page without sending it.
    /// </summary>
    /// <param name="arg">The argument that the request is built from.</param>
    /// <returns>The request for the first page, before any pipeline runs.</returns>
    /// <exception cref="ArgumentException">A function that gets the argument itself returns <see langword="null"/> instead of an expression, puts anything other than names, values and <see cref="FormattableString"/> parts in braces, or returns a setting that is not allowed.</exception>
    /// <exception cref="DynamoDBGenerator.Exceptions.DynamoDBMarshallingException">The argument cannot be converted.</exception>
    public QueryRequest Build(TArg arg)
    {
        var expressions = Expressions.Build(arg);
        var settings = Settings.For(arg);

        return new()
        {
            TableName = _tableName,
            IndexName = IndexName,
            KeyConditionExpression = expressions.Main,
            FilterExpression = expressions.Condition,
            ExpressionAttributeNames = expressions.Names,
            ExpressionAttributeValues = expressions.Values,
            Limit = settings.PageSize,
            ConsistentRead = settings.ConsistentRead,
            ScanIndexForward = settings.ScanIndexForward,
            Select = settings.Select,
            ReturnConsumedCapacity = settings.ReturnConsumedCapacity,
        };
    }

    /// <inheritdoc />
    /// <returns>A task that, when awaited, produces the matching items from every page, or an empty list when there are none.</returns>
    public async Task<IReadOnlyList<T>> SendAsync(TArg arg, CancellationToken cancellationToken)
    {
        var items = new List<T>();
        // ToListAsync would return to the caller's context for every page.
        await foreach (var item in StreamAsync(arg, cancellationToken).ConfigureAwait(false))
            items.Add(item);

        return items;
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<T> StreamAsync(TArg arg, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        Dictionary<string, AttributeValue>? startKey = null;
        do
        {
            var response = await SendRequest(arg, startKey, cancellationToken).ConfigureAwait(false);
            foreach (var item in response.Items ?? [])
                yield return _marshaller.Unmarshall(item);

            startKey = response.LastEvaluatedKey;
        } while (startKey is { Count: > 0 });
    }

    /// <inheritdoc />
    public async Task<QueryPage<T>> SendPageAsync(
        TArg arg,
        IReadOnlyDictionary<string, AttributeValue>? startKey,
        CancellationToken cancellationToken
    )
    {
        var response = await SendRequest(arg, startKey, cancellationToken).ConfigureAwait(false);

        return new(
            [.. (response.Items ?? []).Select(_marshaller.Unmarshall)],
            response.LastEvaluatedKey is { Count: > 0 } key ? key : null
        );
    }

    private Task<QueryResponse> SendRequest(
        TArg arg,
        IReadOnlyDictionary<string, AttributeValue>? startKey,
        CancellationToken cancellationToken
    )
    {
        // A pipeline can change the request, so every page gets its own, with its own start key.
        var request = Build(arg);
        request.ExclusiveStartKey = startKey?.ToDictionary(
            x => x.Key,
            // DynamoDB only allows these types in a key.
            x => new AttributeValue { S = x.Value.S, N = x.Value.N, B = x.Value.B is { } bytes ? new(bytes.ToArray()) : null }
        );

        return _send(request, cancellationToken);
    }
}
