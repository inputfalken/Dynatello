using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using AutoFixture;
using NSubstitute;

namespace Dynatello.Tests.HandlerTests;

public class GetRequestHandlerTests
{
    [Fact]
    public async Task Send_SuccessMock_ShouldReturnItem()
    {
        var amazonDynamoDB = Substitute.For<IAmazonDynamoDB>();
        var expected = Cat.Fixture.Create<Cat>();

        amazonDynamoDB
            .GetItemAsync(Arg.Any<GetItemRequest>())
            .Returns(
                new GetItemResponse
                {
                    HttpStatusCode = System.Net.HttpStatusCode.OK,
                    IsItemSet = true,
                    Item = Cat.GetById.Marshall(expected),
                }
            );

        var actual = await new DynamoTable("TABLE", new HandlerOptions { AmazonDynamoDB = amazonDynamoDB })
            .Get(Cat.GetById, x => x)
            .Send(expected.Id, CancellationToken.None);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task Send_MissingValue_ShouldReturnNull()
    {
        var amazonDynamoDB = Substitute.For<IAmazonDynamoDB>();
        var expected = Cat.Fixture.Create<Cat>();

        amazonDynamoDB
            .GetItemAsync(Arg.Any<GetItemRequest>())
            .Returns(new GetItemResponse { IsItemSet = false, Item = null });

        var actual = await new DynamoTable("TABLE", new HandlerOptions { AmazonDynamoDB = amazonDynamoDB })
            .Get(Cat.GetById, x => x)
            .Send(expected.Id, CancellationToken.None);

        Assert.Equal(null!, actual);
    }
}
