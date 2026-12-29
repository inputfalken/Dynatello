using System.Runtime.CompilerServices;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using AutoFixture;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using Dynatello.Tests.HandlerTests;
using FluentAssertions;

namespace Dynatello.Tests;

public class DynamoTableTests
{
    private static readonly (Guid Id, double MinimumCuteness) Argument = (Guid.Empty, 2);

    private static readonly WriteSettings Write = new()
    {
        ReturnValues = ReturnValue.ALL_OLD,
        ReturnValuesOnConditionCheckFailure = ReturnValuesOnConditionCheckFailure.ALL_OLD,
        ReturnConsumedCapacity = ReturnConsumedCapacity.TOTAL,
        ReturnItemCollectionMetrics = ReturnItemCollectionMetrics.SIZE,
    };

    [Fact]
    public void Configure_EveryOperation_SetsAllSettingsOnTheRequest()
    {
        var table = TestTable.Create();

        table.Get(Cat.GetById, x => x)
            .Configure(x => x with { ConsistentRead = true, ReturnConsumedCapacity = ReturnConsumedCapacity.TOTAL })
            .Build(Guid.Empty)
            .Should().BeEquivalentTo(new { ConsistentRead = true, ReturnConsumedCapacity = ReturnConsumedCapacity.TOTAL });
        table.Query(Cat.QueryWithCuteness, (x, y) => $"{x.Id} = {y.Id}")
            .Configure(x => x with
            {
                PageSize = 7,
                ConsistentRead = true,
                ScanIndexForward = false,
                Select = Select.ALL_ATTRIBUTES,
                ReturnConsumedCapacity = ReturnConsumedCapacity.TOTAL,
            })
            .Build(Argument)
            .Should().BeEquivalentTo(
                new
                {
                    Limit = 7,
                    ConsistentRead = true,
                    ScanIndexForward = false,
                    Select = Select.ALL_ATTRIBUTES,
                    ReturnConsumedCapacity = ReturnConsumedCapacity.TOTAL,
                }
            );
        table.Put(Cat.Put).Configure(_ => Write).Build(Cat.Fixture.Create<Cat>())
            .Should().BeEquivalentTo(Write);
        table.Delete(Cat.GetById, x => x).Configure(_ => Write).Build(Guid.Empty)
            .Should().BeEquivalentTo(Write);
        table.Update(Cat.UpdateHome, (x, y) => $"SET {x.HomeId} = {y.HomeId}", y => y.Id).Configure(_ => Write).Build(default)
            .Should().BeEquivalentTo(Write);
    }

    [Fact]
    public void Configure_CalledTwice_KeepsEarlierSettingsWithoutChangingTheFirstHandler()
    {
        var table = TestTable.Create();
        var first = table
            .Query(Cat.QueryWithCuteness, (x, y) => $"{x.Id} = {y.Id}")
            .Configure(x => x with { PageSize = 1 });

        first.Configure(x => x with { ConsistentRead = true }).Build(Argument)
            .Should().BeEquivalentTo(new { Limit = 1, ConsistentRead = true });
        first.Build(Argument).ConsistentRead.Should().BeNull();
        table.Get(Cat.GetById, x => x)
            .Configure(x => x with { ConsistentRead = true })
            .Configure(x => x with { ReturnConsumedCapacity = ReturnConsumedCapacity.TOTAL })
            .Build(Guid.Empty)
            .ConsistentRead.Should().BeTrue();
        table.Put(Cat.Put)
            .Configure(_ => Write)
            .Configure(x => x with { ReturnConsumedCapacity = null })
            .Build(Cat.Fixture.Create<Cat>())
            .ReturnValues.Should().Be(ReturnValue.ALL_OLD);
        table.Delete(Cat.GetById, x => x)
            .Configure(_ => Write)
            .Configure(x => x with { ReturnConsumedCapacity = null })
            .Build(Guid.Empty)
            .ReturnValues.Should().Be(ReturnValue.ALL_OLD);
        table.Update(Cat.UpdateHome, (x, y) => $"SET {x.HomeId} = {y.HomeId}", y => y.Id)
            .Configure(_ => Write)
            .Configure(x => x with { ReturnConsumedCapacity = null })
            .Build(default)
            .ReturnValues.Should().Be(ReturnValue.ALL_OLD);
    }

    [Fact]
    public void Configure_FromTheArgument_SetsTheSettingsOfEachRequest()
    {
        var table = TestTable.Create();
        var other = Guid.NewGuid();
        var allNew = Write with { ReturnValues = ReturnValue.ALL_NEW };
        var query = table
            .Query(Cat.QueryPage, (x, y) => $"{x.Id} = {y.Id}")
            .Configure((x, arg) => x with { PageSize = arg.PageSize });

        query.Build((Guid.Empty, 7)).Limit.Should().Be(7);
        query.Build((Guid.Empty, 8)).Limit.Should().Be(8);
        table.Get(Cat.GetById, x => x).Configure((x, arg) => x with { ConsistentRead = arg == other }).Build(other)
            .ConsistentRead.Should().BeTrue();
        table.Put(Cat.Put).Configure((x, arg) => arg.Name is "" ? Write : x).Build(Cat.Fixture.Create<Cat>() with { Name = "" })
            .Should().BeEquivalentTo(Write);
        table.Delete(Cat.GetById, x => x).Configure((x, arg) => arg == other ? Write : x).Build(other)
            .Should().BeEquivalentTo(Write);
        table.Update(Cat.UpdateHome, (x, y) => $"SET {x.HomeId} = {y.HomeId}", y => y.Id)
            .Configure((x, arg) => arg.Id == other ? allNew : x)
            .Build((other, Guid.Empty))
            .Should().BeEquivalentTo(allNew);
    }

