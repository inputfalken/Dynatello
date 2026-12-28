using System.Globalization;
using Amazon.DynamoDBv2.Model;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Dynatello.Benchmarks.Models;

namespace Dynatello.Benchmarks.Benchmarks;

[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class RequestBenchmarks
{
    private static readonly Order Order = Orders.Create();

    private static readonly DynamoTable Table = new(Order.TableName, new() { AmazonDynamoDB = new StubClient([]) });

    private readonly GetRequestHandler<Order, string> _get = Table.Get(Order.ById, x => x);

    private readonly PutRequestHandler<Order, Order, Order.OrderNames, Order.OrderValues> _put = Table
        .Put(Order.Save)
        .Condition((db, _) => $"attribute_not_exists({db.Id})");

    private readonly UpdateRequestHandler<
        Order,
        (string Id, string Status, string Expected),
        Order.OrderNames,
        Order.stringIdstringStatusstringExpectedValues
    > _update = Table
        .Update(Order.ChangeStatus, (db, arg) => $"SET {db.Status} = {arg.Status}", x => x.Id)
        .Condition((db, arg) => $"{db.Status} = {arg.Expected}");

    private readonly UpdateRequestHandler<
        Order,
        (string Id, string Status, string Expected),
        Order.OrderNames,
        Order.stringIdstringStatusstringExpectedValues
    > _updateFromArgument = Table
        .Update(Order.ChangeStatus, (db, arg) => $"SET {db.Status} = {arg.Status}", x => x.Id)
        .Condition((db, arg, input) => input.Expected switch
        {
            "" => $"attribute_exists({db.Id})",
            _ => $"{db.Status} = {arg.Expected}",
        });

    private readonly DeleteRequestHandler<Order, string, Order.OrderNames, Order.stringValues> _delete =
        Table.Delete(Order.ById, x => x);

    private readonly QueryRequestHandler<
        Order,
        (string CustomerId, decimal MinTotal),
        Order.OrderNames,
        Order.stringCustomerIddecimalMinTotalValues
    > _query = Table
        .Query(Order.ByCustomerAndTotal, (db, arg) => $"{db.CustomerId} = {arg.CustomerId}")
        .Filter((db, arg) => $"{db.Total} >= {arg.MinTotal}")
        .OnIndex(Order.CustomerIndex);

    [Benchmark, BenchmarkCategory("Get")]
    public GetItemRequest Get() => _get.Build(Order.Id);

    [Benchmark(Baseline = true), BenchmarkCategory("Get")]
    public GetItemRequest HandWritten_Get() => new()
    {
        TableName = Order.TableName,
        Key = new() { ["Id"] = new() { S = Order.Id } },
    };

    [Benchmark, BenchmarkCategory("Put")]
    public PutItemRequest Put() => _put.Build(Order);

    [Benchmark(Baseline = true), BenchmarkCategory("Put")]
    public PutItemRequest HandWritten_Put() => new()
    {
        TableName = Order.TableName,
        Item = HandWrittenOrderMapper.Marshall(Order),
        ConditionExpression = "attribute_not_exists(#Id)",
        ExpressionAttributeNames = new() { ["#Id"] = "Id" },
    };

    [Benchmark, BenchmarkCategory("Update")]
    public UpdateItemRequest Update() => _update.Build((Order.Id, "Shipped", "Paid"));

    [Benchmark, BenchmarkCategory("Update")]
    public UpdateItemRequest Update_FromArgument() => _updateFromArgument.Build((Order.Id, "Shipped", "Paid"));

    [Benchmark(Baseline = true), BenchmarkCategory("Update")]
    public UpdateItemRequest HandWritten_Update() => new()
    {
        TableName = Order.TableName,
        Key = new() { ["Id"] = new() { S = Order.Id } },
        UpdateExpression = "SET #Status = :status",
        ConditionExpression = "#Status = :expected",
        ExpressionAttributeNames = new() { ["#Status"] = "Status" },
        ExpressionAttributeValues = new() { [":status"] = new() { S = "Shipped" }, [":expected"] = new() { S = "Paid" } },
    };

    [Benchmark, BenchmarkCategory("Delete")]
    public DeleteItemRequest Delete() => _delete.Build(Order.Id);

    [Benchmark(Baseline = true), BenchmarkCategory("Delete")]
    public DeleteItemRequest HandWritten_Delete() => new()
    {
        TableName = Order.TableName,
        Key = new() { ["Id"] = new() { S = Order.Id } },
    };

    [Benchmark, BenchmarkCategory("Query")]
    public QueryRequest Query() => _query.Build((Order.CustomerId, 100m));

    [Benchmark(Baseline = true), BenchmarkCategory("Query")]
    public QueryRequest HandWritten_Query() => new()
    {
        TableName = Order.TableName,
        IndexName = Order.CustomerIndex,
        KeyConditionExpression = "#CustomerId = :customerId",
        FilterExpression = "#Total >= :minTotal",
        ExpressionAttributeNames = new() { ["#CustomerId"] = "CustomerId", ["#Total"] = "Total" },
        ExpressionAttributeValues = new()
        {
            [":customerId"] = new() { S = Order.CustomerId },
            [":minTotal"] = new() { N = 100m.ToString(CultureInfo.InvariantCulture) },
        },
    };
}
