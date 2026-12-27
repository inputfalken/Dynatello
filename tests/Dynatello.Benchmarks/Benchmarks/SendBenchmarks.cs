using Amazon.Runtime;
using BenchmarkDotNet.Attributes;
using Dynatello.Benchmarks.Models;

namespace Dynatello.Benchmarks.Benchmarks;

public class SendBenchmarks
{
    private static readonly Order Order = Orders.Create();
    private static readonly StubClient Client = new(Order.Save.Marshall(Order), pageSize: 25, pages: 4);

    private readonly IDynamoRequestHandler<string, Order?> _get = Get(pipelines: 0);
    private readonly IDynamoRequestHandler<string, Order?> _getWithOnePipeline = Get(pipelines: 1);
    private readonly IDynamoRequestHandler<string, Order?> _getWithThreePipelines = Get(pipelines: 3);
    private readonly IQueryRequestHandler<string, Order> _query = Table(pipelines: 0)
        .Query(Order.ByCustomer, (db, arg) => $"{db.CustomerId} = {arg}")
        .OnIndex(Order.CustomerIndex);

    [Benchmark]
    public Task<Order?> Get_NoPipeline() => _get.SendAsync(Order.Id, CancellationToken.None);

    [Benchmark]
    public Task<Order?> Get_OnePipeline() => _getWithOnePipeline.SendAsync(Order.Id, CancellationToken.None);

    [Benchmark]
    public Task<Order?> Get_ThreePipelines() => _getWithThreePipelines.SendAsync(Order.Id, CancellationToken.None);

    [Benchmark]
    public Task<IReadOnlyList<Order>> Query_Send() => _query.SendAsync(Order.CustomerId, CancellationToken.None);

    [Benchmark]
    public async Task<int> Query_Stream()
    {
        var count = 0;
        await foreach (var _ in _query.StreamAsync(Order.CustomerId, CancellationToken.None))
            count++;

        return count;
    }

    [Benchmark]
    public Task<QueryPage<Order>> Query_SendPage() => _query.SendPageAsync(Order.CustomerId, null, CancellationToken.None);

    private static IDynamoRequestHandler<string, Order?> Get(int pipelines) => Table(pipelines).Get(Order.ById, x => x);

    private static DynamoTable Table(int pipelines) => new(
        Order.TableName,
        new() { AmazonDynamoDB = Client, RequestPipelines = [.. Enumerable.Repeat(new PassThrough(), pipelines)] }
    );

    private sealed class PassThrough : IRequestPipeline
    {
        public Task<AmazonWebServiceResponse> InvokeAsync(
            RequestContext requestContext,
            Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
        ) => continuation(requestContext);
    }
}
