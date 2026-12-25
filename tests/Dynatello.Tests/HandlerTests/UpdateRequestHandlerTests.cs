using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using AutoFixture;
using NSubstitute;

namespace Dynatello.Tests.HandlerTests;

public class UpdateRequestHandlerTests
{
    [Fact]
    public async Task Send_SuccessMock_ShouldReturnAttributes()
    {
        var amazonDynamoDB = Substitute.For<IAmazonDynamoDB>();
        var expected = Cat.Fixture.Create<Cat>();
        amazonDynamoDB
            .UpdateItemAsync(Arg.Any<UpdateItemRequest>())
            .Returns(
                new UpdateItemResponse
                {
                    HttpStatusCode = System.Net.HttpStatusCode.OK,
                    Attributes = Cat.UpdateHome.Marshall(expected),
                }
            );

        var actual = await new DynamoTable("TABLE", new HandlerOptions { AmazonDynamoDB = amazonDynamoDB })
            .Update(Cat.UpdateHome, (db, arg) => $"{db.HomeId} = {arg}", y => y.Id)
            .Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW })
            .Send((expected.Id, expected.HomeId), CancellationToken.None);

        Assert.Equal(expected, actual);
    }
}
