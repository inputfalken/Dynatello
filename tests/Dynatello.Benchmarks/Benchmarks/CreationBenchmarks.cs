using BenchmarkDotNet.Attributes;
using Dynatello.Benchmarks.Models;

namespace Dynatello.Benchmarks.Benchmarks;

public class CreationBenchmarks
{
    private readonly DynamoTable _table = new(Order.TableName, new() { AmazonDynamoDB = new StubClient([]) });

    [Benchmark]
    public object Create_Get() => _table.Get(Order.ById, x => x);

    [Benchmark]
    public object Create_Put() => _table.Put(Order.Save).Condition((db, _) => $"attribute_not_exists({db.Id})");

    [Benchmark]
    public object Create_Update() => _table
        .Update(Order.ChangeStatus, (db, arg) => $"SET {db.Status} = {arg.Status}", x => x.Id)
        .Condition((db, arg) => $"{db.Status} = {arg.Expected}");

    [Benchmark]
    public object Create_Delete() => _table.Delete(Order.ById, x => x);

    [Benchmark]
    public object Create_Query() => _table
        .Query(Order.ByCustomerAndTotal, (db, arg) => $"{db.CustomerId} = {arg.CustomerId}")
        .Filter((db, arg) => $"{db.Total} >= {arg.MinTotal}")
        .OnIndex(Order.CustomerIndex);
}
