using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using AutoFixture;
using DynamoDBGenerator.Exceptions;

namespace Dynatello.Tests.HandlerTests;

public class HandlerBehaviourTests
{
    private static readonly (Guid Id, double MinimumCuteness) QueryArgument = (Guid.NewGuid(), 2);
    private static readonly (Guid Id, Guid HomeId) Key = (Guid.NewGuid(), Guid.NewGuid());

    private sealed class Recorder(string name, List<(string Name, AmazonDynamoDBRequest Request)> log) : IRequestPipeline
    {
        public Task<AmazonWebServiceResponse> Invoke(
            RequestContext requestContext,
            Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
        )
        {
            log.Add((name, requestContext.Request));
            return continuation(requestContext);
        }
    }

    private static QueryRequestHandler<Cat, (Guid Id, double MinimumCuteness), Cat.CatNames, Cat.GuidIddoubleMinimumCutenessValues> Query(HandlerOptions options) =>
        new DynamoTable("TABLE", options).Query(Cat.QueryWithCuteness, (db, arg) => $"{db.Id} = {arg.Id}");

    [Theory]
    [InlineData(null)]
    [InlineData("ALL_OLD")]
    public async Task Put_NoOldItem_ReturnsNull(string? returnValue)
    {
        foreach (var attributes in NoAttributes)
            Assert.Null(
                await new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = attributes } })
                    .Put(Cat.Put)
                    .Configure(x => x with { ReturnValues = returnValue })
                    .Send(Cat.Fixture.Create<Cat>(), CancellationToken.None)
            );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ALL_OLD")]
    public async Task Delete_NoOldItem_ReturnsNull(string? returnValue)
    {
        foreach (var attributes in NoAttributes)
            Assert.Null(
                await new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = attributes } })
                    .Delete(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId)
                    .Configure(x => x with { ReturnValues = returnValue })
                    .Send(Key, CancellationToken.None)
            );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ALL_OLD")]
    public async Task Update_NoOldItem_ReturnsNull(string? returnValue)
    {
        foreach (var attributes in NoAttributes)
            Assert.Null(
                await new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = attributes } })
                    .Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id)
                    .Configure(x => x with { ReturnValues = returnValue })
                    .Send(Key, CancellationToken.None)
            );
    }

    [Fact]
    public async Task Update_PartialAttributes_Throws()
    {
        var client = new FakeClient { Attributes = new() { ["HomeId"] = new($"{Key.HomeId}") } };
        var handler = new DynamoTable("TABLE", new() { AmazonDynamoDB = client })
            .Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id)
            .Configure(x => x with { ReturnValues = ReturnValue.UPDATED_NEW });

        await Assert.ThrowsAsync<DynamoDBMarshallingException>(() => handler.Send(Key, CancellationToken.None));
    }

    [Fact]
    public async Task Stream_StoppedOnSecondPage_DoesNotRequestTheThird()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(5).ToArray();
        var client = new FakeClient(cats);
        var handler = Query(new() { AmazonDynamoDB = client });

        var actual = await handler.Stream(QueryArgument, CancellationToken.None).Take(2).ToArrayAsync();

        Assert.Equal(cats[..2], actual);
        Assert.Equal([0, 1], client.RequestedPages);
    }

    [Fact]
    public void Stream_NotEnumerated_SendsNothing()
    {
        var client = new FakeClient(Cat.Fixture.CreateMany<Cat>(1));

        _ = Query(new() { AmazonDynamoDB = client }).Stream(QueryArgument, CancellationToken.None);

        Assert.Empty(client.Requests);
    }

    [Fact]
    public async Task Stream_CancelledByConsumer_StopsBeforeTheNextPage()
    {
        using var source = new CancellationTokenSource();
        var client = new FakeClient(Cat.Fixture.CreateMany<Cat>(3));
        var stream = Query(new() { AmazonDynamoDB = client }).Stream(QueryArgument, CancellationToken.None);

        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await foreach (var _ in stream.WithCancellation(source.Token))
                source.Cancel();
        });

        Assert.Single(client.Requests);
    }

    [Fact]
    public async Task Query_ManyPages_KeepsSettingsAndCallsEveryPipelineInOrderPerPage()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(2).ToArray();
        var client = new FakeClient(cats[0], null, cats[1]);
        var log = new List<(string Name, AmazonDynamoDBRequest Request)>();

        var actual = await Query(new() { AmazonDynamoDB = client, RequestPipelines = [new Recorder("A", log), new Recorder("B", log)] })
            .Filter((db, arg) => $"{db.Cuteness} > {arg.MinimumCuteness}")
            .OnIndex("INDEX")
            .Configure(x => x with { PageSize = 1 })
            .Send(QueryArgument, CancellationToken.None);

        Assert.Equal(cats, actual);
        Assert.Equal(["A", "B", "A", "B", "A", "B"], log.Select(x => x.Name));
        Assert.Equal(client.Requests, log.Where(x => x.Name is "A").Select(x => x.Request));
        Assert.Equal([0, 1, 2], client.RequestedPages);
        Assert.All(
            client.Requests.Cast<QueryRequest>(),
            x =>
            {
                Assert.Equal("INDEX", x.IndexName);
                Assert.Equal(1, x.Limit);
                Assert.Equal("#Cuteness > :p2", x.FilterExpression);
            }
        );
    }

    [Fact]
    public async Task SendPage_NextKeyOfThePreviousPage_ReturnsEveryPageOnceWithoutSharingTheKey()
    {
        var cat = Cat.Fixture.Create<Cat>();
        var client = new FakeClient(null, cat);
        var handler = Query(new() { AmazonDynamoDB = client });

        var first = await handler.SendPage(QueryArgument, null, CancellationToken.None);
        var second = await handler.SendPage(QueryArgument, first.NextKey, CancellationToken.None);

        Assert.Empty(first.Items);
        Assert.Equal(cat, Assert.Single(second.Items));
        Assert.NotNull(first.NextKey);
        Assert.Null(second.NextKey);
        Assert.Equal([0, 1], client.RequestedPages);
        var startKey = Assert.IsType<QueryRequest>(client.Requests[1]).ExclusiveStartKey;
        Assert.NotSame(first.NextKey["Page"], startKey["Page"]);
        Assert.NotSame(first.NextKey["Binary"].B, startKey["Binary"].B);
        Assert.Equivalent(new AttributeValue { N = "1" }, startKey["Page"]);
        Assert.Equivalent(new AttributeValue { S = "a" }, startKey["Text"]);
        Assert.Equal([1], startKey["Binary"].B.ToArray());
    }

    [Fact]
    public async Task SendPage_NoItemsInResponse_ReturnsEmptyLastPage()
    {
        var page = await Query(new() { AmazonDynamoDB = new FakeClient() }).SendPage(QueryArgument, null, CancellationToken.None);

        Assert.Empty(page.Items);
        Assert.Null(page.NextKey);
    }

    private sealed class TablePrefixer : IRequestPipeline
    {
        public Task<AmazonWebServiceResponse> Invoke(
            RequestContext requestContext,
            Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
        )
        {
            var request = (QueryRequest)requestContext.Request;
            request.TableName = $"DEV_{request.TableName}";
            return continuation(requestContext);
        }
    }

    [Fact]
    public async Task Pipeline_ChangesQueryRequest_ChangesEveryPageOnce()
    {
        var client = new FakeClient(Cat.Fixture.CreateMany<Cat>(3));

        await Query(new() { AmazonDynamoDB = client, RequestPipelines = [new TablePrefixer()] })
            .Send(QueryArgument, CancellationToken.None);

        Assert.Equal(["DEV_TABLE", "DEV_TABLE", "DEV_TABLE"], client.Requests.Cast<QueryRequest>().Select(x => x.TableName));
    }

    private sealed class Canceller : IRequestPipeline
    {
        public Task<AmazonWebServiceResponse> Invoke(
            RequestContext requestContext,
            Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
        ) => continuation(requestContext with { CancellationToken = new CancellationToken(canceled: true) });
    }

    [Fact]
    public async Task Pipeline_ReplacesToken_SendsWithTheNewToken()
    {
        var client = new FakeClient(Cat.Fixture.CreateMany<Cat>(1));
        var handler = Query(new() { AmazonDynamoDB = client, RequestPipelines = [new Canceller()] });

        await Assert.ThrowsAsync<OperationCanceledException>(() => handler.Send(QueryArgument, CancellationToken.None));

        Assert.Empty(client.Requests);
    }

    private sealed class Replacer(AmazonDynamoDBRequest request) : IRequestPipeline
    {
        public Task<AmazonWebServiceResponse> Invoke(
            RequestContext requestContext,
            Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
        ) => continuation(requestContext with { Request = request });
    }

    [Fact]
    public async Task Pipeline_ReplacesRequest_SendsTheNewRequest()
    {
        var client = new FakeClient();
        var replacement = new GetItemRequest();

        await new DynamoTable("TABLE", new() { AmazonDynamoDB = client, RequestPipelines = [new Replacer(replacement)] })
            .Get(Cat.GetById, x => x)
            .Send(Guid.Empty, CancellationToken.None);

        Assert.Same(replacement, Assert.Single(client.Requests));
    }

    [Fact]
    public async Task Get_EmptyItem_ReturnsNull()
    {
        var actual = await new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = [] } })
            .Get(Cat.GetById, x => x)
            .Send(Guid.Empty, CancellationToken.None);

        Assert.Null(actual);
    }

    [Fact]
    public async Task Query_NoItemsInResponse_ReturnsEmpty()
    {
        var handler = Query(new() { AmazonDynamoDB = new FakeClient() });

        Assert.Empty(await handler.Send(QueryArgument, CancellationToken.None));
    }

    [Fact]
    public async Task Send_CancelledToken_SendsNothing()
    {
        var client = new FakeClient();
        var table = new DynamoTable("TABLE", new() { AmazonDynamoDB = client });
        var cancelled = new CancellationToken(canceled: true);
        Func<Task>[] sends =
        [
            () => table.Get(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId).Send(Key, cancelled),
            () => table.Put(Cat.Put).Send(Cat.Fixture.Create<Cat>(), cancelled),
            () => table.Delete(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId).Send(Key, cancelled),
            () => table.Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id).Send(Key, cancelled),
            () => Query(new() { AmazonDynamoDB = client }).Send(QueryArgument, cancelled),
            () => Query(new() { AmazonDynamoDB = client, RequestPipelines = [new Recorder("A", [])] }).SendPage(QueryArgument, null, cancelled),
        ];

        foreach (var send in sends)
            await Assert.ThrowsAsync<OperationCanceledException>(send);

        Assert.Empty(client.Requests);
    }

    [Fact]
    public async Task Table_AllOperations_UseTheSameClientAndPipelines()
    {
        var cat = Cat.Fixture.Create<Cat>();
        var client = new FakeClient(cat) { Attributes = Cat.Put.Marshall(cat) };
        var log = new List<(string Name, AmazonDynamoDBRequest Request)>();
        var pipelines = new List<IRequestPipeline> { new Recorder("A", log) };
        var table = new DynamoTable("TABLE", new() { AmazonDynamoDB = client, RequestPipelines = pipelines });
        pipelines.Clear();

        await table.Get(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId).Send(Key, CancellationToken.None);
        await table
            .Query(Cat.QueryWithCuteness, (db, arg) => $"{db.Id} = {arg.Id}")
            .Send(QueryArgument, CancellationToken.None);
        await table.Put(Cat.Put).Send(cat, CancellationToken.None);
        await table.Delete(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId).Send(Key, CancellationToken.None);
        await table
            .Update(Cat.GetByCompositeKey, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id)
            .Send(Key, CancellationToken.None);

        Assert.Equal(
            [typeof(GetItemRequest), typeof(QueryRequest), typeof(PutItemRequest), typeof(DeleteItemRequest), typeof(UpdateItemRequest)],
            client.Requests.Select(x => x.GetType())
        );
        Assert.Equal(client.Requests, log.Select(x => x.Request));
    }

    private static IEnumerable<Dictionary<string, AttributeValue>?> NoAttributes => [null, []];
}
