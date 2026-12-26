using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling.Tables;

/// <summary>Samples a discrete distribution in constant time after preprocessing its weights.</summary>
public sealed class AliasTable<T> where T : IFloatingPointIeee754<T>
{
	private readonly T[] _thresholds;
	private readonly int[] _aliases;

	/// <summary>Builds the table from nonnegative weights.</summary>
	public AliasTable(ReadOnlySpan<T> weights)
	{
		var probabilities = ProbabilityWeights.Normalize(weights);
		var n = probabilities.Length;

		_thresholds = new T[n];
		_aliases = new int[n];

		var scaled = new T[n];

		var small = new Stack<int>(n);
		var large = new Stack<int>(n);

		for (var i = 0; i < n; i++)
		{
			scaled[i] = probabilities[i] * T.CreateChecked(n);

			if (NumericUtils.LessThan(scaled[i], T.One))
				small.Push(i);
			else
				large.Push(i);
		}

		while (small.Count > 0 && large.Count > 0)
		{
			var s = small.Pop();
			var l = large.Pop();

			_thresholds[s] = T.Clamp(scaled[s], T.Zero, T.One);
			_aliases[s] = l;

			scaled[l] -= T.One - scaled[s];

			if (NumericUtils.LessThan(scaled[l], T.One))
				small.Push(l);
			else
				large.Push(l);
		}

		while (large.Count > 0)
		{
			var index = large.Pop();

			_thresholds[index] = T.One;
			_aliases[index] = index;
		}

		while (small.Count > 0)
		{
			var index = small.Pop();

			_thresholds[index] = T.One;
			_aliases[index] = index;
		}
	}

	/// <summary>Number of entries in the table.</summary>
	public int Count => _thresholds.Length;

	/// <summary>Draws one index from the distribution.</summary>
	public int Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);

		if (Count == 1)
			return 0;

		var column = random.Next(Count);
		var threshold = random.NextFloatingPoint<T>();

		return NumericUtils.LessThan(threshold, _thresholds[column])
			? column
			: _aliases[column];
	}
}
