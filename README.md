# Dynatello

[![NuGet version](https://img.shields.io/nuget/v/Dynatello?label=NuGet)](https://www.nuget.org/packages/Dynatello)
[![NuGet downloads](https://img.shields.io/nuget/dt/Dynatello?label=downloads)](https://www.nuget.org/packages/Dynatello)
[![Build status](https://img.shields.io/github/actions/workflow/status/inputfalken/Dynatello/dotnet.yml?branch=main&label=build)](https://github.com/inputfalken/Dynatello/actions/workflows/dotnet.yml)
[![License](https://img.shields.io/github/license/inputfalken/Dynatello)](LICENSE)

**Send DynamoDB requests through typed handlers that read from top to bottom.** Create a handler from a table, add
optional steps, and send it with your own types:

```mermaid
---
title: Steps of each operation
config:
  elk:
    layeringStrategy: LONGEST_PATH_SOURCE
---
flowchart LR
    DynamoTable --> Query & Get & Delete & Put & Update
    Query --> only
    Query --> last --> every
    Query --> every
    Get & Delete & Put & Update --> every
    Update --> ReturnNew --> every
    last ~~~ only

    subgraph Delete
        d1["Condition"]
    end

    subgraph Put
        direction TB
        MustBeNew ~~~ p1["Condition"]
    end

    subgraph Update
        direction TB
        MustExist ~~~ u1["Condition"]
    end

    subgraph Query
        direction TB
        Filter ~~~ OnIndex ~~~ OrderDescending
    end

    subgraph last["Last step"]
        direction TB
        Take ~~~ Count
    end

    subgraph every["Every operation"]
        direction TB
        SendAsync ~~~ Build
    end

    subgraph only["Only Query"]
        direction TB
        StreamAsync ~~~ SendPageAsync
    end
```

The boxes inside an operation are optional steps. `ReturnNew`, and either `Take` or `Count`, are optional too and come
last. Every operation also has the step `Configure`, for settings.

Dynatello is built on [DynamoDBGenerator](https://github.com/inputfalken/DynamoDB.SourceGenerator), which writes the
mapping code for your types at compile time.

## Installation

Requires .NET 10. Install the package, which includes the source generator:

```shell
dotnet add package Dynatello
```

Upgrading from 0.15? Call sites change, so read
[Upgrade from 0.15](https://github.com/inputfalken/Dynatello/wiki/Upgrade-from-0.15) first.

Moving from `DynamoDBContext`? Some values are stored in another way, so read
[Move from DynamoDBContext](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki/Move-from-DynamoDBContext) first.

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
var create = orders.Put(Order.Save).MustBeNew();

await create.SendAsync(new Order("1", "c1", 50m), cancellationToken);

// Load
var get = orders.Get(Order.ById, id => id);

Order? order = await get.SendAsync("1", cancellationToken);

// Query: db has the names in the table, arg has your values
var byCustomer = orders
    .Query(Order.FindByCustomer, (db, arg) => $"{db.CustomerId} = {arg.CustomerId}")
    .Filter((db, arg) => $"{db.Total} >= {arg.MinTotal}")
    .OnIndex("ByCustomer");

await foreach (Order found in byCustomer.StreamAsync(("c1", 10m), cancellationToken))
    Console.WriteLine(found);
```

## Operations

| Operation | Required | Steps |
|---|---|---|
| `Get` | key | `Configure` |
| `Query` | key condition | `Filter`, `OnIndex`, `OrderDescending`, `Configure`, then `Take` or `Count` |
| `Put` | item, when the argument has other values too | `MustBeNew`, `Condition`, `Configure` |
| `Update` | update expression, key | `MustExist`, `Condition`, `Configure`, then `ReturnNew` |
| `Delete` | key | `Condition`, `Configure` |

Create handlers once and reuse them. Every step returns a new handler, so use the returned value. Expressions are built
when the handler is created. Only `db` and `arg` can be used in their braces, so add every other value to the argument,
also constants.

Does the expression itself depend on the argument, for example on a `bool`? Add a third parameter, as in
`(db, arg, input) =>`, and choose the expression with `switch`, because `?:` needs a cast. The function then runs for
every request. Use `db` and `arg` only inside the expression that it returns, because DynamoDB refuses unused names and
values.

## Documentation

The [wiki](https://github.com/inputfalken/Dynatello/wiki) has diagrams and more examples:

| You want to | Read |
|---|---|
| Get, save, update and delete items | [Items](https://github.com/inputfalken/Dynatello/wiki/Items) |
| Find or count items, get the latest ones, use an index and read large results | [Queries](https://github.com/inputfalken/Dynatello/wiki/Queries) |
| Log, measure or change requests | [Pipelines](https://github.com/inputfalken/Dynatello/wiki/Pipelines) |
| Set up the client, dependency injection and settings | [Configuration](https://github.com/inputfalken/Dynatello/wiki/Configuration) |

There are also complete [samples](samples), and [benchmarks](https://inputfalken.github.io/Dynatello/) that show the
speed and memory use over time.
