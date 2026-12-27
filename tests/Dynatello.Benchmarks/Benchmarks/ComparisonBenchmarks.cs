using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Dynatello.Benchmarks.Models;

namespace Dynatello.Benchmarks.Benchmarks;

[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class ComparisonBenchmarks
{
    private static readonly Order Order = Orders.Create();

    private static readonly AmazonDynamoDBClient Client = new(
        new BasicAWSCredentials("stub", "stub"),
        new AmazonDynamoDBConfig
        {
            RegionEndpoint = RegionEndpoint.EUNorth1,
            HttpClientFactory = new InMemoryHttpClientFactory(Order, pageSize: 25),
        }
    );

    private static readonly DynamoTable Table = new(Order.TableName, new() { AmazonDynamoDB = Client });

    private readonly IDynamoRequestHandler<string, Order?> _get = Table.Get(Order.ById, x => x);
    private readonly IDynamoRequestHandler<Order, Order?> _save = Table.Put(Order.Save);
    private readonly IDynamoRequestHandler<string, Order?> _delete = Table.Delete(Order.ById, x => x);
    private readonly IQueryRequestHandler<string, Order> _query = Table
        .Query(Order.ByCustomer, (db, arg) => $"{db.CustomerId} = {arg}")
        .OnIndex(Order.CustomerIndex);

    private readonly DynamoDBContext _context = new DynamoDBContextBuilder()
        .WithDynamoDBClient(() => Client)
        .Build();

    [Benchmark, BenchmarkCategory("Get")]
    public Task<Order?> Get() => _get.SendAsync(Order.Id, CancellationToken.None);

    [Benchmark(Baseline = true), BenchmarkCategory("Get")]
    public async Task<Order?> HandWritten_Get()
    {
        var response = await Client.GetItemAsync(
            new GetItemRequest { TableName = Order.TableName, Key = new() { ["Id"] = new() { S = Order.Id } } },
            CancellationToken.None
        );

        return response.Item is { Count: > 0 } item ? HandWrittenOrderMapper.Unmarshall(item) : null;
    }

    [Benchmark, BenchmarkCategory("Get")]
    public Task<Order> Amazon_Get() => _context.LoadAsync<Order>(Order.Id, CancellationToken.None);

    [Benchmark, BenchmarkCategory("Save")]
    public Task Save() => _save.SendAsync(Order, CancellationToken.None);

    [Benchmark(Baseline = true), BenchmarkCategory("Save")]
    public Task HandWritten_Save() => Client.PutItemAsync(
        new PutItemRequest { TableName = Order.TableName, Item = HandWrittenOrderMapper.Marshall(Order) },
        CancellationToken.None
    );

    [Benchmark, BenchmarkCategory("Save")]
    public Task Amazon_Save() => _context.SaveAsync(Order, CancellationToken.None);

    [Benchmark, BenchmarkCategory("Delete")]
    public Task Delete() => _delete.SendAsync(Order.Id, CancellationToken.None);

    [Benchmark(Baseline = true), BenchmarkCategory("Delete")]
    public Task HandWritten_Delete() => Client.DeleteItemAsync(
        new DeleteItemRequest { TableName = Order.TableName, Key = new() { ["Id"] = new() { S = Order.Id } } },
        CancellationToken.None
    );

    [Benchmark, BenchmarkCategory("Delete")]
    public Task Amazon_Delete() => _context.DeleteAsync<Order>(Order.Id, CancellationToken.None);

    [Benchmark, BenchmarkCategory("Query")]
    public Task<IReadOnlyList<Order>> Query() => _query.SendAsync(Order.CustomerId, CancellationToken.None);

    [Benchmark(Baseline = true), BenchmarkCategory("Query")]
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

    [Benchmark, BenchmarkCategory("Query")]
    public Task<List<Order>> Amazon_Query() => _context
        .QueryAsync<Order>(Order.CustomerId, new QueryConfig { IndexName = Order.CustomerIndex })
        .GetRemainingAsync(CancellationToken.None);
}
