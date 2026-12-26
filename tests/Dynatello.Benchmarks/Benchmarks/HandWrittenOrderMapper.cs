using System.Globalization;
using Amazon.DynamoDBv2.Model;
using Dynatello.Benchmarks.Models;

namespace Dynatello.Benchmarks.Benchmarks;

internal static class HandWrittenOrderMapper
{
    internal static Dictionary<string, AttributeValue> Marshall(Order order) => new(6)
    {
        ["Id"] = new() { S = order.Id },
        ["CustomerId"] = new() { S = order.CustomerId },
        ["Status"] = new() { S = order.Status },
        ["Total"] = new() { N = order.Total.ToString(CultureInfo.InvariantCulture) },
        ["Created"] = new() { S = order.Created.ToString("O", CultureInfo.InvariantCulture) },
        ["Lines"] = new()
        {
            L = order.Lines.ConvertAll(static x => new AttributeValue
            {
                M = new(3)
                {
                    ["ProductId"] = new() { S = x.ProductId },
                    ["Quantity"] = new() { N = x.Quantity.ToString(CultureInfo.InvariantCulture) },
                    ["Price"] = new() { N = x.Price.ToString(CultureInfo.InvariantCulture) },
                },
            }),
        },
    };

    internal static Order Unmarshall(Dictionary<string, AttributeValue> item) => new()
    {
        Id = item["Id"].S,
        CustomerId = item["CustomerId"].S,
        Status = item["Status"].S,
        Total = decimal.Parse(item["Total"].N, CultureInfo.InvariantCulture),
        Created = DateTime.ParseExact(item["Created"].S, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
        Lines = item["Lines"].L.ConvertAll(static x => new OrderLine
        {
            ProductId = x.M["ProductId"].S,
            Quantity = int.Parse(x.M["Quantity"].N, CultureInfo.InvariantCulture),
            Price = decimal.Parse(x.M["Price"].N, CultureInfo.InvariantCulture),
        }),
    };
}
