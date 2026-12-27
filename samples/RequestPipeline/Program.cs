using System.Diagnostics;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using DynamoDBGenerator.Attributes;
using Dynatello;

// DynamoDB Local needs credentials, but does not check them.
using var client = new AmazonDynamoDBClient(
    "local",
    "local",
    new AmazonDynamoDBConfig { ServiceURL = "http://localhost:8000" }
);

try
{
    await client.CreateTableAsync(
        new CreateTableRequest
        {
            TableName = "Cats",
            BillingMode = BillingMode.PAY_PER_REQUEST,
            AttributeDefinitions = [new(nameof(Cat.Id), ScalarAttributeType.S)],
            KeySchema = [new(nameof(Cat.Id), KeyType.HASH)],
        }
    );
}
catch (ResourceInUseException)
{
    // An earlier run created the table.
}

var cats = new DynamoTable(
    "Cats",
    new() { AmazonDynamoDB = client, RequestPipelines = [new RequestDurationConsoleLogger()] }
);

await cats.Put(Cat.Save).SendAsync(new("1", "Misty", 9.5), CancellationToken.None);
Cat? cat = await cats.Get(Cat.FromId, id => id).SendAsync("1", CancellationToken.None);
Console.WriteLine(cat);

public sealed class RequestDurationConsoleLogger : IRequestPipeline
{
    public async Task<AmazonWebServiceResponse> InvokeAsync(
        RequestContext requestContext,
        Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
    )
    {
        var stopwatch = Stopwatch.StartNew();

        var result = await continuation(requestContext);
        Console.WriteLine($"{requestContext.Request.GetType().Name}: {stopwatch.Elapsed}");

        return result;
    }
}

[DynamoDBMarshaller(AccessName = "Save")]
[DynamoDBMarshaller(AccessName = "FromId", ArgumentType = typeof(string))]
public partial record Cat([property: DynamoDBHashKey] string Id, string Name, double Cuteness);
