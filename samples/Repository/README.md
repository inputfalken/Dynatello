A repository that stores employees in DynamoDB. The sample prints the requests that the repository sends, and the employees that it gets back.

Start [DynamoDB Local](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/DynamoDBLocal.DownloadingAndRunning.html), for example with Docker:

```sh
docker run -p 8000:8000 amazon/dynamodb-local
```

Then start the sample with `dotnet run`. You don't need an AWS account.