    [Fact]
    public void Configure_WithAndWithoutTheArgument_LastOneWins()
    {
        var arg = (Guid.Empty, PageSize: 7);
        var query = TestTable.Create()
            .Query(Cat.QueryPage, (x, y) => $"{x.Id} = {y.Id}")
            .Configure(x => x with { PageSize = 1, ConsistentRead = true })
            .Configure((x, arg) => x with { PageSize = arg.PageSize, ScanIndexForward = false });

        query.Configure(x => x with { PageSize = 2 }).Build(arg)
            .Should().BeEquivalentTo(new { Limit = 2, ConsistentRead = true, ScanIndexForward = false });
        query.Configure((x, _) => x with { PageSize = x.PageSize + 1 }).Build(arg)
            .Should().BeEquivalentTo(new { Limit = 8, ConsistentRead = true, ScanIndexForward = false });
        query.Build(arg)
            .Should().BeEquivalentTo(new { Limit = 7, ConsistentRead = true, ScanIndexForward = false });
    }

    [Fact]
    public void Configure_RefusedValueFromTheArgument_ThrowsWhenTheRequestIsBuilt()
    {
        var table = TestTable.Create();
        var query = table
            .Query(Cat.QueryPage, (x, y) => $"{x.Id} = {y.Id}")
            .Configure((x, arg) => x with { PageSize = arg.PageSize });
        var put = table.Put(Cat.Put).Configure((x, _) => x with { ReturnValues = ReturnValue.ALL_NEW });
        var delete = table.Delete(Cat.GetById, x => x).Configure((x, _) => x with { ReturnValues = ReturnValue.ALL_NEW });

        Assert.Throws<ArgumentOutOfRangeException>(() => query.Build((Guid.Empty, 0)));
        Assert.Throws<ArgumentException>("configure", () => put.Build(Cat.Fixture.Create<Cat>()));
        Assert.Throws<ArgumentException>("configure", () => delete.Build(Guid.Empty));
    }

    [Fact]
    public void Configure_RefusedValueAfterFunctionWithTheArgument_ThrowsBeforeAnyRequest()
    {
        var query = TestTable.Create().Query(Cat.GetById, (x, y) => $"{x.Id} = {y}").Configure((x, _) => x);

        Assert.Throws<ArgumentOutOfRangeException>(() => query.Configure(x => x with { PageSize = 0 }));
    }

    [Fact]
    public void Configure_BeforeOrAfterOtherSteps_BuildsTheSameRequest()
    {
        var table = TestTable.Create();
        var cat = Cat.Fixture.Create<Cat>();
        var query = table.Query(Cat.QueryWithCuteness, (x, y) => $"{x.Id} = {y.Id}");
        var put = table.Put(Cat.Put);
        var delete = table.Delete(Cat.GetById, x => x);
        var update = table.Update(Cat.UpdateHome, (x, y) => $"SET {x.HomeId} = {y.HomeId}", y => y.Id);

        query.OrderDescending().Configure((x, _) => x with { PageSize = 7 }).OnIndex("INDEX").Filter((x, _) => $"attribute_exists({x.Name})").Build(Argument)
            .Should().BeEquivalentTo(
                query.Filter((x, _) => $"attribute_exists({x.Name})").OnIndex("INDEX").Configure((x, _) => x with { PageSize = 7 }).OrderDescending().Build(Argument)
            )
            .And.BeEquivalentTo(new { Limit = 7, ScanIndexForward = false, IndexName = "INDEX", FilterExpression = "attribute_exists(#Name)" });
        put.Configure(_ => Write).MustBeNew().Condition((x, _) => $"attribute_not_exists({x.Name})").Build(cat)
            .Should().BeEquivalentTo(put.MustBeNew().Condition((x, _) => $"attribute_not_exists({x.Name})").Configure(_ => Write).Build(cat))
            .And.BeEquivalentTo(Write)
            .And.BeEquivalentTo(new { ConditionExpression = "(attribute_not_exists(#Id)) AND (attribute_not_exists(#Name))" });
        delete.Configure(_ => Write).Condition((x, _) => $"attribute_exists({x.Id})").Build(cat.Id)
            .Should().BeEquivalentTo(delete.Condition((x, _) => $"attribute_exists({x.Id})").Configure(_ => Write).Build(cat.Id))
            .And.BeEquivalentTo(Write);
        update.Configure(_ => Write).MustExist().Condition((x, _) => $"attribute_exists({x.Name})").Build(default)
            .Should().BeEquivalentTo(update.MustExist().Condition((x, _) => $"attribute_exists({x.Name})").Configure(_ => Write).Build(default))
            .And.BeEquivalentTo(Write)
            .And.BeEquivalentTo(new { ConditionExpression = "(attribute_exists(#Id)) AND (attribute_exists(#Name))" });
    }

