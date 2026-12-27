using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Amazon.Runtime;
using Dynatello;

public sealed class RequestLogAnalyzer : IRequestPipeline
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        // The default encoder escapes the < and > in expressions.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public async Task<AmazonWebServiceResponse> InvokeAsync(
        RequestContext requestContext,
        Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
    )
    {
        var type = requestContext.Request.GetType();
        Console.WriteLine($"===== {type.Name} started =====");
        // Throws for binary attributes.
        Console.WriteLine(JsonSerializer.Serialize(requestContext.Request, type, JsonOptions));

        var stopwatch = Stopwatch.StartNew();
        var response = await continuation(requestContext);
        Console.WriteLine($"===== {type.Name} finished after '{stopwatch.Elapsed}' =====");

        return response;
    }
}
