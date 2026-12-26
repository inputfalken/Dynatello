using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using BenchmarkDotNet.Attributes;
using Dynatello.Benchmarks.Models;

namespace Dynatello.Benchmarks.Benchmarks;

public class ComparisonBenchmarks
{
    private static readonly Order Order = Orders.Create();
    private static readonly StubClient Client = new(Order.Save.Marshall(Order), pageSize: 25);
    private static readonly DynamoTable Table = new(Order.TableName, new() { AmazonDynamoDB = Client });

    private readonly IRequestHandler<string, Order?> _get = Table.Get(Order.ById, x => x);
    private readonly IRequestHandler<Order, Order?> _save = Table.Put(Order.Save);
    private readonly IRequestHandler<string, Order?> _delete = Table.Delete(Order.ById, x => x);
    private readonly IQueryRequestHandler<string, Order> _query = Table
        .Query(Order.ByCustomer, (db, arg) => $"{db.CustomerId} = {arg}")
        .OnIndex(Order.CustomerIndex);

    private readonly DynamoDBContext _context = new DynamoDBContextBuilder()
        .WithDynamoDBClient(() => Client)
        .ConfigureContext(x =>
        {
            x.Conversion = DynamoDBEntryConversion.V2;
            x.DisableFetchingTableMetadata = true;
        })
        .Build();

    [Benchmark]
    public Task<Order?> Get() => _get.Send(Order.Id, CancellationToken.None);

    [Benchmark]
    public async Task<Order?> HandWritten_Get()
    {
        var response = await Client.GetItemAsync(
            new GetItemRequest { TableName = Order.TableName, Key = new() { ["Id"] = new() { S = Order.Id } } },
            CancellationToken.None
        );

        return response.Item is { Count: > 0 } item ? HandWrittenOrderMapper.Unmarshall(item) : null;
    }

    [Benchmark]
    public Task<Order> Amazon_Get() => _context.LoadAsync<Order>(Order.Id, CancellationToken.None);

    [Benchmark]
    public Task Save() => _save.Send(Order, CancellationToken.None);

    [Benchmark]
    public Task HandWritten_Save() => Client.PutItemAsync(
        new PutItemRequest { TableName = Order.TableName, Item = HandWrittenOrderMapper.Marshall(Order) },
        CancellationToken.None
    );

    [Benchmark]
    public Task Amazon_Save() => _context.SaveAsync(Order, CancellationToken.None);

    [Benchmark]
    public Task Delete() => _delete.Send(Order.Id, CancellationToken.None);

    [Benchmark]
    public Task HandWritten_Delete() => Client.DeleteItemAsync(
        new DeleteItemRequest { TableName = Order.TableName, Key = new() { ["Id"] = new() { S = Order.Id } } },
        CancellationToken.None
    );

    [Benchmark]
    public Task Amazon_Delete() => _context.DeleteAsync<Order>(Order.Id, CancellationToken.None);

    [Benchmark]
    public Task<IReadOnlyList<Order>> Query() => _query.Send(Order.CustomerId, CancellationToken.None);

    [Benchmark]
    public async Task<IReadOnlyList<Order>> HandWritten_Query()
    {
        var orders = new List<Order>();
        Dictionary<string, AttributeValue>? startKey = null;
        do
        {
            var response = await Client.QueryAsync(
                new QueryRequest
                {
                    TableName = Order.TableName,
                    IndexName = Order.CustomerIndex,
                    KeyConditionExpression = "#CustomerId = :customerId",
                    ExpressionAttributeNames = new() { ["#CustomerId"] = "CustomerId" },
                    ExpressionAttributeValues = new() { [":customerId"] = new() { S = Order.CustomerId } },
                    ExclusiveStartKey = startKey,
                },
                CancellationToken.None
            );
            orders.AddRange(response.Items.Select(HandWrittenOrderMapper.Unmarshall));
            startKey = response.LastEvaluatedKey;
        } while (startKey is { Count: > 0 });

        return orders;
    }

    [Benchmark]
    public Task<List<Order>> Amazon_Query() => _context
        .QueryAsync<Order>(Order.CustomerId, new QueryConfig { IndexName = Order.CustomerIndex })
        .GetRemainingAsync(CancellationToken.None);
}
