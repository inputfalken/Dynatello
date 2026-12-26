using System.Text.Json;
using Amazon.DynamoDBv2;

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

// DynamoDB Local needs credentials, but does not check them.
using var client = new AmazonDynamoDBClient(
    "local",
    "local",
    new AmazonDynamoDBConfig { ServiceURL = "http://localhost:8000" }
);

await DynamoDBEmployeeRepository.EnsureTableIsCreated(client, cts.Token);
IEmployeeRepository repository = new DynamoDBEmployeeRepository(client);

Employee[] employees =
[
    new("IT", "someEmail@test.com", "Andersson", ["Software Development"], new(DateTime.UtcNow)),
    new("Sales", "erik@test.com", "Lind", ["Negotiation"], new(DateTime.UtcNow)),
    new("Sales", "maria@test.com", "Berg", ["Customer Support"], new(DateTime.UtcNow)),
];

Console.WriteLine("Deleting employees from an earlier run");
foreach (var employee in employees)
    await repository.DeleteEmployee(employee.Department, employee.Email, cts.Token);

Console.WriteLine("Creating employees");
foreach (var employee in employees)
    await repository.CreateEmployee(employee, cts.Token);

Console.WriteLine("Querying employees");
var queried = await repository.QueryByDepartment("Sales", "erik", DateTime.UtcNow, cts.Token);

Console.WriteLine("Searching by email");
var found = await repository.SearchByEmail("maria@test.com", cts.Token);

Console.WriteLine("Getting employee");
var original = await repository.GetPersonById("IT", "someEmail@test.com", cts.Token);

Console.WriteLine("Updating employee");
var updated = await repository.UpdateLastName("IT", "someEmail@test.com", "Sparrow", cts.Token);

foreach (var employee in queried)
    Console.WriteLine($"Queried: {JsonSerializer.Serialize(employee)}");
foreach (var employee in found)
    Console.WriteLine($"Found: {JsonSerializer.Serialize(employee)}");
Console.WriteLine($"Original: {JsonSerializer.Serialize(original)}");
Console.WriteLine($"Updated: {JsonSerializer.Serialize(updated)}");
