using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

public partial class DynamoDBEmployeeRepository
{
    private const string TableName = "Employees";

    public static async Task EnsureTableIsCreated(IAmazonDynamoDB dynamoDB, CancellationToken cancellationToken)
    {
        try
        {
            await dynamoDB.DescribeTableAsync(TableName, cancellationToken);
        }
        catch (ResourceNotFoundException)
        {
            await dynamoDB.CreateTableAsync(
                new CreateTableRequest
                {
                    TableName = TableName,
                    BillingMode = BillingMode.PAY_PER_REQUEST,
                    AttributeDefinitions =
                    [
                        new(nameof(Employee.Department), ScalarAttributeType.S),
                        new(nameof(Employee.Email), ScalarAttributeType.S),
                    ],
                    KeySchema =
                    [
                        new(nameof(Employee.Department), KeyType.HASH),
                        new(nameof(Employee.Email), KeyType.RANGE),
                    ],
                    GlobalSecondaryIndexes =
                    [
                        new()
                        {
                            IndexName = "EmailLookup",
                            KeySchema = [new(nameof(Employee.Email), KeyType.HASH)],
                            Projection = new() { ProjectionType = ProjectionType.ALL },
                        },
                    ],
                },
                cancellationToken
            );
        }
    }
}
