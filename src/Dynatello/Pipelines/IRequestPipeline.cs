using Amazon.Runtime;

namespace Dynatello;

/// <summary>
/// Runs code around the requests of a handler.
/// </summary>
public interface IRequestPipeline
{
    /// <summary>
    /// Called for each request, which for a query means once per page with the same request instance.
    /// </summary>
    /// <param name="requestContext">The request that is about to be sent.</param>
    /// <param name="continuation">Continues with the next pipeline, or sends the request after the last one.</param>
    /// <returns>The response, which must have the response type of the request.</returns>
    public Task<AmazonWebServiceResponse> Invoke(
        RequestContext requestContext,
        Func<RequestContext, Task<AmazonWebServiceResponse>> continuation
    );
}
