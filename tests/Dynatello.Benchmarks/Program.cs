using BenchmarkDotNet.Running;

var summaries = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

// BenchmarkDotNet does not fail the process when a benchmark fails
return summaries.All(x => x.HasCriticalValidationErrors is false && x.Reports.All(y => y.Success)) ? 0 : 1;
