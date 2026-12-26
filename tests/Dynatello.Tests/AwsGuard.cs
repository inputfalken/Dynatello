using System.Runtime.CompilerServices;

namespace Dynatello.Tests;

internal static class AwsGuard
{
    [ModuleInitializer]
    internal static void Block() =>
        // The default client would otherwise send requests to the AWS account of whoever runs the tests.
        Environment.SetEnvironmentVariable("AWS_ENDPOINT_URL", "http://localhost:1");
}
