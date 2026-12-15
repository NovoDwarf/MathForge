using MathForge.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling.Tables;

public sealed class AliasTable
{
	private readonly double[] _thresholds;
	private readonly int[] _aliases;

	public AliasTable(ReadOnlySpan<double> weights)
	{
		var probabilities = ProbabilityWeights.Normalize(weights);
		var n = probabilities.Length;

		_thresholds = new double[n];
		_aliases = new int[n];

		var scaled = new double[n];

		var small = new Stack<int>(n);
		var large = new Stack<int>(n);

		for (var i = 0; i < n; i++)
		{
			scaled[i] = probabilities[i] * n;

			if (scaled[i] < 1.0)
				small.Push(i);
			else
				large.Push(i);
		}

		while (small.Count > 0 && large.Count > 0)
		{
			var s = small.Pop();
			var l = large.Pop();

			_thresholds[s] = Math.Clamp(scaled[s], 0.0, 1.0);
			_aliases[s] = l;

			scaled[l] -= 1.0 - scaled[s];

			if (scaled[l] < 1.0)
				small.Push(l);
			else
				large.Push(l);
		}

		while (large.Count > 0)
		{
			var index = large.Pop();

			_thresholds[index] = 1.0;
			_aliases[index] = index;
		}

		while (small.Count > 0)
		{
			var index = small.Pop();

			_thresholds[index] = 1.0;
			_aliases[index] = index;
		}
	}

	public int Count => _thresholds.Length;

	public int Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		if (Count == 1)
			return 0;

		var column = NextIndex(random, Count);
		var threshold = random.NextDouble();

		return threshold < _thresholds[column]
			? column
			: _aliases[column];
	}

	private static int NextIndex(IRandom random, int count)
	{
		var bound = (ulong)count;
		var threshold = unchecked(0UL - bound) % bound;

		ulong value;

		do
		{
			value = random.NextUInt64();
		}
		while (value < threshold);

		return (int)(value % bound);
	}
}