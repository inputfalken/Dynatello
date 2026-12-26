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

if (args is not [var id])
{
    Console.WriteLine("Reads a cat from the table TABLE in your AWS account. Pass its id, for example: dotnet run -- 1");
    return;
}

Cat? cat = await getById.Send(id, CancellationToken.None);
Console.WriteLine(cat);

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
