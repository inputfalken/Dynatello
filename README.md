# Dynatello

## What does the library do?

Offers a unified API based on the source generated low-level API provided from [DynamoDB.SourceGenerator](https://github.com/inputfalken/DynamoDB.SourceGenerator). 

## Features

* Reads from top to bottom: required parts are arguments, optional parts are steps after them.
* Request handlers that send the request and convert the response.
* Streaming of large queries, one page at a time.
* Middleware support through `IRequestPipeline`.

## Installation

Add the following NuGet package as a dependency to your project.

[![DynamoDBGenerator][1]][2]

[1]: https://img.shields.io/nuget/v/Dynatello.svg?label=Dynatello
[2]: https://www.nuget.org/packages/Dynatello

## Overview

```csharp
var employees = new DynamoTable("Employees", new() { AmazonDynamoDB = client });

IQueryRequestHandler<Search, Employee> search = employees
    .Query(Employee.Search, (db, arg) => $"{db.Department} = {arg.Department}")
    .Filter((db, arg) => $"{db.LastName} = {arg.LastName}")
    .OnIndex("DepartmentLookup")
    .Configure(x => x with { PageSize = 25 });

IReadOnlyList<Employee> all = await search.Send(arg, cancellationToken);

await foreach (Employee employee in search.Stream(arg, cancellationToken))
    Console.WriteLine(employee);
```

| Operation | Required | Steps |
| --- | --- | --- |
| `Get` | key | `Configure` |
| `Query` | key condition | `Filter`, `OnIndex`, `Configure` |
| `Put` | | `Condition`, `Configure` |
| `Update` | update expression, key | `Condition`, `Configure` |
| `Delete` | key | `Condition`, `Configure` |

* `Configure` is optional and changes settings such as `ReturnValues`, `PageSize` and `ConsistentRead`. It cannot change the table, key or expressions.
* An `IRequestPipeline` can change anything else on the AWS SDK request.
* Every step returns a new handler, so use the returned value.
* `PageSize` is called `Limit` in DynamoDB. `Send` reads all pages, so use `Stream` to stop early.
* `Build` returns the request without sending it.

## Example
All examples can be found through the links.

### Extend DTO's
[Extend a DTO to contain the marshaller functionality:](samples/ExtendDto)

```csharp
using Amazon.DynamoDBv2.DataModel;
using DynamoDBGenerator.Attributes;
using Dynatello;

var cats = new DynamoTable("TABLE");
IRequestHandler<string, Cat?> getById = cats.Get(Cat.FromId, arg => arg);

if (args.Length == 1)
{
    Cat? response = await getById.Send(args[0], CancellationToken.None);

    Console.WriteLine(response);
}
else
{
    throw new NotImplementedException();
}

[DynamoDBMarshaller(AccessName = "FromId", ArgumentType = typeof(string))]
public partial record Cat([property: DynamoDBHashKey] string Id, string Name, double Cuteness);
```


### Request middleware
[Every `IRequestHandler<TArg, TResponse>` supports middlewares:](samples/RequestPipeline)

```csharp
using System.Diagnostics;
using Amazon.DynamoDBv2.DataModel;
using Amazon.Runtime;
using DynamoDBGenerator.Attributes;
using Dynatello;

var cats = new DynamoTable(
    "TABLE",
    new() { RequestPipelines = [new RequestDurationConsoleLogger()] }
);
IRequestHandler<string, Cat?> getById = cats.Get(Cat.FromId, arg => arg);

if (args.Length == 1)
{
    Cat? response = await getById.Send(args[0], CancellationToken.None);

    Console.WriteLine(response);
}
else
{
    throw new NotImplementedException();
}

public class RequestDurationConsoleLogger : IRequestPipeline
{
    public async Task<AmazonWebServiceResponse> Invoke(
        RequestContext requestContext,
        Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
    )
    {
        var stopwatch = Stopwatch.StartNew();

        var result = await continuation(requestContext);
        Console.WriteLine($"Duration: {stopwatch.Elapsed}");

        return result;
    }
}

[DynamoDBMarshaller(AccessName = "FromId", ArgumentType = typeof(string))]
public partial record Cat([property: DynamoDBHashKey] string Id, string Name, double Cuteness);
```


### Repository
[Through a repository pattern:](samples/Repository)

```csharp
using Amazon.DynamoDBv2;
using Dynatello;

public partial class DynamoDBEmployeeRepository : IEmployeeRepository
{
    private readonly IRequestHandler<(string department, string email), Employee?> _getEmployee;
    private readonly IRequestHandler<(string department, string email), Employee?> _deleteEmployee;
    private readonly IRequestHandler<string, IReadOnlyList<Employee>> _queryByEmail;
    private readonly IRequestHandler<Employee, Employee?> _createEmployee;
    private readonly IRequestHandler<
        (string Department, string EmailPrefix, DateTime MustBeLessThan),
        IReadOnlyList<Employee>
    > _queryByDepartment;
    private readonly IRequestHandler<
        (string Department, string Email, string NewLastname),
        Employee?
    > _updateLastname;

    private readonly IAmazonDynamoDB _database;

    public DynamoDBEmployeeRepository(IAmazonDynamoDB dynamoDB)
    {
        _database = dynamoDB;
        var employees = new DynamoTable(
            TableName,
            new() { AmazonDynamoDB = dynamoDB, RequestPipelines = [new RequestLogAnalyzer()] }
        );

        _deleteEmployee = employees.Delete(Employee.GetEmployee, arg => arg.department, arg => arg.email);

        _getEmployee = employees.Get(Employee.GetEmployee, arg => arg.department, arg => arg.email);

        _queryByEmail = employees
            .Query(Employee.GetByEmail, (db, arg) => $"{db.Email} = {arg}")
            .OnIndex("EmailLookup");

        _createEmployee = employees
            .Put(Employee.Create)
            .Condition((db, arg) => $"{db.Department} <> {arg.Department} AND {db.Email} <> {arg.Email}");

        _queryByDepartment = employees
            .Query(
                Employee.Query,
                (db, arg) => $"{db.Department} = {arg.Department} and begins_with({db.Email}, {arg.EmailPrefix})"
            )
            .Filter((db, arg) => $"{db.Metadata.Timestamp} < {arg.MustBeLessThan}");

        _updateLastname = employees
            .Update(
                Employee.UpdateLastname,
                (db, arg) => $"SET {db.LastName} = {arg.NewLastname}",
                partitionKey: arg => arg.Department,
                rangeKey: arg => arg.Email
            )
            .Condition((db, _) => $"attribute_exists({db.Department})")
            .Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW });
    }

    public Task<Employee?> GetPersonById(
        string department,
        string email,
        CancellationToken cancellationToken
    ) => _getEmployee.Send((department, email), cancellationToken);

    public Task<IReadOnlyList<Employee>> SearchByEmail(
        string email,
        CancellationToken cancellationToken
    ) => _queryByEmail.Send(email, cancellationToken);

    public Task<Employee?> CreateEmployee(Employee employee, CancellationToken cancellationToken) =>
        _createEmployee.Send(employee, cancellationToken);

    public Task<IReadOnlyList<Employee>> QueryByDepartment(
        string department,
        string emailStartsWith,
        DateTime updatedBefore,
        CancellationToken cancellationToken
    ) => _queryByDepartment.Send((department, emailStartsWith, updatedBefore), cancellationToken);

    public Task<Employee?> UpdateLastName(
        string department,
        string email,
        string lastname,
        CancellationToken cancellationToken
    ) => _updateLastname.Send((department, email, lastname), cancellationToken);

    public Task DeleteEmployee(
        string department,
        string email,
        CancellationToken cancellationToken
    ) => _deleteEmployee.Send((department, email), cancellationToken);
}
```

## Upgrading from 0.15

| Before | Now |
| --- | --- |
| `Cat.GetById.OnTable("TABLE").ToGetRequestHandler(x => x.ToGetRequestBuilder())` | `new DynamoTable("TABLE").Get(Cat.GetById, arg => arg)` |
| `WithKeyConditionExpression` and `WithUpdateExpression` | Argument of `Query` and `Update` |
| `WithFilterExpression` | `Filter` |
| `WithConditionExpression` | `Condition` |
| `with { IndexName = "INDEX" }` | `OnIndex("INDEX")` |
| `with { ReturnValues = ReturnValue.ALL_OLD }` | `Configure(x => x with { ReturnValues = ReturnValue.ALL_OLD })` |
| `with { Limit = 10 }` | `Configure(x => x with { PageSize = 10 })` |
| `ToUpdateItemRequestBuilder((x, y) => x.Keys(y.Id, y.Email))` | Key arguments of `Update`: `y => y.Id, y => y.Email` |
| `ToRequestBuilderFactory()...Build(arg)` | `Build(arg)` on the handler |
| `x => x.RequestsPipelines.Add(...)` | `RequestPipelines = [...]` in `HandlerOptions` |
| Custom `IRequestBuilder` | `handler.Configure(x => x with { PageSize = size }).Send(arg, token)` for each call |
| `IRequestPipeLine` | `IRequestPipeline` |
| `context is RequestContext<QueryRequest>` | `context.Request is QueryRequest` |

* Everything is in the namespace `Dynatello`.
* Get, put, update and delete require the item to be a class.
* Key selectors return `object`, so wrap a stored selector for a value type: `arg => selector(arg)`.
* DynamoDBGenerator 3.0.0 can change how items are stored, so read [Migrate to 3.0.0](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki/Migrate-to-3.0.0) first.
