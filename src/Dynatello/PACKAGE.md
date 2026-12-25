**Send DynamoDB requests through typed handlers that read from top to bottom.**

Requires .NET 10. Install the package, which includes the [DynamoDBGenerator](https://www.nuget.org/packages/DynamoDBGenerator) source generator:

```shell
dotnet add package Dynatello
```

Add `[DynamoDBMarshaller]` to a type and create handlers for a table:

```csharp
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using DynamoDBGenerator.Attributes;
using Dynatello;

var cats = new DynamoTable("Cats", new() { AmazonDynamoDB = new AmazonDynamoDBClient() });

var getById = cats.Get(Cat.ById, id => id);

var create = cats
    .Put(Cat.Create)
    .Condition((db, _) => $"attribute_not_exists({db.Id})")
    .Configure(x => x with { ReturnConsumedCapacity = ReturnConsumedCapacity.TOTAL });

await create.Send(new Cat("1", "Misty"), CancellationToken.None);
Cat? cat = await getById.Send("1", CancellationToken.None);

[DynamoDBMarshaller(AccessName = "Create")]
[DynamoDBMarshaller(AccessName = "ById", ArgumentType = typeof(string))]
public partial record Cat([property: DynamoDBHashKey] string Id, string Name);
```

See the [README](https://github.com/inputfalken/Dynatello#readme) for queries, streaming, middleware and samples.

Upgrading from 0.15? Call sites change, so read [Upgrading from 0.15](https://github.com/inputfalken/Dynatello#upgrading-from-015) first.
