using Dynatello.Tests.HandlerTests;

namespace Dynatello.Tests;

internal static class TestTable
{
    internal static DynamoTable Create() => new("TABLE", new() { AmazonDynamoDB = new FakeClient() });
}
