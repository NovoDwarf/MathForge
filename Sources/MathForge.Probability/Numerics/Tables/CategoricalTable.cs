using System.Numerics;
using MathForge.Distributions.Univariate.Discrete.Categorical;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;
using MathForge.Random.Abstractions;

namespace MathForge.Numerics.Tables;

/// <summary>Stores normalized category probabilities and both cumulative tails.</summary>
public sealed class CategoricalTable<T> where T : IFloatingPointIeee754<T>
{
	private readonly T[] _probabilities;
	private readonly T[] _cumulative;
	private readonly T[] _survival;

	/// <summary>Builds the table from nonnegative weights.</summary>
	public CategoricalTable(ReadOnlySpan<T> weights)
	{
		_probabilities = ProbabilityWeights.Normalize<T>(weights);

		Minimum = Array.FindIndex(_probabilities, static p => NumericUtils.GreaterThan(p, T.Zero));
		Maximum = Array.FindLastIndex(_probabilities, static p => NumericUtils.GreaterThan(p, T.Zero));

		ActiveCategoryCount = _probabilities.Count(static p => NumericUtils.GreaterThan(p, T.Zero));

		_cumulative = BuildCumulative(_probabilities);
		_survival = BuildSurvival(_probabilities);

		for (var i = Maximum; i < Count; i++)
			_cumulative[i] = T.One;

		for (var i = 0; i < Minimum; i++)
			_survival[i] = T.One;
	}

	/// <summary>Number of entries in the table.</summary>
	public int Count => _probabilities.Length;

	/// <summary>Number of categories with positive probability.</summary>
	public int ActiveCategoryCount { get; }

	/// <summary>First category with positive probability.</summary>
	public int Minimum { get; }

	/// <summary>Last category with positive probability.</summary>
	public int Maximum { get; }

	/// <summary>Normalized category weights.</summary>
	public ReadOnlySpan<T> Probabilities => _probabilities;

	/// <summary>Probabilities of outcomes up to each category.</summary>
	public ReadOnlySpan<T> CumulativeProbabilities => _cumulative;

	/// <summary>Probabilities of outcomes above each category.</summary>
	public ReadOnlySpan<T> SurvivalProbabilities => _survival;

	/// <summary>Returns the probability of outcome k.</summary>
	[Pure]
	public T ProbabilityMass(int k)
	{
		if (k < 0 || k >= Count)
			return T.Zero;

		return _probabilities[k];
	}

	/// <summary>Returns the natural logarithm of the probability of k.</summary>
	[Pure]
	public T LogProbabilityMass(int k) 
		=> T.Log(ProbabilityMass(k));
	

	/// <summary>Returns the probability of an outcome at most k.</summary>
	[Pure]
	public T CumulativeDistribution(int k)
	{
		if (k < Minimum)
			return T.Zero;

		if (k >= Maximum)
			return T.One;

		return _cumulative[k];
	}

	/// <summary>Returns the natural logarithm of the cumulative probability through k.</summary>
	[Pure]
	public T LogCumulativeDistribution(int k)
	{
		if (k < Minimum)
			return T.NegativeInfinity;

		if (k >= Maximum)
			return T.Zero;

		var upper = _survival[k];

		return NumericUtils.LessThan(upper, Fractions<T>.Half)
			? T.LogP1(-upper)
			: T.Log(_cumulative[k]);
	}

	/// <summary>Returns the probability of an outcome greater than k.</summary>
	[Pure]
	public T SurvivalFunction(int k)
	{
		if (k < Minimum)
			return T.One;

		if (k >= Maximum)
			return T.Zero;

		return _survival[k];
	}

	/// <summary>Returns the natural logarithm of the probability above k.</summary>
	[Pure]
	public T LogSurvivalFunction(int k)
	{
		if (k < Minimum)
			return T.Zero;

		if (k >= Maximum)
			return T.NegativeInfinity;

		var lower = _cumulative[k];

		return NumericUtils.LessThan(lower, Fractions<T>.Half)
			? T.LogP1(-lower)
			: T.Log(_survival[k]);
	}

	/// <summary>Returns the conditional probability of k given an outcome of at least k.</summary>
	[Pure]
	public T HazardFunction(int k)
	{
		if (k < Minimum || k > Maximum)
			return T.NaN;

		if (k == Maximum)
			return T.One;

		return T.Min(T.One, _probabilities[k] / SurvivalFunction(k - 1));
	}

	/// <summary>Draws one index from the distribution.</summary>
	public int Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);

		if (Minimum == Maximum)
			return Minimum;

		return CategoricalSampler<T>.Sample(random, _cumulative);
	}

	/// <summary>Returns the smallest supported index whose cumulative probability reaches p.</summary>
	[Pure]
	public int Quantile(T p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero) || Minimum == Maximum)
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		var low = Minimum;
		var high = Maximum;

		var upperTail = NumericUtils.GreaterThan(p, Fractions<T>.Half);
		var target = upperTail ? T.One - p : p;

		while (low < high)
		{
			var middle = low + (high - low) / 2;

			var reached = upperTail
				? NumericUtils.LessThanOrEqual(_survival[middle], target)
				: NumericUtils.GreaterThanOrEqual(_cumulative[middle], target);

			if (reached)
				high = middle;
			else
				low = middle + 1;
		}

		return low;
	}

	/// <summary>Returns the indices with maximum probability.</summary>
	[Pure]
	public int[] GetModes()
	{
		var maximum = _probabilities[0];
		var modes = new List<int> { 0 };

		for (var i = 1; i < Count; i++)
		{
			var probability = _probabilities[i];
			if (NumericUtils.LessThan(probability, maximum))
				continue;

			if (NumericUtils.GreaterThan(probability, maximum))
			{
				maximum = probability;
				modes.Clear();
			}

			modes.Add(i);
		}

		return [.. modes];
	}

	private static T[] BuildCumulative(ReadOnlySpan<T> probabilities)
	{
		var result = new T[probabilities.Length];
		var sum = new CompensatedSum<T>();

		for (var i = 0; i < probabilities.Length; i++)
		{
			sum.Add(probabilities[i]);

			result[i] = T.Clamp(sum.Value, T.Zero, T.One);
		}

		return result;
	}

	private static T[] BuildSurvival(ReadOnlySpan<T> probabilities)
	{
		var result = new T[probabilities.Length];
		var sum = new CompensatedSum<T>();

		for (var i = probabilities.Length - 1; i >= 0; i--)
		{
			result[i] = T.Clamp(sum.Value, T.Zero, T.One);
			sum.Add(probabilities[i]);
		}

		return result;
	}
}
