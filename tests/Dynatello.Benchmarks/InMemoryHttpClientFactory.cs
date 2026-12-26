using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using Amazon.Runtime;
using Dynatello.Benchmarks.Models;

namespace Dynatello.Benchmarks;

internal sealed class InMemoryHttpClientFactory(Order order, int pageSize) : HttpClientFactory
{
    public override HttpClient CreateHttpClient(IClientConfig clientConfig) => new(new Handler(order, pageSize));

    private sealed class Handler(Order order, int pageSize) : HttpMessageHandler
    {
        private static readonly byte[] Empty = "{}"u8.ToArray();

        private readonly byte[] _item = JsonSerializer.SerializeToUtf8Bytes(new { Item = Item(order) });

        private readonly byte[] _page = JsonSerializer.SerializeToUtf8Bytes(
            new { Items = Enumerable.Repeat(Item(order), pageSize), Count = pageSize, ScannedCount = pageSize }
        );

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Headers.GetValues("X-Amz-Target").Single() switch
            {
                "DynamoDB_20120810.GetItem" => _item,
                "DynamoDB_20120810.Query" => _page,
                "DynamoDB_20120810.PutItem" or "DynamoDB_20120810.UpdateItem" or "DynamoDB_20120810.DeleteItem" => Empty,
                var target => throw new InvalidOperationException($"No response for '{target}'."),
            };

            return Task.FromResult(
                new HttpResponseMessage
                {
                    RequestMessage = request,
                    Content = new ByteArrayContent(body)
                    {
                        Headers = { ContentType = new MediaTypeHeaderValue("application/x-amz-json-1.0") },
                    },
                }
            );
        }

        private static object Item(Order order) => new
        {
            Id = new { S = order.Id },
            CustomerId = new { S = order.CustomerId },
            Status = new { S = order.Status },
            Total = Number(order.Total),
            Created = new { S = order.Created.ToString("O", CultureInfo.InvariantCulture) },
            Lines = new
            {
                L = order.Lines.Select(x => new
                {
                    M = new { ProductId = new { S = x.ProductId }, Quantity = Number(x.Quantity), Price = Number(x.Price) },
                }),
            },
        };

        private static object Number(IFormattable value) => new { N = value.ToString(null, CultureInfo.InvariantCulture) };
    }
}
