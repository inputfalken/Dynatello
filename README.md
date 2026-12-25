# Dynatello

[![NuGet version](https://img.shields.io/nuget/v/Dynatello?label=NuGet)](https://www.nuget.org/packages/Dynatello)
[![NuGet downloads](https://img.shields.io/nuget/dt/Dynatello?label=downloads)](https://www.nuget.org/packages/Dynatello)
[![Build status](https://img.shields.io/github/actions/workflow/status/inputfalken/Dynatello/dotnet.yml?branch=main&label=build)](https://github.com/inputfalken/Dynatello/actions/workflows/dotnet.yml)
[![License](https://img.shields.io/github/license/inputfalken/Dynatello)](LICENSE)

**Send DynamoDB requests through typed handlers that read from top to bottom.** Create a handler from a table, add
optional steps, and send it with your own types:

```mermaid
flowchart LR
    table["DynamoTable"] --> operation["Get, Query, Put,<br>Update or Delete"]
    operation --> steps["Filter, Condition,<br>OnIndex, Configure"]
    steps --> use["Send, Stream<br>or Build"]
```

Dynatello is built on [DynamoDBGenerator](https://github.com/inputfalken/DynamoDB.SourceGenerator), which writes the
mapping code for your types at compile time.

## Installation

Requires .NET 10. Install the package, which includes the source generator:

```shell
dotnet add package Dynatello
```

Upgrading from 0.15? Call sites change, so read
[Upgrade from 0.15](https://github.com/inputfalken/Dynatello/wiki/Upgrade-from-0.15) first.

## Example

```csharp
using Amazon.DynamoDBv2.DataModel;
using DynamoDBGenerator.Attributes;

[DynamoDBMarshaller(AccessName = "Save")]
[DynamoDBMarshaller(AccessName = "ById", ArgumentType = typeof(string))]
[DynamoDBMarshaller(AccessName = "FindByCustomer", ArgumentType = typeof((string CustomerId, decimal MinTotal)))]
public partial record Order(
    [property: DynamoDBHashKey] string Id,
    [property: DynamoDBGlobalSecondaryIndexHashKey("ByCustomer")] string CustomerId,
    decimal Total
);
```

```csharp
using Amazon.DynamoDBv2;
using Dynatello;

var orders = new DynamoTable("Orders", new() { AmazonDynamoDB = new AmazonDynamoDBClient() });

// Save, but only new items
var create = orders
    .Put(Order.Save)
    .Condition((db, _) => $"attribute_not_exists({db.Id})");

await create.Send(new Order("1", "c1", 50m), cancellationToken);

// Load
var get = orders.Get(Order.ById, id => id);

Order? order = await get.Send("1", cancellationToken);

// Query: db has the names in the table, arg has your values
var byCustomer = orders
    .Query(Order.FindByCustomer, (db, arg) => $"{db.CustomerId} = {arg.CustomerId}")
    .Filter((db, arg) => $"{db.Total} >= {arg.MinTotal}")
    .OnIndex("ByCustomer");

await foreach (Order found in byCustomer.Stream(("c1", 10m), cancellationToken))
    Console.WriteLine(found);
```

## Operations

| Operation | Required | Steps |
|---|---|---|
| `Get` | key | `Configure` |
| `Query` | key condition | `Filter`, `OnIndex`, `Configure` |
| `Put` | | `Condition`, `Configure` |
| `Update` | update expression, key | `Condition`, `Configure` |
| `Delete` | key | `Condition`, `Configure` |

Create handlers once and reuse them. Every step returns a new handler, so use the returned value.

## Documentation

The [wiki](https://github.com/inputfalken/Dynatello/wiki) has diagrams and more examples:

| You want to | Read |
|---|---|
| Get, save, update and delete items | [Items](https://github.com/inputfalken/Dynatello/wiki/Items) |
| Find items, use an index and read large results | [Queries](https://github.com/inputfalken/Dynatello/wiki/Queries) |
| Log, measure or change requests | [Pipelines](https://github.com/inputfalken/Dynatello/wiki/Pipelines) |
| Set up the client, dependency injection, settings and tests | [Configuration](https://github.com/inputfalken/Dynatello/wiki/Configuration) |
| Move to the new API | [Upgrade from 0.15](https://github.com/inputfalken/Dynatello/wiki/Upgrade-from-0.15) |

There are also complete samples:

- [Load an item](samples/ExtendDto)
- [Measure requests with a pipeline](samples/RequestPipeline)
- [A repository with all operations](samples/Repository)
