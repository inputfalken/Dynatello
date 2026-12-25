using Amazon.DynamoDBv2;
using Dynatello;

public partial class DynamoDBEmployeeRepository : IEmployeeRepository
{
    private readonly IRequestHandler<(string department, string email), Employee?> _getEmployee;
    private readonly IRequestHandler<(string department, string email), Employee?> _deleteEmployee;
    private readonly IRequestHandler<string, IReadOnlyList<Employee>> _queryByEmail;
    private readonly IRequestHandler<Employee, Employee?> _createEmployee;
    private readonly IRequestHandler<
        (string Department, string EmailPrefix, DateTime MustBeLessThan),
        IReadOnlyList<Employee>
    > _queryByDepartment;
    private readonly IRequestHandler<
        (string Department, string Email, string NewLastname),
        Employee?
    > _updateLastname;

    private readonly IAmazonDynamoDB _database;

    public DynamoDBEmployeeRepository(IAmazonDynamoDB dynamoDB)
    {
        _database = dynamoDB;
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
            .Condition((db, arg) => $"{db.Department} <> {arg.Department} AND {db.Email} <> {arg.Email}");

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
    ) => _getEmployee.Send((department, email), cancellationToken);

    public Task<IReadOnlyList<Employee>> SearchByEmail(
        string email,
        CancellationToken cancellationToken
    ) => _queryByEmail.Send(email, cancellationToken);

    public Task<Employee?> CreateEmployee(Employee employee, CancellationToken cancellationToken) =>
        _createEmployee.Send(employee, cancellationToken);

    public Task<IReadOnlyList<Employee>> QueryByDepartment(
        string department,
        string emailStartsWith,
        DateTime updatedBefore,
        CancellationToken cancellationToken
    ) => _queryByDepartment.Send((department, emailStartsWith, updatedBefore), cancellationToken);

    public Task<Employee?> UpdateLastName(
        string department,
        string email,
        string lastname,
        CancellationToken cancellationToken
    ) => _updateLastname.Send((department, email, lastname), cancellationToken);

    public Task DeleteEmployee(
        string department,
        string email,
        CancellationToken cancellationToken
    ) => _deleteEmployee.Send((department, email), cancellationToken);
}
