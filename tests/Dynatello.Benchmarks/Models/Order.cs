using Amazon.DynamoDBv2.DataModel;
using DynamoDBGenerator.Attributes;

namespace Dynatello.Benchmarks.Models;

[DynamoDBTable(TableName)]
[DynamoDBMarshaller(AccessName = "Save")]
[DynamoDBMarshaller(AccessName = "ById", ArgumentType = typeof(string))]
[DynamoDBMarshaller(AccessName = "ChangeStatus", ArgumentType = typeof((string Id, string Status, string Expected)))]
[DynamoDBMarshaller(AccessName = "ByCustomer", ArgumentType = typeof(string))]
[DynamoDBMarshaller(AccessName = "ByCustomerAndTotal", ArgumentType = typeof((string CustomerId, decimal MinTotal)))]
public sealed partial record Order
{
    public const string TableName = "Orders";
    public const string CustomerIndex = "ByCustomer";

    [DynamoDBHashKey]
    public required string Id { get; set; }

    [DynamoDBGlobalSecondaryIndexHashKey(CustomerIndex)]
    public required string CustomerId { get; set; }

    public required string Status { get; set; }
    public required decimal Total { get; set; }
    public required DateTime Created { get; set; }
    public required List<OrderLine> Lines { get; set; }
}
