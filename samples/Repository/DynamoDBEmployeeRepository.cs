using Amazon.DynamoDBv2;
using Dynatello;

public sealed partial class DynamoDBEmployeeRepository
{
    private readonly IDynamoRequestHandler<(string department, string email), Employee?> _getEmployee;
    private readonly IDynamoRequestHandler<(string department, string email), Employee?> _deleteEmployee;
    private readonly IDynamoRequestHandler<string, IReadOnlyList<Employee>> _queryByEmail;
    private readonly IDynamoRequestHandler<Employee, Employee?> _createEmployee;
    private readonly IDynamoRequestHandler<
        (string Department, string EmailPrefix, DateTime MustBeLessThan),
        IReadOnlyList<Employee>
    > _queryByDepartment;
    private readonly IDynamoRequestHandler<
        (string Department, string Email, string NewLastname),
        Employee?
    > _updateLastname;

    public DynamoDBEmployeeRepository(IAmazonDynamoDB dynamoDB)
    {
        var employees = new DynamoTable(
            TableName,
            new() { AmazonDynamoDB = dynamoDB, RequestPipelines = [new RequestLogAnalyzer()] }
        );

        _deleteEmployee = employees.Delete(Employee.GetEmployee, arg => arg.department, arg => arg.email);

        _getEmployee = employees.Get(Employee.GetEmployee, arg => arg.department, arg => arg.email);

        _queryByEmail = employees
            .Query(Employee.GetByEmail, (db, arg) => $"{db.Email} = {arg}")
            .OnIndex("EmailLookup");

        _createEmployee = employees
            .Put(Employee.Create)
            .Condition((db, _) => $"attribute_not_exists({db.Department})");

        _queryByDepartment = employees
            .Query(
                Employee.Query,
                (db, arg) => $"{db.Department} = {arg.Department} and begins_with({db.Email}, {arg.EmailPrefix})"
            )
            .Filter((db, arg) => $"{db.Metadata.Timestamp} < {arg.MustBeLessThan}");

        _updateLastname = employees
            .Update(
                Employee.UpdateLastname,
                (db, arg) => $"SET {db.LastName} = {arg.NewLastname}",
                partitionKey: arg => arg.Department,
                rangeKey: arg => arg.Email
            )
            .Condition((db, _) => $"attribute_exists({db.Department})")
            .Configure(x => x with { ReturnValues = ReturnValue.ALL_NEW });
    }

    public Task<Employee?> GetPersonById(
        string department,
        string email,
        CancellationToken cancellationToken
    ) => _getEmployee.SendAsync((department, email), cancellationToken);

    public Task<IReadOnlyList<Employee>> SearchByEmail(
        string email,
        CancellationToken cancellationToken
    ) => _queryByEmail.SendAsync(email, cancellationToken);

    public Task CreateEmployee(Employee employee, CancellationToken cancellationToken) =>
        _createEmployee.SendAsync(employee, cancellationToken);

    public Task<IReadOnlyList<Employee>> QueryByDepartment(
        string department,
        string emailStartsWith,
        DateTime updatedBefore,
        CancellationToken cancellationToken
    ) => _queryByDepartment.SendAsync((department, emailStartsWith, updatedBefore), cancellationToken);

    public Task<Employee?> UpdateLastName(
        string department,
        string email,
        string lastname,
        CancellationToken cancellationToken
    ) => _updateLastname.SendAsync((department, email, lastname), cancellationToken);

    public Task DeleteEmployee(
        string department,
        string email,
        CancellationToken cancellationToken
    ) => _deleteEmployee.SendAsync((department, email), cancellationToken);
}