    [Fact]
    public void TakeAndCount_AfterEveryOtherStep_KeepTheRestOfTheRequest()
    {
        var query = TestTable.Create()
            .Query(Cat.QueryWithCuteness, (x, y) => $"{x.Id} = {y.Id}")
            .Filter((x, y) => $"{x.Cuteness} > {y.MinimumCuteness}")
            .OnIndex("INDEX")
            .Configure((x, _) => x with { PageSize = 7, ConsistentRead = true, Select = Select.ALL_ATTRIBUTES })
            .OrderDescending();
        var expected = query.Build(Argument);

        expected.Limit = 10;
        query.Take(10).Build(Argument).Should().BeEquivalentTo(expected);
        expected.Limit = null;
        expected.Select = Select.COUNT;
        query.Count().Build(Argument).Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void ReturnNew_AfterOtherSteps_OnlyReplacesReturnValues()
    {
        var update = TestTable.Create()
            .Update(Cat.UpdateHome, (x, y) => $"SET {x.HomeId} = {y.HomeId}", y => y.Id)
            .MustExist()
            .Configure((_, _) => Write);
        var expected = update.Build(default);
        expected.ReturnValues = ReturnValue.ALL_NEW;

        update.ReturnNew().Build(default).Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void MustExist_TypeWithRangeKey_RequiresTheKeyWithoutChangingTheFirstHandler()
    {
        var update = TestTable.Create().Update(Dog.GetByCompositeKey, (_, y) => $"SET Home = {y.HomeId}", y => y.Id, y => y.HomeId);

        update.MustExist().Build(default).Should().BeEquivalentTo(
            new
            {
                ConditionExpression = "attribute_exists(#Id)",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#Id"] = "Id" },
            }
        );
        update.Build(default).ConditionExpression.Should().BeNull();
    }

    [Fact]
    public void MustBeNew_TypeWithRangeKey_RequiresAFreeKeyWithoutChangingTheFirstHandler()
    {
        var dog = Cat.Fixture.Create<Dog>();
        var put = TestTable.Create().Put(Dog.Put);

        put.MustBeNew().Build(dog).Should().BeEquivalentTo(
            new
            {
                ConditionExpression = "attribute_not_exists(#Id)",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#Id"] = "Id" },
                ExpressionAttributeValues = default(Dictionary<string, AttributeValue>),
            }
        );
        put.Build(dog).ConditionExpression.Should().BeNull();
    }

    [Fact]
    public void MustBeNew_TypeWithoutPartitionKey_Throws() =>
        Assert.Throws<InvalidOperationException>(() => TestTable.Create().Put(Toy.Put).MustBeNew());

    [Fact]
    public void Create_KeyDoesNotMatchTheType_ThrowsBeforeAnyRequest()
    {
        var table = TestTable.Create();
        Func<object>[] withoutRangeKey =
        [
            () => table.Get(Dog.GetByCompositeKey, x => x.Id),
            () => table.Update(Dog.GetByCompositeKey, (x, _) => $"REMOVE {x.Name}", x => x.Id),
            () => table.Update(Dog.GetByCompositeKey, (x, _, _) => $"REMOVE {x.Name}", x => x.Id),
            () => table.Delete(Dog.GetByCompositeKey, x => x.Id),
        ];

        Assert.All(withoutRangeKey, x => Assert.Throws<ArgumentException>("rangeKey", x));
        Assert.Throws<ArgumentException>("rangeKey", () => table.Get(Cat.UpdateHome, x => x.Id, x => x.HomeId));
        Assert.Throws<InvalidOperationException>(() => table.Get(Toy.Put, x => x.Name));
    }

    [Fact]
    public void Update_WholeArgumentAsValue_BuildsMapAndPartitionKey()
    {
        var arg = (Id: Guid.NewGuid(), HomeId: Guid.NewGuid());

        TestTable.Create().Update(Cat.UpdateHome, (_, y) => $"SET Home = {y}", y => y.Id).Build(arg)
            .Should().BeEquivalentTo(
                new
                {
                    Key = new Dictionary<string, AttributeValue> { ["Id"] = new() { S = $"{arg.Id}" } },
                    ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                    {
                        [":p1"] = new() { M = new() { ["Id"] = new() { S = $"{arg.Id}" }, ["HomeId"] = new() { S = $"{arg.HomeId}" } } },
                    },
                }
            );
    }

    [Fact]
    public void Update_TypeWithRangeKey_SetsBothKeys()
    {
        var table = TestTable.Create();
        var arg = (Id: Guid.NewGuid(), HomeId: Guid.NewGuid());
        var key = new Dictionary<string, AttributeValue> { ["Id"] = new() { S = $"{arg.Id}" }, ["HomeId"] = new() { S = $"{arg.HomeId}" } };

        table.Update(Dog.GetByCompositeKey, (x, _) => $"REMOVE {x.Name}", y => y.Id, y => y.HomeId).Build(arg).Key.Should().BeEquivalentTo(key);
        table.Update(Dog.GetByCompositeKey, (x, _, _) => $"REMOVE {x.Name}", y => y.Id, y => y.HomeId).Build(arg).Key.Should().BeEquivalentTo(key);
    }

    [Fact]
    public void Create_NullArgument_ThrowsBeforeAnyRequest()
    {
        var table = TestTable.Create();
        var get = table.Get(Cat.GetById, x => x);
        var query = table.Query(Cat.GetById, (x, y) => $"{x.Id} = {y}");
        var put = table.Put(Cat.Put);
        var update = table.Update(Cat.GetById, (x, y) => $"SET {x.HomeId} = {y}", x => x);
        var delete = table.Delete(Cat.GetById, x => x);
        (string Parameter, Func<object> Create)[] creates =
        [
            ("tableName", () => new DynamoTable(null!, new() { AmazonDynamoDB = new FakeClient() })),
            ("options", () => new DynamoTable("TABLE", null!)),
            ("value", () => new HandlerOptions { AmazonDynamoDB = null! }),
            ("value", () => new HandlerOptions { AmazonDynamoDB = new FakeClient(), RequestPipelines = null! }),
            ("marshaller", () => table.Get<Cat, Guid, Cat.CatNames, Cat.GuidValues>(null!, x => x)),
            ("marshaller", () => table.Query<Cat, Guid, Cat.CatNames, Cat.GuidValues>(null!, (x, y) => $"{x.Id} = {y}")),
            ("marshaller", () => table.Put<Cat, Cat.CatNames, Cat.CatValues>(null!)),
            ("marshaller", () => table.Update<Cat, Guid, Cat.CatNames, Cat.GuidValues>(null!, (x, y) => $"SET {x.HomeId} = {y}", x => x)),
            ("marshaller", () => table.Delete<Cat, Guid, Cat.CatNames, Cat.GuidValues>(null!, x => x)),
            ("marshaller", () => table.Put<Cat, Cat, Cat.CatNames, Cat.CatValues>(null!, x => x)),
            ("item", () => table.Put(Cat.Put, null!)),
            ("partitionKey", () => table.Get(Cat.GetById, null!)),
            ("keyCondition", () => table.Query(Cat.GetById, (Func<Cat.CatNames, Cat.GuidValues, FormattableString>)null!)),
            ("keyCondition", () => table.Query(Cat.GetById, (Func<Cat.CatNames, Cat.GuidValues, Guid, FormattableString>)null!)),
            ("update", () => table.Update(Cat.GetById, (Func<Cat.CatNames, Cat.GuidValues, FormattableString>)null!, x => x)),
            ("update", () => table.Update(Cat.GetById, (Func<Cat.CatNames, Cat.GuidValues, Guid, FormattableString>)null!, x => x)),
            ("filter", () => query.Filter((Func<Cat.CatNames, Cat.GuidValues, FormattableString>)null!)),
            ("filter", () => query.Filter((Func<Cat.CatNames, Cat.GuidValues, Guid, FormattableString>)null!)),
            ("indexName", () => query.OnIndex(null!)),
            ("count", () => query.Take(null!)),
            ("condition", () => put.Condition((Func<Cat.CatNames, Cat.CatValues, FormattableString>)null!)),
            ("condition", () => put.Condition((Func<Cat.CatNames, Cat.CatValues, Cat, FormattableString>)null!)),
            ("condition", () => update.Condition((Func<Cat.CatNames, Cat.GuidValues, FormattableString>)null!)),
            ("condition", () => update.Condition((Func<Cat.CatNames, Cat.GuidValues, Guid, FormattableString>)null!)),
            ("condition", () => delete.Condition((Func<Cat.CatNames, Cat.GuidValues, FormattableString>)null!)),
            ("condition", () => delete.Condition((Func<Cat.CatNames, Cat.GuidValues, Guid, FormattableString>)null!)),
            ("configure", () => get.Configure((Func<GetSettings, GetSettings>)null!)),
            ("configure", () => get.Configure((Func<GetSettings, Guid, GetSettings>)null!)),
            ("configure", () => query.Configure((Func<QuerySettings, QuerySettings>)null!)),
            ("configure", () => query.Configure((Func<QuerySettings, Guid, QuerySettings>)null!)),
            ("configure", () => put.Configure((Func<WriteSettings, WriteSettings>)null!)),
            ("configure", () => put.Configure((Func<WriteSettings, Cat, WriteSettings>)null!)),
            ("configure", () => update.Configure((Func<WriteSettings, WriteSettings>)null!)),
            ("configure", () => update.Configure((Func<WriteSettings, Guid, WriteSettings>)null!)),
            ("configure", () => delete.Configure((Func<WriteSettings, WriteSettings>)null!)),
            ("configure", () => delete.Configure((Func<WriteSettings, Guid, WriteSettings>)null!)),
        ];

        Assert.All(creates, x => Assert.Throws<ArgumentNullException>(x.Parameter, x.Create));
    }

    [Fact]
    public void HandlerOptions_Client_IsRequired()
    {
        typeof(HandlerOptions).GetProperty(nameof(HandlerOptions.AmazonDynamoDB))
            .Should().BeDecoratedWith<RequiredMemberAttribute>();
    }

    [Fact]
    public void Create_EmptyName_Throws()
    {
        var query = TestTable.Create().Query(Cat.GetById, (x, y) => $"{x.Id} = {y}");

        Assert.Throws<ArgumentException>("tableName", () => new DynamoTable("", new() { AmazonDynamoDB = new FakeClient() }));
        Assert.Throws<ArgumentException>("indexName", () => query.OnIndex(""));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Configure_PageSizeBelowOne_Throws(int pageSize)
    {
        var query = TestTable.Create().Query(Cat.GetById, (x, y) => $"{x.Id} = {y}");

        Assert.Throws<ArgumentOutOfRangeException>(() => query.Configure(x => x with { PageSize = pageSize }));
        query.Configure(x => x with { PageSize = 1 }).Build(Guid.Empty).Limit.Should().Be(1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Take_LessThanOne_Throws(int count)
    {
        var query = TestTable.Create().Query(Cat.QueryPage, (x, y) => $"{x.Id} = {y.Id}");
        var fromArgument = query.Take(x => x.PageSize);

        Assert.Throws<ArgumentOutOfRangeException>("count", () => query.Take(count));
        Assert.Throws<ArgumentOutOfRangeException>("count", () => fromArgument.Build((Guid.Empty, count)));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>("count", () => fromArgument.SendAsync((Guid.Empty, count), CancellationToken.None));
    }

    [Theory]
    [InlineData("COUNT")]
    [InlineData("SPECIFIC_ATTRIBUTES")]
    public void Configure_UnsupportedSelect_Throws(string value)
    {
        var query = TestTable.Create().Query(Cat.GetById, (x, y) => $"{x.Id} = {y}");

        Assert.Throws<ArgumentOutOfRangeException>(() => query.Configure(x => x with { Select = value }));
    }

    [Theory]
    [InlineData("UPDATED_OLD")]
    [InlineData("UPDATED_NEW")]
    public void Configure_OnlyUpdatedAttributes_Throws(string returnValue)
    {
        var update = TestTable.Create().Update(Cat.UpdateHome, (x, y) => $"SET {x.HomeId} = {y.HomeId}", y => y.Id);

        Assert.Throws<ArgumentOutOfRangeException>(() => update.Configure(x => x with { ReturnValues = returnValue }));
    }

    [Fact]
    public void Configure_NewItem_ThrowsUnlessUpdate()
    {
        var table = TestTable.Create();

        Assert.Throws<ArgumentException>("configure", () => table.Put(Cat.Put).Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW }));
        Assert.Throws<ArgumentException>(
            "configure",
            () => table.Delete(Cat.GetById, x => x).Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW })
        );
        table.Update(Cat.UpdateHome, (x, y) => $"SET {x.HomeId} = {y.HomeId}", y => y.Id)
            .Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW })
            .Build(default)
            .ReturnValues.Should().Be(ReturnValue.ALL_NEW);
    }

    [Fact]
    public void Condition_CalledThreeTimes_CombinesWithAnd()
    {
        const string expected = "((attribute_exists(#Id)) AND (attribute_exists(#Name))) AND (attribute_exists(#Cuteness))";
        var table = TestTable.Create();

        table.Delete(Cat.GetById, x => x)
            .Condition((x, _) => $"attribute_exists({x.Id})")
            .Condition((x, _) => $"attribute_exists({x.Name})")
            .Condition((x, _, _) => $"attribute_exists({x.Cuteness})")
            .Build(Guid.Empty)
            .ConditionExpression.Should().Be(expected);
        table.Put(Cat.Put)
            .Condition((x, _) => $"attribute_exists({x.Id})")
            .Condition((x, _) => $"attribute_exists({x.Name})")
            .Condition((x, _, _) => $"attribute_exists({x.Cuteness})")
            .Build(Cat.Fixture.Create<Cat>())
            .ConditionExpression.Should().Be(expected);
        table.Update(Cat.UpdateHome, (x, y) => $"SET {x.HomeId} = {y.HomeId}", y => y.Id)
            .Condition((x, _) => $"attribute_exists({x.Id})")
            .Condition((x, _) => $"attribute_exists({x.Name})")
            .Condition((x, _, _) => $"attribute_exists({x.Cuteness})")
            .Build(default)
            .ConditionExpression.Should().Be(expected);
    }

    [Fact]
    public void Build_ExpressionsWithoutNames_LeaveNamesNull()
    {
        var table = TestTable.Create();

        table.Query(Cat.QueryWithCuteness, (_, y) => $"Id = {y.Id}").Build(Argument)
            .ExpressionAttributeNames.Should().BeNull();
        table.Update(Cat.UpdateHome, (_, y) => $"SET HomeId = {y.HomeId}", y => y.Id).Build(default)
            .ExpressionAttributeNames.Should().BeNull();
        table.Update(Cat.UpdateHome, (_, y, _) => $"SET HomeId = {y.HomeId}", y => y.Id).Build(default)
            .ExpressionAttributeNames.Should().BeNull();
        table.Delete(Cat.GetById, x => x).Condition((_, y) => $"Id = {y}").Build(Guid.Empty)
            .ExpressionAttributeNames.Should().BeNull();
        table.Put(Cat.Put).Condition((_, y) => $"Id <> {y.Id}").Build(Cat.Fixture.Create<Cat>())
            .ExpressionAttributeNames.Should().BeNull();
    }

    [Fact]
    public void Filter_CalledThreeTimes_CombinesWithoutChangingTheFirstHandler()
    {
        var query = TestTable.Create().Query(Cat.QueryWithCuteness, (x, y) => $"{x.Id} = {y.Id}");
        var first = query.Filter((x, y) => $"{x.Cuteness} > {y.MinimumCuteness} OR {x.Cuteness} = {y.MinimumCuteness}");
        var third = first
            .Filter((x, _) => $"attribute_exists({x.Name})")
            .Filter((x, _) => $"attribute_exists({x.Cuteness})");

        query.Build(Argument).ExpressionAttributeValues.Should().ContainSingle();
        first.Build(Argument).FilterExpression.Should().Be("#Cuteness > :p2 OR #Cuteness = :p2");
        third.Build(Argument).FilterExpression
            .Should().Be("((#Cuteness > :p2 OR #Cuteness = :p2) AND (attribute_exists(#Name))) AND (attribute_exists(#Cuteness))");
    }

    [Theory]
    [InlineData("(a = b OR c = d)", "(a = b OR c = d) AND (e = f)")]
    [InlineData("(a = b) OR (c = d)", "((a = b) OR (c = d)) AND (e = f)")]
    [InlineData(" (a = b OR (c = d)) ", " (a = b OR (c = d))  AND (e = f)")]
    public void Filter_WithParentheses_AddsOnlyTheMissing(string first, string expected)
    {
        TestTable.Create()
            .Query(Cat.QueryWithCuteness, (x, y) => $"{x.Id} = {y.Id}")
            .Filter((_, _) => FormattableStringFactory.Create(first))
            .Filter((_, _) => $"(e = f)")
            .Build(Argument)
            .FilterExpression.Should().Be(expected);
    }

    [Fact]
    public void Build_ReusedHandler_DoesNotShareNamesOrValuesBetweenRequests()
    {
        var other = (Id: Guid.NewGuid(), MinimumCuteness: 3d);
        var handler = TestTable.Create().Query(Cat.QueryWithCuteness, (x, y) => $"{x.Id} = {y.Id}");

        var first = handler.Build(Argument);
        first.ExpressionAttributeNames.Clear();
        var second = handler.Build(other);

        first.ExpressionAttributeValues[":p1"].S.Should().Be($"{Argument.Id}");
        second.ExpressionAttributeValues[":p1"].S.Should().Be($"{other.Id}");
        second.ExpressionAttributeNames.Should().ContainKey("#Id");
    }

    [Fact]
    public void Build_CapturedVariableChanged_KeepsTheExpression()
    {
        FormattableString expression = $"a";
        var table = TestTable.Create();
        var query = table.Query(Cat.QueryWithCuteness, (_, _) => expression);
        var update = table.Update(Cat.UpdateHome, (_, _) => expression, y => y.Id);
        var delete = table.Delete(Cat.GetById, x => x).Condition((_, _) => expression);
        var put = table.Put(Cat.Put).Condition((_, _) => expression);

        expression = $"b";

        query.Build(Argument).KeyConditionExpression.Should().Be("a");
        update.Build(default).UpdateExpression.Should().Be("a");
        delete.Build(Guid.Empty).ConditionExpression.Should().Be("a");
        put.Build(Cat.Fixture.Create<Cat>()).ConditionExpression.Should().Be("a");
    }

    public static TheoryData<object?> NotFromTheParameters =>
        [null, 1, 2.5, true, DayOfWeek.Friday, Guid.Empty, "", "Name", "#Name", "#Id.#Name", "#Id OR #Id", ":", ":p1 OR :p1", ":p1)"];

    [Theory]
    [MemberData(nameof(NotFromTheParameters))]
    public void Create_OtherValueInBraces_Throws(object? value)
    {
        var table = TestTable.Create();
        var query = table.Query(Cat.GetById, (x, y) => $"{x.Id} = {y}");
        var update = table.Update(Cat.GetById, (x, y) => $"SET {x.HomeId} = {y}", x => x);

        Assert.Throws<ArgumentException>("keyCondition", () => table.Query(Cat.GetById, (x, _) => $"{x.Id} = {value}"));
        Assert.Throws<ArgumentException>("filter", () => query.Filter((x, _) => $"{x.Id} = {value}"));
        Assert.Throws<ArgumentException>("update", () => table.Update(Cat.GetById, (x, _) => $"SET {x.Id} = {value}", x => x));
        Assert.Throws<ArgumentException>("condition", () => update.Condition((x, _) => $"{x.Id} = {value}"));
        Assert.Throws<ArgumentException>("condition", () => table.Delete(Cat.GetById, x => x).Condition((x, _) => $"{x.Id} = {value}"));
        Assert.Throws<ArgumentException>("condition", () => table.Put(Cat.Put).Condition((x, _) => $"{x.Id} = {value}"));
    }

    public static TheoryData<FormattableString> NoExpression => [null!, $"", $" ", $"{(FormattableString)$""}"];

    [Theory]
    [MemberData(nameof(NoExpression))]
    public void Create_FunctionReturnsNoExpression_Throws(FormattableString expression)
    {
        var table = TestTable.Create();
        var query = table.Query(Cat.GetById, (x, y) => $"{x.Id} = {y}");
        var update = table.Update(Cat.GetById, (x, y) => $"SET {x.HomeId} = {y}", x => x);

        Assert.Throws<ArgumentException>("keyCondition", () => table.Query(Cat.GetById, (_, _) => expression));
        Assert.Throws<ArgumentException>("filter", () => query.Filter((_, _) => expression));
        Assert.Throws<ArgumentException>("update", () => table.Update(Cat.GetById, (_, _) => expression, x => x));
        Assert.Throws<ArgumentException>("condition", () => update.Condition((_, _) => expression));
        Assert.Throws<ArgumentException>("condition", () => table.Delete(Cat.GetById, x => x).Condition((_, _) => expression));
        Assert.Throws<ArgumentException>("condition", () => table.Put(Cat.Put).Condition((_, _) => expression));
    }

    [Fact]
    public void Filter_PartFromAnotherFunction_IsIncludedAndChecked()
    {
        var query = TestTable.Create().Query(Cat.QueryWithCuteness, (x, y) => $"{x.Id} = {y.Id}");

        query.Filter((x, y) => $"{IsCute(x, y)} AND attribute_exists({x.Name})").Build(Argument).FilterExpression
            .Should().Be("#Cuteness > :p2 AND attribute_exists(#Name)");
        query.Filter((x, y) => $"{IsCute(x, y)}{(FormattableString)$""}").Build(Argument).FilterExpression.Should().Be("#Cuteness > :p2");
        query.Filter((x, y) => $"{Not(IsCute(x, y))}").Build(Argument).FilterExpression.Should().Be("NOT #Cuteness > :p2");
        Assert.Throws<ArgumentException>("filter", () => query.Filter((x, _) => $"{IsNamed(x, "Misty")} AND attribute_exists({x.Id})"));
        Assert.Throws<ArgumentException>("filter", () => query.Filter((x, _) => $"{Not(IsNamed(x, "Misty"))}"));

        static FormattableString Not(FormattableString part) => $"NOT {part}";

        static FormattableString IsCute(Cat.CatNames names, Cat.GuidIddoubleMinimumCutenessValues values) =>
            $"{names.Cuteness} > {values.MinimumCuteness}";

        static FormattableString IsNamed(Cat.CatNames names, string name) => $"{names.Name} = {name}";
    }

    [Fact]
    public void Filter_TextOutsideBraces_IsKept()
    {
        TestTable.Create()
            .Query(Cat.QueryWithCuteness, (x, y) => $"{x.Id} = {y.Id}")
            .Filter((x, _) => $"{x.Name}[0] = {x.Name}.math AND {{}}")
            .Filter((x, _, _) => $"{x.Cuteness} < :perfect")
            .Build(Argument)
            .FilterExpression.Should().Be("(#Name[0] = #Name.math AND {}) AND (#Cuteness < :perfect)");
    }

    [Fact]
    public void Build_NullArgument_ThrowsBeforeTheFunctionsRun()
    {
        var table = TestTable.Create();
        var update = table.Update(Cat.GetByInvalidPartition, (db, arg) => $"SET {db.Name} = {arg}", x => x.ToString());
        var delete = table.Delete(Cat.GetByInvalidPartition, x => x.ToString()).Condition((db, arg) => $"{db.Name} = {arg}");
        var query = table.Query(Cat.GetByInvalidPartition, (db, arg, input) => input.Length switch { _ => $"{db.Name} = {arg}" });
        var put = table.Put(Cat.Replace, x => x.Cat).Condition((db, _, input) => input.Cat.Name switch { _ => $"attribute_exists({db.Id})" });

        Assert.Throws<DynamoDBMarshallingException>(() => update.Build(null!));
        Assert.Throws<DynamoDBMarshallingException>(() => delete.Build(null!));
        Assert.Throws<DynamoDBMarshallingException>(() => query.Build(null!));
        Assert.Throws<ArgumentNullException>("arg", () => table.Put(Cat.Put, x => x with { Name = "" }).Build(null!));
        Assert.Throws<ArgumentNullException>(() => put.Build(default));
    }

    [Fact]
    public void Build_NullArgument_ThrowsBeforeTheSettingsAreRead()
    {
        var table = TestTable.Create();
        var get = table.Get(Cat.GetByInvalidPartition, x => x).Configure((x, arg) => x with { ConsistentRead = arg.Length > 0 });
        var query = table
            .Query(Cat.GetByInvalidPartition, (db, arg) => $"{db.Name} = {arg}")
            .Configure((x, arg) => x with { PageSize = arg.Length });
        var update = table
            .Update(Cat.GetByInvalidPartition, (db, arg) => $"SET {db.Name} = {arg}", x => x)
            .Configure((x, arg) => arg.Length > 0 ? Write : x);
        var delete = table.Delete(Cat.GetByInvalidPartition, x => x).Configure((x, arg) => arg.Length > 0 ? Write : x);
        var put = table.Put(Cat.Replace, x => x.Cat).Configure((x, arg) => arg.Cat.Name is "" ? Write : x);

        Assert.Throws<DynamoDBMarshallingException>(() => get.Build(null!));
        Assert.Throws<DynamoDBMarshallingException>(() => query.Build(null!));
        Assert.Throws<DynamoDBMarshallingException>(() => update.Build(null!));
        Assert.Throws<DynamoDBMarshallingException>(() => delete.Build(null!));
        Assert.Throws<ArgumentNullException>(() => put.Build(default));
    }

    [Fact]
    public void Build_ExpressionsWithoutValues_LeaveValuesNull()
    {
        var update = TestTable.Create()
            .Update(Cat.UpdateHome, (db, _) => $"REMOVE {db.Name}", x => x.Id)
            .Condition((db, _) => $"attribute_exists({db.Id})")
            .Build(default);
        var delete = TestTable.Create()
            .Delete(Cat.GetById, x => x)
            .Condition((db, _) => $"attribute_exists({db.Id})")
            .Build(Guid.Empty);
        var put = TestTable.Create()
            .Put(Cat.Put)
            .Condition((db, _) => $"attribute_not_exists({db.Id})")
            .Build(Cat.Fixture.Create<Cat>());
        var query = TestTable.Create()
            .Query(Cat.QueryWithCuteness, (db, _) => $"{db.Id} = {db.HomeId}")
            .Build(Argument);

        update.ExpressionAttributeValues.Should().BeNull();
        delete.ExpressionAttributeValues.Should().BeNull();
        put.ExpressionAttributeValues.Should().BeNull();
        query.ExpressionAttributeValues.Should().BeNull();
        update.ExpressionAttributeNames.Should().HaveCount(2);
        delete.ExpressionAttributeNames.Should().HaveCount(1);
        put.ExpressionAttributeNames.Should().HaveCount(1);
        query.ExpressionAttributeNames.Should().HaveCount(2);
    }

    [Fact]
    public void Build_ExpressionsFromTheArgument_AreChosenForEachRequest()
    {
        var update = TestTable.Create()
            .Update(
                Cat.Rename,
                (db, arg, input) => input.Name switch
                {
                    "" => $"REMOVE {db.Name}",
                    _ => $"SET {db.Name} = {arg.Name}",
                },
                x => x.Id
            )
            .Condition((db, arg, input) => input.OnlyIfCute switch
            {
                true => $"attribute_exists({db.Id}) AND {IsCute(db, arg)}",
                false => $"attribute_exists({db.Id})",
            });

        update.Build((Guid.Empty, "Misty", true, 2)).Should().BeEquivalentTo(
            new
            {
                UpdateExpression = "SET #Name = :rp1",
                ConditionExpression = "attribute_exists(#Id) AND #Cuteness >= :rp2",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#Name"] = "Name", ["#Id"] = "Id", ["#Cuteness"] = "Cuteness" },
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":rp1"] = new() { S = "Misty" },
                    [":rp2"] = new() { N = "2" },
                },
            }
        );
        update.Build((Guid.Empty, "", false, 2)).Should().BeEquivalentTo(
            new
            {
                UpdateExpression = "REMOVE #Name",
                ConditionExpression = "attribute_exists(#Id)",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#Name"] = "Name", ["#Id"] = "Id" },
                ExpressionAttributeValues = default(Dictionary<string, AttributeValue>),
            }
        );

        static FormattableString IsCute(Cat.CatNames names, Cat.GuidIdstringNameboolOnlyIfCutedoubleCutenessValues values) =>
            $"{names.Cuteness} >= {values.Cuteness}";
    }

    [Fact]
    public void Build_EveryStepWithTheArgument_ChoosesTheExpression()
    {
        var table = TestTable.Create();
        var other = Guid.NewGuid();
        var query = table.Query(Cat.GetById, (db, arg, input) => input == other ? (FormattableString)$"{db.Id} = {arg}" : $"{db.HomeId} = {arg}");
        var filter = table
            .Query(Cat.GetById, (db, arg) => $"{db.Id} = {arg}")
            .Filter((db, _, input) => input == other ? (FormattableString)$"attribute_exists({db.Name})" : $"attribute_exists({db.Cuteness})");
        var delete = table
            .Delete(Cat.GetById, x => x)
            .Condition((db, arg, input) => input == other ? (FormattableString)$"{db.HomeId} = {arg}" : $"attribute_exists({db.Id})");
        var put = table
            .Put(Cat.Replace, x => x.Cat)
            .Condition((db, arg, input) => input.ExpectedName is "" ? (FormattableString)$"attribute_not_exists({db.Id})" : $"{db.Name} = {arg.ExpectedName}");
        var cat = Cat.Fixture.Create<Cat>();

        query.Build(other).Should().BeEquivalentTo(
            new
            {
                KeyConditionExpression = "#Id = :rp1",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#Id"] = "Id" },
                ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":rp1"] = new() { S = $"{other}" } },
            }
        );
        query.Filter((db, _) => $"attribute_exists({db.Name})").Build(Guid.Empty).Should().BeEquivalentTo(
            new
            {
                KeyConditionExpression = "#HomeId = :rp1",
                FilterExpression = "attribute_exists(#Name)",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#HomeId"] = "HomeId", ["#Name"] = "Name" },
            }
        );
        filter.Build(other).FilterExpression.Should().Be("attribute_exists(#Name)");
        filter.Build(Guid.Empty).Should().BeEquivalentTo(
            new
            {
                KeyConditionExpression = "#Id = :p1",
                FilterExpression = "attribute_exists(#Cuteness)",
                ExpressionAttributeNames = new Dictionary<string, string> { ["#Id"] = "Id", ["#Cuteness"] = "Cuteness" },
                ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":p1"] = new() { S = $"{Guid.Empty}" } },
            }
        );
        delete.Build(other).ConditionExpression.Should().Be("#HomeId = :rp1");
        delete.Build(Guid.Empty).ConditionExpression.Should().Be("attribute_exists(#Id)");
        put.Build((cat, "")).ConditionExpression.Should().Be("attribute_not_exists(#Id)");
        put.Build((cat, "Misty")).ConditionExpression.Should().Be("#Name = :rp1");
    }

    [Fact]
    public void Build_FunctionsWithAndWithoutTheArgument_AreCombined()
    {
        TestTable.Create()
            .Update(Cat.Rename, (db, arg) => $"SET {db.Name} = {arg.Name}", x => x.Id)
            .Condition((db, arg, _) => $"{db.Cuteness} >= {arg.Cuteness}")
            .Condition((db, _, _) => $"attribute_exists({db.HomeId})")
            .Condition((db, _) => $"attribute_exists({db.Id})")
            .Build((Guid.Empty, "Misty", true, 2))
            .Should().BeEquivalentTo(
                new
                {
                    UpdateExpression = "SET #Name = :p1",
                    ConditionExpression = "((attribute_exists(#Id)) AND (#Cuteness >= :rp1)) AND (attribute_exists(#HomeId))",
                    ExpressionAttributeNames = new Dictionary<string, string> { ["#Name"] = "Name", ["#Id"] = "Id", ["#Cuteness"] = "Cuteness", ["#HomeId"] = "HomeId" },
                    ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                    {
                        [":p1"] = new() { S = "Misty" },
                        [":rp1"] = new() { N = "2" },
                    },
                }
            );
    }

    [Fact]
    public void Build_FinishedTextFromFunctionWithTheArgument_KeepsItsValues()
    {
        TestTable.Create()
            .Query(Cat.QueryWithCuteness, (db, arg) => $"{db.Id} = {arg.Id}")
            .Filter((db, arg, _) => FormattableStringFactory.Create($"{db.Cuteness} > {arg.MinimumCuteness} AND {db.HomeId} <> {arg.Id}"))
            .Build(Argument)
            .Should().BeEquivalentTo(
                new
                {
                    KeyConditionExpression = "#Id = :p1",
                    FilterExpression = "#Cuteness > :rp1 AND #HomeId <> :rp2",
                    ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                    {
                        [":p1"] = new() { S = $"{Argument.Id}" },
                        [":rp1"] = new() { N = "2" },
                        [":rp2"] = new() { S = $"{Argument.Id}" },
                    },
                }
            );
    }

    [Fact]
    public void Build_FunctionNextToOneWithTheArgument_KeepsTheExpression()
    {
        FormattableString expression = $"a = b";
        var table = TestTable.Create();
        var query = table.Query(Cat.GetById, (_, _) => expression).Filter((db, _, _) => $"attribute_exists({db.Name})");
        var delete = table.Delete(Cat.GetById, x => x).Condition((_, _) => expression).Condition((_, _, _) => $"e = f");

        expression = $"c = d";

        query.Build(Guid.Empty).KeyConditionExpression.Should().Be("a = b");
        delete.Build(Guid.Empty).ConditionExpression.Should().Be("(a = b) AND (e = f)");
    }

    [Theory]
    [MemberData(nameof(NotFromTheParameters))]
    public void Build_OtherValueInBracesOfFunctionWithTheArgument_Throws(object? value)
    {
        var table = TestTable.Create();
        var query = table.Query(Cat.GetById, (x, _, _) => $"{x.Id} = {value}");
        var filter = table.Query(Cat.GetById, (x, y) => $"{x.Id} = {y}").Filter((x, _, _) => $"{x.Id} = {value}");
        var update = table.Update(Cat.GetById, (x, _, _) => $"SET {x.Id} = {value}", x => x);
        var updateCondition = table.Update(Cat.GetById, (x, y) => $"SET {x.HomeId} = {y}", x => x).Condition((x, _, _) => $"{x.Id} = {value}");
        var delete = table.Delete(Cat.GetById, x => x).Condition((x, _, _) => $"{x.Id} = {value}");
        var put = table.Put(Cat.Put).Condition((x, _, _) => $"{x.Id} = {value}");

        Assert.Throws<ArgumentException>("keyCondition", () => query.Build(Guid.Empty));
        Assert.Throws<ArgumentException>("filter", () => filter.Build(Guid.Empty));
        Assert.Throws<ArgumentException>("update", () => update.Build(Guid.Empty));
        Assert.Throws<ArgumentException>("condition", () => updateCondition.Build(Guid.Empty));
        Assert.Throws<ArgumentException>("condition", () => delete.Build(Guid.Empty));
        Assert.Throws<ArgumentException>("condition", () => put.Build(Cat.Fixture.Create<Cat>()));
    }

    [Theory]
    [MemberData(nameof(NoExpression))]
    public void Build_FunctionWithTheArgumentReturnsNoExpression_Throws(FormattableString expression)
    {
        var delete = TestTable.Create().Delete(Cat.GetById, x => x).Condition((_, _, _) => expression);

        Assert.Throws<ArgumentException>("condition", () => delete.Build(Guid.Empty));
    }

    [Fact]
    public void Create_MistakeNextToFunctionWithTheArgument_ThrowsBeforeAnyRequest()
    {
        var table = TestTable.Create();
        var query = table.Query(Cat.GetById, (x, y, _) => $"{x.Id} = {y}");
        var delete = table.Delete(Cat.GetById, x => x).Condition((x, _, _) => $"attribute_exists({x.Id})");

        Assert.Throws<ArgumentException>("filter", () => query.Filter((x, _) => $"{x.Name} = {"Misty"}"));
        Assert.Throws<ArgumentException>("condition", () => delete.Condition((x, _) => $"{x.Name} = {"Misty"}"));
    }
}

[DynamoDBMarshaller(AccessName = "Put")]
public sealed partial record Toy(string Name);
