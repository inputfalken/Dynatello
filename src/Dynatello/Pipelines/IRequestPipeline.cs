using Amazon.Runtime;

namespace Dynatello;

/// <summary>
/// Defines code that runs around the requests of a handler, for example to log, measure or change them.
/// </summary>
/// <remarks>
/// Add it to <see cref="HandlerOptions.RequestPipelines"/>. One instance serves every request, so it must support concurrent calls.
/// </remarks>
/// <example>
/// <code><![CDATA[
/// public sealed class DurationLogger : IRequestPipeline
/// {
///     public async Task<AmazonWebServiceResponse> InvokeAsync(
///         RequestContext requestContext,
///         Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
///     )
///     {
///         var stopwatch = Stopwatch.StartNew();
///         var response = await continuation(requestContext);
///         Console.WriteLine(stopwatch.Elapsed);
///
///         return response;
///     }
/// }
/// ]]></code>
/// </example>
public interface IRequestPipeline
{
    /// <summary>
    /// Called for each request, which for a query means once per page.
    /// </summary>
    /// <param name="requestContext">The request that is about to be sent.</param>
    /// <param name="continuation">A function that continues with the next pipeline, or sends the request after the last one.</param>
    /// <returns>A task that, when awaited, produces the response, which must have the response type of the request.</returns>
    public Task<AmazonWebServiceResponse> InvokeAsync(
        RequestContext requestContext,
        Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
    );
}
