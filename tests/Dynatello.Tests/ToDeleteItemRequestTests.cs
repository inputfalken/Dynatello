using Amazon.DynamoDBv2.Model;
using AutoFixture;
using FluentAssertions;

namespace Dynatello.Tests;

public class ToDeleteItemRequestTests
{
    [Fact]
    public void Build_CondtionalRequest_CompositeKeys()
    {
        var getCatByCompositeKeys = new DynamoTable("TABLE")
            .Delete(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId)
            .Condition((x, y) => $"{x.Id} = {y.Id} AND {x.HomeId} = {y.HomeId}");

        Cat.Fixture.CreateMany<(Guid PartitionKey, Guid RangeKey)>()
            .Should()
            .AllSatisfy(x =>
                getCatByCompositeKeys
                    .Build(x)
                    .Should()
                    .BeEquivalentTo(
                        new DeleteItemRequest
                        {
                            Key = new Dictionary<string, AttributeValue>
                            {
                                {
                                    nameof(Cat.Id),
                                    new AttributeValue { S = x.PartitionKey.ToString() }
                                },
                                {
                                    nameof(Cat.HomeId),
                                    new AttributeValue { S = x.RangeKey.ToString() }
                                },
                            },
                            TableName = "TABLE",
                            ConditionExpression = "#Id = :p1 AND #HomeId = :p2",
                            ExpressionAttributeValues = new Dictionary<string, AttributeValue>()
                            {
                                {
                                    ":p1",
                                    new AttributeValue() { S = x.PartitionKey.ToString() }
                                },
                                {
                                    ":p2",
                                    new AttributeValue() { S = x.RangeKey.ToString() }
                                },
                            },
                            ExpressionAttributeNames = new Dictionary<string, string>()
                            {
                                { "#Id", "Id" },
                                { "#HomeId", "HomeId" },
                            },
                        }
                    )
            );
    }

    [Fact]
    public void Build_Request_PartitionKeyOnly()
    {
        var getCatByPartitionKey = new DynamoTable("TABLE")
            .Delete(Cat.GetById, x => x);

        Cat.Fixture.CreateMany<Guid>()
            .Should()
            .AllSatisfy(x =>
                getCatByPartitionKey
                    .Build(x)
                    .Should()
                    .BeEquivalentTo(
                        new DeleteItemRequest
                        {
                            Key = new Dictionary<string, AttributeValue>
                            {
                                {
                                    nameof(Cat.Id),
                                    new AttributeValue { S = x.ToString() }
                                },
                            },
                            TableName = "TABLE",
                        }
                    )
            );
    }
}
