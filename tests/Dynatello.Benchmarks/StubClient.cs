using System.Globalization;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;

namespace Dynatello.Benchmarks;

internal sealed class StubClient(Dictionary<string, AttributeValue> item, int pageSize = 1, int pages = 1)
    : AmazonDynamoDBClient(new BasicAWSCredentials("stub", "stub"), new AmazonDynamoDBConfig { ServiceURL = "http://localhost:1" })
{
    private const string PageKey = "Page";

    private readonly List<Dictionary<string, AttributeValue>> _items = [.. Enumerable.Repeat(item, pageSize)];

    public override Task<GetItemResponse> GetItemAsync(GetItemRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(new GetItemResponse { Item = item });

    public override Task<PutItemResponse> PutItemAsync(PutItemRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(new PutItemResponse());

    public override Task<UpdateItemResponse> UpdateItemAsync(UpdateItemRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(new UpdateItemResponse { Attributes = request.ReturnValues == ReturnValue.ALL_NEW ? item : null });

    public override Task<DeleteItemResponse> DeleteItemAsync(DeleteItemRequest request, CancellationToken cancellationToken = default) =>
        Task.FromResult(new DeleteItemResponse());

    public override Task<QueryResponse> QueryAsync(QueryRequest request, CancellationToken cancellationToken = default)
    {
        var next = request.ExclusiveStartKey is { Count: > 0 } key ? int.Parse(key[PageKey].N, CultureInfo.InvariantCulture) + 1 : 1;

        return Task.FromResult(
            new QueryResponse
            {
                Items = _items,
                LastEvaluatedKey = next < pages
                    ? new() { [PageKey] = new() { N = next.ToString(CultureInfo.InvariantCulture) } }
                    : null,
            }
        );
    }
}
