using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using AutoFixture;
using DynamoDBGenerator.Attributes;
using FluentAssertions;

namespace Dynatello.Tests;

[DynamoDBMarshaller(
    EntityType = typeof(User),
    AccessName = "UpdateEmail",
    ArgumentType = typeof(UpdateUserEmail)
)]
public partial class ToUpdateItemRequestTests
{
    private readonly Fixture _fixture = new();

    [Fact]
    public void ArgumentTypeProvided_WithConditionExpression_ShouldIncludeUpdateAndConditionExpressionFields()
    {
        var update = new DynamoTable("TABLE")
            .Update(
                UpdateEmail,
                (x, y) => $"SET {x.Email} = {y.UserEmail}, {x.Metadata.ModifiedAt} = {y.TimeStamp}",
                y => y.UserId,
                y => y.UserEmail
            );

        var conditionFirst = update
            .Condition((x, y) => $"{x.Id} = {y.UserId} AND {x.Email} <> {y.UserEmail}")
            .Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW });

        var conditionLast = update
            .Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW })
            .Condition((x, y) => $"{x.Id} = {y.UserId} AND {x.Email} <> {y.UserEmail}");

        _fixture.CreateMany<UpdateUserEmail>().Should().AllSatisfy(x => Expected(x, conditionLast.Build));
        _fixture
            .CreateMany<UpdateUserEmail>()
            .Should()
            .AllSatisfy(x => Expected(x, conditionFirst.Build));

        static void Expected(
            UpdateUserEmail updateUserEmail,
            Func<UpdateUserEmail, UpdateItemRequest> build
        ) =>
            build(updateUserEmail)
                .Should()
                .BeEquivalentTo(
                    new UpdateItemRequest
                    {
                        ConditionExpression = "#Id = :p3 AND #Email <> :p1",
                        ExpressionAttributeNames = new Dictionary<string, string>
                        {
                            { "#Id", nameof(User.Id) },
                            { "#Email", nameof(User.Email) },
                            { "#Metadata", nameof(User.Metadata) },
                            { "#ModifiedAt", nameof(User.Metadata.ModifiedAt) },
                        },
                        ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                        {
                            {
                                ":p1",
                                new AttributeValue { S = updateUserEmail.UserEmail }
                            },
                            {
                                ":p2",
                                new AttributeValue { S = updateUserEmail.TimeStamp.ToString("O") }
                            },
                            {
                                ":p3",
                                new AttributeValue { S = updateUserEmail.UserId }
                            },
                        },
                        Key = new Dictionary<string, AttributeValue>
                        {
                            {
                                nameof(User.Id),
                                new AttributeValue { S = updateUserEmail.UserId }
                            },
                            {
                                nameof(User.Email),
                                new AttributeValue { S = updateUserEmail.UserEmail }
                            },
                        },
                        ReturnValues = ReturnValue.ALL_NEW,
                        TableName = "TABLE",
                        UpdateExpression = "SET #Email = :p1, #Metadata.#ModifiedAt = :p2",
                    }
                );
    }

    [Fact]
    public void ArgumentTypeProvided_WithoutConditionExpression_ShouldOnlyIncludeUpdateExpressionFields()
    {
        var builder = new DynamoTable("TABLE")
            .Update(
                UpdateEmail,
                (x, y) => $"SET {x.Email} = {y.UserEmail}, {x.Metadata.ModifiedAt} = {y.TimeStamp}",
                y => y.UserId,
                y => y.UserEmail
            );

        _fixture
            .CreateMany<UpdateUserEmail>()
            .Should()
            .AllSatisfy(updateUserEmail =>
                builder
                    .Build(updateUserEmail)
                    .Should()
                    .BeEquivalentTo(
                        new UpdateItemRequest
                        {
                            ExpressionAttributeNames = new Dictionary<string, string>
                            {
                                { "#Email", nameof(User.Email) },
                                { "#Metadata", nameof(User.Metadata) },
                                { "#ModifiedAt", nameof(User.Metadata.ModifiedAt) },
                            },
                            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                            {
                                {
                                    ":p1",
                                    new AttributeValue { S = updateUserEmail.UserEmail }
                                },
                                {
                                    ":p2",
                                    new AttributeValue
                                    {
                                        S = updateUserEmail.TimeStamp.ToString("O"),
                                    }
                                },
                            },
                            Key = new Dictionary<string, AttributeValue>
                            {
                                {
                                    nameof(User.Id),
                                    new AttributeValue { S = updateUserEmail.UserId }
                                },
                                {
                                    nameof(User.Email),
                                    new AttributeValue { S = updateUserEmail.UserEmail }
                                },
                            },
                            TableName = "TABLE",
                            UpdateExpression = "SET #Email = :p1, #Metadata.#ModifiedAt = :p2",
                        }
                    )
            );
    }
}
