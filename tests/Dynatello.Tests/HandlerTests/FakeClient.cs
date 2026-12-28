using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;

namespace Dynatello.Tests.HandlerTests;

internal sealed class FakeClient(IEnumerable<Cat[]>? pages = null)
    : AmazonDynamoDBClient(
        new BasicAWSCredentials("fake", "fake"),
        new AmazonDynamoDBConfig { ServiceURL = "http://localhost:1" }
    )
{
    private readonly Cat[][] _pages = [.. pages ?? []];

    public List<AmazonDynamoDBRequest> Requests { get; } = [];

    public IEnumerable<int> RequestedPages => Requests.OfType<QueryRequest>().Select(PageOf);

    public IEnumerable<int?> RequestedLimits => Requests.OfType<QueryRequest>().Select(x => x.Limit);

    public Func<Cat, bool> Filter { get; init; } = _ => true;

    public Dictionary<string, AttributeValue>? Attributes { get; init; }

    public Dictionary<string, AttributeValue>? KeyAfterLastPage { get; init; }

    public Exception? Error { get; init; }

    public override Task<QueryResponse> QueryAsync(QueryRequest request, CancellationToken cancellationToken = default)
    {
        var page = PageOf(request);
        var read = _pages.Length is 0 ? [] : _pages[page];
        var found = read.Where(Filter).Select(Cat.Put.Marshall).ToList();
        return Respond(
            request,
            new QueryResponse
            {
                Items = _pages.Length is 0 ? null : found,
                Count = found.Count,
                ScannedCount = read.Length,
                LastEvaluatedKey = page + 1 < _pages.Length
                    ? new() { ["Page"] = new() { N = $"{page + 1}" } }
                    : KeyAfterLastPage,
            },
            cancellationToken
        );
    }

    public override Task<GetItemResponse> GetItemAsync(GetItemRequest request, CancellationToken cancellationToken = default) =>
        Respond(request, new GetItemResponse { Item = Attributes }, cancellationToken);

    public override Task<PutItemResponse> PutItemAsync(PutItemRequest request, CancellationToken cancellationToken = default) =>
        Respond(request, new PutItemResponse { Attributes = Attributes }, cancellationToken);

    public override Task<DeleteItemResponse> DeleteItemAsync(DeleteItemRequest request, CancellationToken cancellationToken = default) =>
        Respond(request, new DeleteItemResponse { Attributes = Attributes }, cancellationToken);

    public override Task<UpdateItemResponse> UpdateItemAsync(UpdateItemRequest request, CancellationToken cancellationToken = default) =>
        Respond(request, new UpdateItemResponse { Attributes = Attributes }, cancellationToken);

    private static int PageOf(QueryRequest request) =>
        request.ExclusiveStartKey is { } key ? int.Parse(key["Page"].N) : 0;

    private Task<TResponse> Respond<TResponse>(AmazonDynamoDBRequest request, TResponse response, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Requests.Add(request);
        return Error is null ? Task.FromResult(response) : Task.FromException<TResponse>(Error);
    }
}
