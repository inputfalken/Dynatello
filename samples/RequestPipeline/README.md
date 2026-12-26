A pipeline that prints how long each request takes.

Start [DynamoDB Local](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/DynamoDBLocal.DownloadingAndRunning.html), for example with Docker:

```sh
docker run -p 8000:8000 amazon/dynamodb-local
```

Then start the sample with `dotnet run`. You don't need an AWS account.
