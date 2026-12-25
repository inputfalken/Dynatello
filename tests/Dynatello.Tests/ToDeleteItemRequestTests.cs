using Amazon.DynamoDBv2.Model;
using AutoFixture;
using DynamoDBGenerator.Exceptions;
using FluentAssertions;

namespace Dynatello.Tests;

public class ToDeleteItemRequestTests
{
    [Fact]
    public void Build_CondtionalRequest_CompositeKeys_InvalidPartition()
    {
        var act = () =>
            new DynamoTable("TABLE")
                .Delete(Cat.GetByCompositeInvalidPartition, x => x.Id, x => x.HomeId)
                .Condition((x, y) => $"{x.Id} = {y.Id} AND {x.HomeId} = {y.HomeId}")
                .Build(("", Guid.Empty));

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_CondtionalRequest_CompositeKeys_InvalidRange()
    {
        var act = () =>
            new DynamoTable("TABLE")
                .Delete(Cat.GetByCompositeInvalidRange, x => x.Id, x => x.HomeId)
                .Condition((x, y) => $"{x.Id} = {y.Id} AND {x.HomeId} = {y.HomeId}")
                .Build((Guid.Empty, ""));

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_CondtionalRequest_CompositeKeys_InvalidPartitionAndRange()
    {
        var act = () =>
            new DynamoTable("TABLE")
                .Delete(Cat.GetByCompositeInvalidPartitionAndRange, x => x.Id, x => x.HomeId)
                .Condition((x, y) => $"{x.Id} = {y.Id} AND {x.HomeId} = {y.HomeId}")
                .Build((2.3, ""));

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_CondtionalRequest_WithInvalidPartitionKey()
    {
        var act = () =>
            new DynamoTable("TABLE")
                .Delete(Cat.GetByInvalidPartition, x => x)
                .Condition((x, y) => $"{x.Id} = {y}")
                .Build("TEST");

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_CondtionalRequest_PartitionKeyOnly()
    {
        var getCatByPartitionKey = new DynamoTable("TABLE")
            .Delete(Cat.GetById, x => x)
            .Condition((x, y) => $"{x.Id} = {y}");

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
                            ConditionExpression = "#Id = :p1",
                            ExpressionAttributeValues = new Dictionary<string, AttributeValue>()
                            {
                                {
                                    ":p1",
                                    new AttributeValue() { S = x.ToString() }
                                },
                            },
                            ExpressionAttributeNames = new Dictionary<string, string>()
                            {
                                { "#Id", "Id" },
                            },
                        }
                    )
            );
    }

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
                            ReturnConsumedCapacity = null,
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
    public void Build_Request_CompositeKeys_InvalidPartition()
    {
        var act = () =>
            new DynamoTable("TABLE")
                .Delete(Cat.GetByCompositeInvalidPartition, x => x.Id, x => x.HomeId)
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
                .Delete(Cat.GetByCompositeInvalidRange, x => x.Id, x => x.HomeId)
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
                .Delete(Cat.GetByCompositeInvalidPartitionAndRange, x => x.Id, x => x.HomeId)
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
                .Delete(Cat.GetByInvalidPartition, x => x)
                .Build("TEST");

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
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
                            ExpressionAttributeNames = null,
                            ReturnConsumedCapacity = null,
                        }
                    )
            );
    }

    [Fact]
    public void Build_Request_CompositeKeys()
    {
        var getCatByCompositeKeys = new DynamoTable("TABLE")
            .Delete(Cat.GetByCompositeKey, x => x.Id, x => x.HomeId);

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
                            ExpressionAttributeNames = null,
                            ReturnConsumedCapacity = null,
                        }
                    )
            );
    }
}
