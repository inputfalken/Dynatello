# Benchmarks

Run these commands from the root of the repository. Published results are on the
[dashboard](https://inputfalken.github.io/Dynatello/).

Run everything:

```shell
dotnet run --project tests/Dynatello.Benchmarks --configuration Release -- --filter '*' --memory
```

Run one suite:

```shell
dotnet run --project tests/Dynatello.Benchmarks --configuration Release -- --filter '*.RequestBenchmarks.*' --memory
```

| Suite | Measures |
|---|---|
| `ComparisonBenchmarks` | An operation from argument to result, next to hand-written code and the AWS SDK |
| `RequestBenchmarks` | Creating a request object, next to hand-written code |
| `SendBenchmarks` | Pipelines and the ways to read a query |
| `CreationBenchmarks` | Creating a handler |

Responses come from memory, so the network is not included. The AWS SDK saves an item with an update, where Dynatello
uses a put.

Add `--job Dry` to check that the benchmarks work without measuring them.
