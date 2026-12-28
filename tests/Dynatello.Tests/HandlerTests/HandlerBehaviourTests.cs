using System.Numerics;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using AutoFixture;
using DynamoDBGenerator.Exceptions;
using FluentAssertions;

namespace Dynatello.Tests.HandlerTests;

public class HandlerBehaviourTests
{
    private static readonly (Guid Id, double MinimumCuteness) QueryArgument = (Guid.NewGuid(), 2);
    private static readonly (Guid Id, Guid HomeId) Key = (Guid.NewGuid(), Guid.NewGuid());

    private sealed class Recorder(string name, List<(string Name, AmazonDynamoDBRequest Request)> log) : IRequestPipeline
    {
        public Task<AmazonWebServiceResponse> InvokeAsync(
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

    private static IEnumerable<Func<CancellationToken, Task>> Sends(FakeClient client)
    {
        HandlerOptions[] options =
        [
            new() { AmazonDynamoDB = client },
            new() { AmazonDynamoDB = client, RequestPipelines = [new Recorder("A", [])] },
        ];
        return options.SelectMany(ForOptions);

        static IEnumerable<Func<CancellationToken, Task>> ForOptions(HandlerOptions options)
        {
            var table = new DynamoTable("TABLE", options);
            return
            [
                x => table.Get(Cat.GetByCompositeKey, y => y.Id, y => y.HomeId).SendAsync(Key, x),
                x => table.Put(Cat.Put).SendAsync(Cat.Fixture.Create<Cat>(), x),
                x => table.Delete(Cat.GetByCompositeKey, y => y.Id, y => y.HomeId).SendAsync(Key, x),
                x => table.Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", y => y.Id).SendAsync(Key, x),
                x => table.Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", y => y.Id).ReturnNew().SendAsync(Key, x),
                x => Query(options).SendAsync(QueryArgument, x),
                x => Query(options).SendPageAsync(QueryArgument, null, x),
                x => Query(options).StreamAsync(QueryArgument, x).ToArrayAsync().AsTask(),
                x => Query(options).Take(1).SendAsync(QueryArgument, x),
                x => Query(options).Count().SendAsync(QueryArgument, x),
            ];
        }
    }

    [Fact]
    public async Task Send_ItemInResponse_ReturnsIt()
    {
        var stored = Cat.Fixture.Create<Cat>();
        var table = new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = Cat.Put.Marshall(stored) } });

