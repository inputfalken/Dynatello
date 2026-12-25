using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using AutoFixture;
using NSubstitute;

namespace Dynatello.Tests.HandlerTests;

public class PutRequestHandlerTests
{
    [Fact]
    public async Task Send_SuccessMock_ShouldReturnAttributes()
    {
        var amazonDynamoDB = Substitute.For<IAmazonDynamoDB>();
        var expected = Cat.Fixture.Create<Cat>();

        amazonDynamoDB
            .PutItemAsync(Arg.Any<PutItemRequest>())
            .Returns(
                new PutItemResponse
                {
                    HttpStatusCode = System.Net.HttpStatusCode.OK,
                    Attributes = Cat.Put.Marshall(expected),
                }
            );

        var actual = await new DynamoTable("TABLE", new HandlerOptions { AmazonDynamoDB = amazonDynamoDB })
            .Put(Cat.Put)
            .Configure(x => x with { ReturnValues = ReturnValue.ALL_OLD })
            .Send(expected, CancellationToken.None);

        Assert.Equal(expected, actual);
    }
}
