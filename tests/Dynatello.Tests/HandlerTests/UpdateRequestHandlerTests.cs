using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using AutoFixture;
using NSubstitute;

namespace Dynatello.Tests.HandlerTests;

public class UpdateRequestHandlerTests
{
    [Theory]
    [InlineData("ALL_NEW")]
    [InlineData("ALL_OLD")]
    [InlineData("UPDATED_NEW")]
    [InlineData("UPDATED_OLD")]
    public async Task Send_SuccessMock_ShouldReturnAttributes(string returnValue)
    {
        var amazonDynamoDB = Substitute.For<IAmazonDynamoDB>();
        var update = Guid.NewGuid();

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
            .Configure(x => x with { ReturnValues = new ReturnValue(returnValue) })
            .Send((expected.Id, expected.HomeId), CancellationToken.None);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("None")]
    [InlineData(null)]
    public async Task Send_SuccessMock_ShouldNotReturnAttributes(string returnValue)
    {
        var amazonDynamoDB = Substitute.For<IAmazonDynamoDB>();
        var update = Guid.NewGuid();

        amazonDynamoDB
            .UpdateItemAsync(Arg.Any<UpdateItemRequest>())
            .Returns(new UpdateItemResponse { HttpStatusCode = System.Net.HttpStatusCode.OK });

        var actual = await new DynamoTable("TABLE", new HandlerOptions { AmazonDynamoDB = amazonDynamoDB })
            .Update(Cat.UpdateHome, (db, arg) => $"{db.HomeId} = {arg}", y => y.Id)
            .Configure(x => x with { ReturnValues = returnValue is not null ? new ReturnValue(returnValue) : null })
            .Send((Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        Assert.Equal(null, actual);
    }
}
