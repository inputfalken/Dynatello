using Amazon.DynamoDBv2.Model;
using AutoFixture;
using DynamoDBGenerator.Exceptions;
using FluentAssertions;

namespace Dynatello.Tests;

public class ToGetItemRequestTests
{
    [Fact]
    public void Build_Request_CompositeKeys_InvalidRange()
    {
        var act = () =>
            TestTable.Create()
                .Get(Cat.GetByCompositeInvalidRange, x => x.Id, x => x.HomeId)
                .Build((Guid.Empty, ""));

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_Request_WithInvalidPartitionKey()
    {
        var act = () =>
            TestTable.Create()
                .Get(Cat.GetByInvalidPartition, x => x)
                .Build("TEST");

        act.Should()
            .Throw<DynamoDBMarshallingException>()
            .WithMessage("Argument '*' must have the type '*', but has the type '*'*");
    }

    [Fact]
    public void Build_Request_PartitionKeyOnly()
    {
        var getCatByPartitionKey = TestTable.Create()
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
                        }
                    )
            );
    }

    [Fact]
    public void Build_Request_CompositeKeys()
    {
        var getCatByCompositeKeys = TestTable.Create()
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
                        }
                    )
            );
    }
}
