using System.Text;
using BenchmarkDotNet.Attributes;

namespace Legion.Benchmarks.Benchmarks.StringBuilders;

[MemoryDiagnoser]
public sealed class ScopeContextBenchmark
{
	private readonly string[] _keys;
	private readonly string[] _values;

	public ScopeContextBenchmark()
	{
		_keys = new[]
		{
			"TraceId",
			"RequestId",
			"CorrelationId",
			"TenantId",
			"UserId",
			"Operation"
		};

		_values = new[]
		{
			"trace-001",
			"request-001",
			"correlation-001",
			"tenant-001",
			"user-001",
			"operation-001"
		};
	}

	[Benchmark(Baseline = true)]
	public string StringConcatenation()
	{
		string result = string.Empty;

		for (int index = 0; index < _keys.Length; index++)
		{
			if (index > 0)
			{
				result += ";";
			}

			result += _keys[index] + "=" + _values[index];
		}

		return result;
	}

	[Benchmark]
	public string StringBuilderReusePattern()
	{
		StringBuilder builder = new StringBuilder(256);

		for (int index = 0; index < _keys.Length; index++)
		{
			if (index > 0)
			{
				builder.Append(';');
			}

			builder.Append(_keys[index]);
			builder.Append('=');
			builder.Append(_values[index]);
		}

		return builder.ToString();
	}
}
