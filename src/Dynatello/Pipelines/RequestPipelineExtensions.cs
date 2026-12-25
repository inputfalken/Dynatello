using Amazon.DynamoDBv2;
using Amazon.Runtime;

namespace Dynatello;

internal static class RequestPipelineExtensions
{
    internal static Task<TResponse> SendRequest<TRequest, TResponse>(
        this HandlerOptions options,
        TRequest request,
        Func<IAmazonDynamoDB, TRequest, CancellationToken, Task<TResponse>> invocation,
        CancellationToken cancellationToken
    )
        where TRequest : AmazonDynamoDBRequest
        where TResponse : AmazonWebServiceResponse
    {
        return options.RequestPipelines.Count > 0
            ? WithPipeline(options, request, invocation, cancellationToken)
            : invocation(options.AmazonDynamoDB, request, cancellationToken);

        static async Task<TResponse> WithPipeline(
            HandlerOptions options,
            TRequest request,
            Func<IAmazonDynamoDB, TRequest, CancellationToken, Task<TResponse>> invocation,
            CancellationToken cancellationToken
        )
        {
            var pipeline = options.RequestPipelines.Compose(async x =>
                await invocation(options.AmazonDynamoDB, (TRequest)x.Request, x.CancellationToken).ConfigureAwait(false)
            );

            return (TResponse)await pipeline(new(request, cancellationToken)).ConfigureAwait(false);
        }
    }

    private static Func<RequestContext, Task<AmazonWebServiceResponse>> Compose(
        this IEnumerable<IRequestPipeline> pipelines,
        Func<RequestContext, Task<AmazonWebServiceResponse>> request
    ) => pipelines
        .Reverse()
        .Aggregate(request, (continuation, pipeline) => context => pipeline.Invoke(context, continuation));
}