        Cat?[] actual =
        [
            await table.Get(Cat.GetById, x => x).SendAsync(stored.Id, CancellationToken.None),
            await table.Put(Cat.Put)
                .Configure(x => x with { ReturnValues = ReturnValue.ALL_OLD })
                .SendAsync(Cat.Fixture.Create<Cat>(), CancellationToken.None),
            await table.Delete(Cat.GetById, x => x)
                .Configure(x => x with { ReturnValues = ReturnValue.ALL_OLD })
                .SendAsync(stored.Id, CancellationToken.None),
            await table.Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id)
                .Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW })
                .SendAsync((stored.Id, stored.HomeId), CancellationToken.None),
            await table.Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id)
                .ReturnNew()
                .SendAsync((stored.Id, stored.HomeId), CancellationToken.None),
        ];

        Assert.All(actual, x => Assert.Equal(stored, x));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ALL_OLD")]
    public async Task Put_NoOldItem_ReturnsNull(string? returnValue)
    {
        foreach (var attributes in NullAndEmpty)
            Assert.Null(
                await new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = attributes } })
                    .Put(Cat.Put)
                    .Configure(x => x with { ReturnValues = returnValue })
                    .SendAsync(Cat.Fixture.Create<Cat>(), CancellationToken.None)
            );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ALL_OLD")]
    public async Task Delete_NoOldItem_ReturnsNull(string? returnValue)
    {
        foreach (var attributes in NullAndEmpty)
            Assert.Null(
                await new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = attributes } })
                    .Delete(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId)
                    .Configure(x => x with { ReturnValues = returnValue })
                    .SendAsync(Key, CancellationToken.None)
            );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ALL_OLD")]
    public async Task Update_NoOldItem_ReturnsNull(string? returnValue)
    {
        foreach (var attributes in NullAndEmpty)
            Assert.Null(
                await new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = attributes } })
                    .Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id)
                    .Configure(x => x with { ReturnValues = returnValue })
                    .SendAsync(Key, CancellationToken.None)
            );
    }

    [Fact]
    public async Task ReturnNew_NoItemInResponse_Throws()
    {
        foreach (var attributes in NullAndEmpty)
        {
            var handler = new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = attributes } })
                .Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id)
                .ReturnNew();

            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.SendAsync(Key, CancellationToken.None));
        }
    }

    [Fact]
    public async Task Update_ItemWithoutRequiredMember_Throws()
    {
        var client = new FakeClient { Attributes = new() { ["HomeId"] = new($"{Key.HomeId}") } };
        var handler = new DynamoTable("TABLE", new() { AmazonDynamoDB = client })
            .Update(Cat.UpdateHome, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id)
            .Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW });

        await Assert.ThrowsAsync<DynamoDBMarshallingException>(() => handler.SendAsync(Key, CancellationToken.None));
    }

    [Fact]
    public async Task Query_SeveralItemsPerPage_ReturnsEveryItemInOrder()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(20).ToArray();
        foreach (var lastKey in NullAndEmpty)
        {
            var handler = Query(new() { AmazonDynamoDB = new FakeClient(cats.Chunk(5)) { KeyAfterLastPage = lastKey } });

            Assert.Equal(cats, await handler.SendAsync(QueryArgument, CancellationToken.None));
            Assert.Equal(cats, await handler.StreamAsync(QueryArgument, CancellationToken.None).ToArrayAsync());
            Assert.Equal(cats[..5], (await handler.SendPageAsync(QueryArgument, null, CancellationToken.None)).Items);
            Assert.Equal(cats, await handler.Take(21).SendAsync(QueryArgument, CancellationToken.None));
        }
    }

    [Fact]
    public async Task Take_NumberFromTheArgument_ReadsOnlyThatManyItems()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(4).ToArray();
        var client = new FakeClient(cats.Chunk(1));
        var handler = Query(new() { AmazonDynamoDB = client }).Take(arg => (int)arg.MinimumCuteness);

        Assert.Equal(cats[..2], await handler.SendAsync(QueryArgument with { MinimumCuteness = 2 }, CancellationToken.None));
        Assert.Equal(cats[..3], await handler.SendAsync(QueryArgument with { MinimumCuteness = 3 }, CancellationToken.None));
        Assert.Equal([2, 1, 3, 2, 1], client.RequestedLimits);
    }

    [Fact]
    public async Task Take_FilterLeavesItemsOut_ReadsMoreUntilEveryItemMatches()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(10).ToArray();
        var client = new FakeClient(cats.Chunk(2)) { Filter = x => cats[3..].Contains(x) };

        var actual = await Query(new() { AmazonDynamoDB = client }).Take(5).SendAsync(QueryArgument, CancellationToken.None);

        Assert.Equal(cats[3..8], actual);
        Assert.Equal([5, 10, 16, 2], client.RequestedLimits);
    }

    [Fact]
    public async Task Take_ManyPagesWithoutMatches_KeepsTheLargestLimit()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(100).ToArray();
        var client = new FakeClient(cats.Chunk(1)) { Filter = x => x == cats[^1] };

        var actual = await Query(new() { AmazonDynamoDB = client }).Take(int.MaxValue).SendAsync(QueryArgument, CancellationToken.None);

        Assert.Equal(cats[^1..], actual);
        Assert.All(client.RequestedLimits, x => Assert.Equal(int.MaxValue, x));
    }

    private sealed class PageChanger(Action<QueryResponse> change) : IRequestPipeline
    {
        public async Task<AmazonWebServiceResponse> InvokeAsync(
            RequestContext requestContext,
            Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
        )
        {
            var response = (QueryResponse)await continuation(requestContext);
            change(response);
            return response;
        }
    }

    [Fact]
    public async Task Take_PipelineAddsItems_ReturnsTheFirstAndReadsOnlyTheRest()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(3).ToArray();
        var added = Cat.Fixture.Create<Cat>();
        var client = new FakeClient(cats.Chunk(1));
        var pipeline = new PageChanger(x => x.Items.Add(Cat.Put.Marshall(added)));

        var actual = await Query(new() { AmazonDynamoDB = client, RequestPipelines = [pipeline] })
            .Take(3)
            .SendAsync(QueryArgument, CancellationToken.None);

        Assert.Equal([cats[0], added, cats[1]], actual);
        Assert.Equal([3, 1], client.RequestedLimits);
    }

    [Fact]
    public async Task Take_PipelineRemovesItems_ReadsMore()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(6).ToArray();
        var client = new FakeClient(cats.Chunk(2));
        var pipeline = new PageChanger(x => x.Items.RemoveAt(0));

        var actual = await Query(new() { AmazonDynamoDB = client, RequestPipelines = [pipeline] })
            .Take(2)
            .SendAsync(QueryArgument, CancellationToken.None);

        Assert.Equal([cats[1], cats[3]], actual);
        Assert.Equal([2, 2], client.RequestedLimits);
    }

    [Fact]
    public async Task Take_NullArgument_ThrowsBeforeTheFunctionRuns()
    {
        var handler = TestTable.Create().Query(Cat.GetByInvalidPartition, (db, arg) => $"{db.Name} = {arg}").Take(x => x.Length);

        Assert.Throws<DynamoDBMarshallingException>(() => handler.Build(null!));
        await Assert.ThrowsAsync<DynamoDBMarshallingException>(() => handler.SendAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Count_SeveralPages_AddsUpTheMatchingItems()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(5).ToArray();
        foreach (var lastKey in NullAndEmpty)
        {
            var client = new FakeClient(cats.Chunk(2)) { Filter = x => cats[3..].Contains(x), KeyAfterLastPage = lastKey };

            Assert.Equal(2, await Query(new() { AmazonDynamoDB = client }).Count().SendAsync(QueryArgument, CancellationToken.None));
            Assert.All(client.Requests.Cast<QueryRequest>(), x => Assert.Equal(Select.COUNT, x.Select));
        }
    }

    private static Task<TNumber> CountPages<TNumber>(params int[] pages)
        where TNumber : IBinaryInteger<TNumber>
    {
        var counts = new Queue<int>(pages);
        var client = new FakeClient(pages.Select(_ => Array.Empty<Cat>()));

        return Query(new() { AmazonDynamoDB = client, RequestPipelines = [new PageChanger(x => x.Count = counts.Dequeue())] })
            .Count<TNumber>()
            .SendAsync(QueryArgument, CancellationToken.None);
    }

    [Fact]
    public async Task Count_NumberFitsTheType_ReturnsItAsThatType()
    {
        Assert.Equal(byte.MaxValue, await CountPages<byte>(127, 128));
        Assert.Equal(sbyte.MaxValue, await CountPages<sbyte>(127));
        Assert.Equal(short.MaxValue, await CountPages<short>(32_000, 767));
        Assert.Equal(int.MaxValue, await CountPages<int>(int.MaxValue - 1, 1));
        Assert.Equal(uint.MaxValue, await CountPages<uint>(int.MaxValue, int.MaxValue, 1));
        Assert.Equal(2L * int.MaxValue, await CountPages<long>(int.MaxValue, int.MaxValue));
        Assert.Equal(new BigInteger(2L * int.MaxValue), await CountPages<BigInteger>(int.MaxValue, int.MaxValue));
    }

    [Fact]
    public async Task Count_MoreThanTheTypeCanHold_ThrowsInsteadOfAWrongNumber()
    {
        await Assert.ThrowsAsync<OverflowException>(() => CountPages<byte>(256));
        await Assert.ThrowsAsync<OverflowException>(() => CountPages<byte>(127, 129));
        await Assert.ThrowsAsync<OverflowException>(() => CountPages<sbyte>(128));
        await Assert.ThrowsAsync<OverflowException>(() => CountPages<int>(int.MaxValue, 1));
    }

    [Fact]
    public async Task Count_ResponseWithoutCount_Throws()
    {
        var pipeline = new PageChanger(x => x.Count = null);
        var handler = Query(new() { AmazonDynamoDB = new FakeClient(), RequestPipelines = [pipeline] }).Count();

        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.SendAsync(QueryArgument, CancellationToken.None));
    }

    [Fact]
    public async Task Stream_StoppedOnSecondPage_DoesNotRequestTheThird()
    {
        var cats = Cat.Fixture.CreateMany<Cat>(5).ToArray();
        var client = new FakeClient(cats.Chunk(1));
        var handler = Query(new() { AmazonDynamoDB = client });

        var actual = await handler.StreamAsync(QueryArgument, CancellationToken.None).Take(2).ToArrayAsync();

        Assert.Equal(cats[..2], actual);
        Assert.Equal([0, 1], client.RequestedPages);
    }

    [Fact]
    public void Stream_NotEnumerated_SendsNothing()
    {
        var client = new FakeClient([[Cat.Fixture.Create<Cat>()]]);

        _ = Query(new() { AmazonDynamoDB = client }).StreamAsync(QueryArgument, CancellationToken.None);

        Assert.Empty(client.Requests);
    }

    [Fact]
    public async Task Stream_CancelledByConsumer_StopsBeforeTheNextPage()
    {
        using var source = new CancellationTokenSource();
        var client = new FakeClient(Cat.Fixture.CreateMany<Cat>(3).Chunk(1));
        var stream = Query(new() { AmazonDynamoDB = client }).StreamAsync(QueryArgument, CancellationToken.None);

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
        var client = new FakeClient([[cats[0]], [], [cats[1]]]);
        var log = new List<(string Name, AmazonDynamoDBRequest Request)>();

        var actual = await Query(new() { AmazonDynamoDB = client, RequestPipelines = [new Recorder("A", log), new Recorder("B", log)] })
            .Filter((db, arg) => $"{db.Cuteness} > {arg.MinimumCuteness}")
            .OnIndex("INDEX")
            .Configure(x => x with { PageSize = 1 })
            .SendAsync(QueryArgument, CancellationToken.None);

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
    public async Task SendPage_NextKeyOfThePreviousPage_ReturnsEveryPageOnce()
    {
        var cat = Cat.Fixture.Create<Cat>();
        var client = new FakeClient([[], [cat]]) { KeyAfterLastPage = [] };
        var handler = Query(new() { AmazonDynamoDB = client });

        var first = await handler.SendPageAsync(QueryArgument, null, CancellationToken.None);
        var second = await handler.SendPageAsync(QueryArgument, first.NextKey, CancellationToken.None);

        Assert.Empty(first.Items);
        Assert.Equal(cat, Assert.Single(second.Items));
        Assert.NotNull(first.NextKey);
        Assert.NotSame(first.NextKey, ((QueryRequest)client.Requests[1]).ExclusiveStartKey);
        Assert.Null(second.NextKey);
        Assert.Equal([0, 1], client.RequestedPages);
    }

    [Fact]
    public async Task SendPage_StartKey_SendsACopy()
    {
        var client = new FakeClient([[], []]);
        var startKey = new Dictionary<string, AttributeValue>
        {
            ["Page"] = new() { N = "1" },
            ["Text"] = new() { S = "a" },
            ["Binary"] = new() { B = new([1]) },
        }.AsReadOnly();

        await Query(new() { AmazonDynamoDB = client }).SendPageAsync(QueryArgument, startKey, CancellationToken.None);

        var sent = Assert.IsType<QueryRequest>(Assert.Single(client.Requests)).ExclusiveStartKey;
        Assert.All(startKey, x => Assert.NotSame(x.Value, sent[x.Key]));
        Assert.NotSame(startKey["Binary"].B, sent["Binary"].B);
        Assert.Equivalent(new AttributeValue { N = "1" }, sent["Page"]);
        Assert.Equivalent(new AttributeValue { S = "a" }, sent["Text"]);
        Assert.Equal([1], sent["Binary"].B.ToArray());
    }

    [Fact]
    public async Task SendPage_NoItemsInResponse_ReturnsEmptyLastPage()
    {
        var page = await Query(new() { AmazonDynamoDB = new FakeClient() }).SendPageAsync(QueryArgument, null, CancellationToken.None);

        Assert.Empty(page.Items);
        Assert.Null(page.NextKey);
    }

    [Fact]
    public void QueryPage_Default_IsEmptyLastPage()
    {
        var page = default(QueryPage<Cat>);

        Assert.Empty(page.Items);
        Assert.Null(page.NextKey);
    }

    private sealed class TablePrefixer : IRequestPipeline
    {
        public Task<AmazonWebServiceResponse> InvokeAsync(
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
        var client = new FakeClient(Cat.Fixture.CreateMany<Cat>(3).Chunk(1));
        var query = Query(new() { AmazonDynamoDB = client, RequestPipelines = [new TablePrefixer()] });

        await query.SendAsync(QueryArgument, CancellationToken.None);
        await query.Take(3).SendAsync(QueryArgument, CancellationToken.None);
        await query.Count().SendAsync(QueryArgument, CancellationToken.None);

        Assert.Equal(Enumerable.Repeat("DEV_TABLE", 9), client.Requests.Cast<QueryRequest>().Select(x => x.TableName));
        Assert.Distinct(client.Requests.Cast<QueryRequest>().Select(x => x.ExpressionAttributeNames));
    }

    private sealed class Delayer : IRequestPipeline
    {
        public async Task<AmazonWebServiceResponse> InvokeAsync(
            RequestContext requestContext,
            Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
        )
        {
            await Task.Delay(1).ConfigureAwait(false);
            return await continuation(requestContext).ConfigureAwait(false);
        }
    }

    private sealed class PostCounter : SynchronizationContext
    {
        public int Posts { get; private set; }

        public override void Post(SendOrPostCallback d, object? state)
        {
            Posts++;
            base.Post(d, state);
        }
    }

    [Fact]
    public async Task Query_SeveralPages_StaysOffTheContextOfTheCaller()
    {
        var original = SynchronizationContext.Current;
        var context = new PostCounter();
        var client = new FakeClient(Cat.Fixture.CreateMany<Cat>(3).Chunk(1));
        var handler = Query(new() { AmazonDynamoDB = client, RequestPipelines = [new Delayer()] });

        SynchronizationContext.SetSynchronizationContext(context);
        var send = handler.SendAsync(QueryArgument, CancellationToken.None);
        SynchronizationContext.SetSynchronizationContext(original);
        await send;

        Assert.Equal(0, context.Posts);
    }

    private sealed class Canceller : IRequestPipeline
    {
        public Task<AmazonWebServiceResponse> InvokeAsync(
            RequestContext requestContext,
            Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
        ) => continuation(requestContext with { CancellationToken = new CancellationToken(canceled: true) });
    }

    [Fact]
    public async Task Pipeline_ReplacesToken_SendsWithTheNewToken()
    {
        var client = new FakeClient([[Cat.Fixture.Create<Cat>()]]);
        var handler = Query(new() { AmazonDynamoDB = client, RequestPipelines = [new Canceller()] });

        await Assert.ThrowsAsync<OperationCanceledException>(() => handler.SendAsync(QueryArgument, CancellationToken.None));

        Assert.Empty(client.Requests);
    }

    private sealed class Replacer(AmazonDynamoDBRequest request) : IRequestPipeline
    {
        public Task<AmazonWebServiceResponse> InvokeAsync(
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
            .SendAsync(Guid.Empty, CancellationToken.None);

        Assert.Same(replacement, Assert.Single(client.Requests));
    }

    private sealed class ResponseReplacer(AmazonWebServiceResponse response) : IRequestPipeline
    {
        public async Task<AmazonWebServiceResponse> InvokeAsync(
            RequestContext requestContext,
            Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
        )
        {
            await continuation(requestContext);
            return response;
        }
    }

    [Fact]
    public async Task Pipeline_ReplacesResponse_ReturnsTheNewItem()
    {
        var cat = Cat.Fixture.Create<Cat>();
        var replacement = new GetItemResponse { Item = Cat.Put.Marshall(cat) };

        var actual = await new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient(), RequestPipelines = [new ResponseReplacer(replacement)] })
            .Get(Cat.GetById, x => x)
            .SendAsync(cat.Id, CancellationToken.None);

        Assert.Equal(cat, actual);
    }

    [Fact]
    public async Task Get_NoItem_ReturnsNull()
    {
        foreach (var attributes in NullAndEmpty)
            Assert.Null(
                await new DynamoTable("TABLE", new() { AmazonDynamoDB = new FakeClient { Attributes = attributes } })
                    .Get(Cat.GetById, x => x)
                    .SendAsync(Guid.Empty, CancellationToken.None)
            );
    }

    [Fact]
    public async Task Query_NoItemsInResponse_ReturnsEmpty()
    {
        var handler = Query(new() { AmazonDynamoDB = new FakeClient() });

        Assert.Empty(await handler.SendAsync(QueryArgument, CancellationToken.None));
        Assert.Empty(await handler.Take(1).SendAsync(QueryArgument, CancellationToken.None));
    }

    [Fact]
    public async Task Send_CancelledToken_SendsNothing()
    {
        var client = new FakeClient();
        var cancelled = new CancellationToken(canceled: true);

        foreach (var send in Sends(client))
            await Assert.ThrowsAsync<OperationCanceledException>(() => send(cancelled));

        Assert.Empty(client.Requests);
    }

    [Fact]
    public async Task Send_ClientFails_ThrowsTheSameException()
    {
        var error = new ConditionalCheckFailedException("");

        foreach (var send in Sends(new FakeClient { Error = error }))
            Assert.Same(error, await Assert.ThrowsAsync<ConditionalCheckFailedException>(() => send(CancellationToken.None)));
    }

    [Fact]
    public async Task Table_AllOperations_SendTheBuiltRequestsThroughTheSamePipelines()
    {
        var cat = Cat.Fixture.Create<Cat>();
        var client = new FakeClient { Attributes = Cat.Put.Marshall(cat) };
        var log = new List<(string Name, AmazonDynamoDBRequest Request)>();
        var pipelines = new List<IRequestPipeline> { new Recorder("A", log) };
        var table = new DynamoTable("TABLE", new() { AmazonDynamoDB = client, RequestPipelines = pipelines });
        pipelines.Clear();

        var get = table.Get(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId);
        var query = table
            .Query(Cat.QueryWithCuteness, (db, arg) => $"{db.Id} = {arg.Id}")
            .Configure(x => x with { ConsistentRead = true, ScanIndexForward = false, ReturnConsumedCapacity = ReturnConsumedCapacity.TOTAL });
        var take = query.Take(3);
        var count = query.Count();
        var put = table.Put(Cat.Put);
        var delete = table.Delete(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId);
        var update = table.Update(Cat.GetByCompositeKey, (db, arg) => $"SET {db.HomeId} = {arg.HomeId}", x => x.Id);
        var returnNew = update.ReturnNew();

        await get.SendAsync(Key, CancellationToken.None);
        await query.SendAsync(QueryArgument, CancellationToken.None);
        await take.SendAsync(QueryArgument, CancellationToken.None);
        await count.SendAsync(QueryArgument, CancellationToken.None);
        await put.SendAsync(cat, CancellationToken.None);
        await delete.SendAsync(Key, CancellationToken.None);
        await update.SendAsync(Key, CancellationToken.None);
        await returnNew.SendAsync(Key, CancellationToken.None);

        AmazonDynamoDBRequest[] expected =
        [
            get.Build(Key),
            query.Build(QueryArgument),
            take.Build(QueryArgument),
            count.Build(QueryArgument),
            put.Build(cat),
            delete.Build(Key),
            update.Build(Key),
            returnNew.Build(Key),
        ];
        Assert.Equal(expected.Select(x => x.GetType()), client.Requests.Select(x => x.GetType()));
        client.Requests.Should().BeEquivalentTo(expected, x => x.RespectingRuntimeTypes().WithStrictOrdering());
        Assert.Equal(client.Requests, log.Select(x => x.Request));
    }

    private static IEnumerable<Dictionary<string, AttributeValue>?> NullAndEmpty => [null, []];
}
