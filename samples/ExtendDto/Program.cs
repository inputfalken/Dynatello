using Amazon.DynamoDBv2.DataModel;
using DynamoDBGenerator.Attributes;
using Dynatello;

var cats = new DynamoTable("TABLE");
IRequestHandler<string, Cat?> getById = cats.Get(Cat.FromId, arg => arg);

if (args.Length == 1)
{
    Cat? response = await getById.Send(args[0], CancellationToken.None);

    Console.WriteLine(response);
}
else
{
    throw new NotImplementedException();
}

[DynamoDBMarshaller(AccessName = "FromId", ArgumentType = typeof(string))]
public partial record Cat([property: DynamoDBHashKey] string Id, string Name, double Cuteness);
