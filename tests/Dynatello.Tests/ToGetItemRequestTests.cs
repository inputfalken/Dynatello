using Amazon.DynamoDBv2.Model;
using AutoFixture;
using DynamoDBGenerator.Exceptions;
using FluentAssertions;

namespace Dynatello.Tests;

public class ToGetItemRequestTests
{
    [Fact]
    public void Build_Request_CompositeKeys_InvalidPartition()
    {
        var act = () =>
            new DynamoTable("TABLE")
                .Get(Cat.GetByCompositeInvalidPartition, x => x.Id, x => x.HomeId)
                .Build(("", Guid.Empty));

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_Request_CompositeKeys_InvalidRange()
    {
        var act = () =>
            new DynamoTable("TABLE")
                .Get(Cat.GetByCompositeInvalidRange, x => x.Id, x => x.HomeId)
                .Build((Guid.Empty, ""));

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_Request_CompositeKeys_InvalidPartitionAndRange()
    {
        var act = () =>
            new DynamoTable("TABLE")
                .Get(Cat.GetByCompositeInvalidPartitionAndRange, x => x.Id, x => x.HomeId)
                .Build((2.3, ""));

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_Request_WithInvalidPartitionKey()
    {
        var act = () =>
            new DynamoTable("TABLE")
                .Get(Cat.GetByInvalidPartition, x => x)
                .Build("TEST");

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_Request_PartitionKeyOnly()
    {
        var getCatByPartitionKey = new DynamoTable("TABLE")
            .Get(Cat.GetById, x => x);

        Cat.Fixture.CreateMany<Guid>()
            .Should()
            .AllSatisfy(x =>
                getCatByPartitionKey
                    .Build(x)
                    .Should()
                    .BeEquivalentTo(
                        new GetItemRequest
                        {
                            Key = new Dictionary<string, AttributeValue>
                            {
                                {
                                    nameof(Cat.Id),
                                    new AttributeValue { S = x.ToString() }
                                },
                            },
                            TableName = "TABLE",
                            ConsistentRead = null,
                            ExpressionAttributeNames = null,
                            ProjectionExpression = null,
                            ReturnConsumedCapacity = null,
                            AttributesToGet = null,
                        }
                    )
            );
    }

    [Fact]
    public void Build_Request_CompositeKeys()
    {
        var getCatByCompositeKeys = new DynamoTable("TABLE")
            .Get(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId);

        Cat.Fixture.CreateMany<(Guid PartitionKey, Guid RangeKey)>()
            .Should()
            .AllSatisfy(x =>
                getCatByCompositeKeys
                    .Build(x)
                    .Should()
                    .BeEquivalentTo(
                        new GetItemRequest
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
                            ConsistentRead = null,
                            ExpressionAttributeNames = null,
                            ProjectionExpression = null,
                            ReturnConsumedCapacity = null,
                            AttributesToGet = null,
                        }
                    )
            );
    }
}
