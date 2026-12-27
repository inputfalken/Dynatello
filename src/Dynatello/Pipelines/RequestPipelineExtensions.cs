using Amazon.DynamoDBv2;
using Amazon.Runtime;

namespace Dynatello;

internal static class RequestPipelineExtensions
{
    extension(HandlerOptions options)
    {
        internal Func<TRequest, CancellationToken, Task<TResponse>> Sender<TRequest, TResponse>(
            Func<IAmazonDynamoDB, TRequest, CancellationToken, Task<TResponse>> invocation
        )
            where TRequest : AmazonDynamoDBRequest
            where TResponse : AmazonWebServiceResponse
        {
            if (options.RequestPipelines.Count is 0)
                return (x, y) => invocation(options.AmazonDynamoDB, x, y);

            var pipeline = options.RequestPipelines.Compose(async x =>
                await invocation(options.AmazonDynamoDB, (TRequest)x.Request, x.CancellationToken).ConfigureAwait(false)
            );

            return async (x, y) => (TResponse)await pipeline(new(x, y)).ConfigureAwait(false);
        }
    }

    extension(IEnumerable<IRequestPipeline> pipelines)
    {
        private Func<RequestContext, Task<AmazonWebServiceResponse>> Compose(
            Func<RequestContext, Task<AmazonWebServiceResponse>> request
        ) => pipelines
            .Reverse()
            .Aggregate(request, (continuation, pipeline) => context => pipeline.InvokeAsync(context, continuation));
    }
}
