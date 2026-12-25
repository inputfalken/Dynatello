using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using AutoFixture;
using NSubstitute;

namespace Dynatello.Tests.HandlerTests;

public class DeleteRequestHandlerTests
{
    [Fact]
    public async Task Send_SuccessMock_ShouldReturnItem()
    {
        var amazonDynamoDB = Substitute.For<IAmazonDynamoDB>();
        var expected = Cat.Fixture.Create<Cat>();

        amazonDynamoDB
            .DeleteItemAsync(Arg.Any<DeleteItemRequest>())
            .Returns(
                new DeleteItemResponse
                {
                    HttpStatusCode = System.Net.HttpStatusCode.OK,
                    Attributes = Cat.GetById.Marshall(expected),
                }
            );

        var actual = await new DynamoTable("TABLE", new HandlerOptions { AmazonDynamoDB = amazonDynamoDB })
            .Delete(Cat.GetById, x => x)
            .Configure(x => x with { ReturnValues = ReturnValue.ALL_OLD })
            .Send(expected.Id, CancellationToken.None);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task Send_MissingValue_ShouldReturnNull()
    {
        var amazonDynamoDB = Substitute.For<IAmazonDynamoDB>();
        var expected = Cat.Fixture.Create<Cat>();

        amazonDynamoDB
            .DeleteItemAsync(Arg.Any<DeleteItemRequest>())
            .Returns(new DeleteItemResponse { });

        var actual = await new DynamoTable("TABLE", new HandlerOptions { AmazonDynamoDB = amazonDynamoDB })
            .Delete(Cat.GetById, x => x)
            .Send(expected.Id, CancellationToken.None);

        Assert.Null(actual);
    }
}
