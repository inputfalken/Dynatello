using Amazon.DynamoDBv2.DataModel;
using DynamoDBGenerator.Attributes;

namespace Dynatello.Tests;

[DynamoDBMarshaller(AccessName = "Put")]
[DynamoDBMarshaller(AccessName = "GetByCompositeKey", ArgumentType = typeof((Guid Id, Guid HomeId)))]
[DynamoDBMarshaller(AccessName = "GetByCompositeInvalidRange", ArgumentType = typeof((Guid Id, string HomeId)))]
public sealed partial record Dog(
    [property: DynamoDBHashKey] Guid Id,
    [property: DynamoDBRangeKey] Guid HomeId,
    string Name
);
