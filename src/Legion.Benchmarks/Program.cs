using BenchmarkDotNet.Running;
using Legion.Benchmarks.Benchmarks.StringBuilders;

namespace Legion.Benchmarks;

public static class Program
{
	public static int Main(string[] args)
	{
		BenchmarkRunner.Run<ScopeContextBenchmark>();
		return 0;
	}
}
