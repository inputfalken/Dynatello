using System.Net;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;

namespace Dynatello.Tests.HandlerTests;

internal sealed class FakeClient(params IEnumerable<Cat> pages)
    : AmazonDynamoDBClient(
        new BasicAWSCredentials("fake", "fake"),
        new AmazonDynamoDBConfig { ServiceURL = "http://localhost:1" }
    )
{
    private readonly Cat[] _pages = [.. pages];

    public List<AmazonDynamoDBRequest> Requests { get; } = [];

    public List<int> RequestedPages { get; } = [];

    public Dictionary<string, AttributeValue>? Attributes { get; init; }

    public override Task<QueryResponse> QueryAsync(QueryRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var page = request.ExclusiveStartKey is { } key ? int.Parse(key["Page"].N) : 0;
        Requests.Add(request);
        RequestedPages.Add(page);
        return Task.FromResult(
            new QueryResponse
            {
                HttpStatusCode = HttpStatusCode.OK,
                Items = _pages.Length is 0 ? null : [Cat.Put.Marshall(_pages[page])],
                LastEvaluatedKey =
                    _pages.Length is 0 ? null
                    : page + 1 < _pages.Length
                        ? new() { ["Page"] = new() { N = $"{page + 1}" }, ["Text"] = new() { S = "a" }, ["Binary"] = new() { B = new([1]) } }
                    : [],
            }
        );
    }

    public override Task<GetItemResponse> GetItemAsync(GetItemRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Requests.Add(request);
        return Task.FromResult(new GetItemResponse { Item = Attributes });
    }

    public override Task<PutItemResponse> PutItemAsync(PutItemRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Requests.Add(request);
        return Task.FromResult(new PutItemResponse { Attributes = Attributes });
    }

    public override Task<DeleteItemResponse> DeleteItemAsync(DeleteItemRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Requests.Add(request);
        return Task.FromResult(new DeleteItemResponse { Attributes = Attributes });
    }

    public override Task<UpdateItemResponse> UpdateItemAsync(UpdateItemRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Requests.Add(request);
        return Task.FromResult(new UpdateItemResponse { Attributes = Attributes });
    }
}
