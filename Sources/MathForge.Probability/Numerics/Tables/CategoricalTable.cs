using MathForge.Distributions.Univariate.Discrete.Categorical;
using MathForge.Numerics.Summation;
using MathForge.Random.Abstractions;

namespace MathForge.Numerics.Tables;

public sealed class CategoricalTable
{
	private readonly double[] _probabilities;
	private readonly double[] _cumulative;
	private readonly double[] _survival;

	public CategoricalTable(ReadOnlySpan<double> weights)
	{
		_probabilities = ProbabilityWeights.Normalize<double>(weights);

		Minimum = Array.FindIndex(_probabilities, static p => p > 0.0);
		Maximum = Array.FindLastIndex(_probabilities, static p => p > 0.0);

		ActiveCategoryCount = _probabilities.Count(static p => p > 0.0);

		_cumulative = BuildCumulative(_probabilities);
		_survival = BuildSurvival(_probabilities);

		for (var i = Maximum; i < Count; i++)
			_cumulative[i] = 1.0;

		for (var i = 0; i < Minimum; i++)
			_survival[i] = 1.0;
	}

	public int Count => _probabilities.Length;

	public int ActiveCategoryCount { get; }

	public int Minimum { get; }

	public int Maximum { get; }

	public ReadOnlySpan<double> Probabilities => _probabilities;

	public ReadOnlySpan<double> CumulativeProbabilities => _cumulative;

	public ReadOnlySpan<double> SurvivalProbabilities => _survival;

	public double ProbabilityMass(int k)
	{
		if (k < 0 || k >= Count)
			return 0.0;

		return _probabilities[k];
	}

	public double LogProbabilityMass(int k)
	{
		return Math.Log(ProbabilityMass(k));
	}

	public double CumulativeDistribution(int k)
	{
		if (k < Minimum)
			return 0.0;

		if (k >= Maximum)
			return 1.0;

		return _cumulative[k];
	}

	public double LogCumulativeDistribution(int k)
	{
		if (k < Minimum)
			return double.NegativeInfinity;

		if (k >= Maximum)
			return 0.0;

		var upper = _survival[k];

		return upper < 0.5
			? double.LogP1(-upper)
			: Math.Log(_cumulative[k]);
	}

	public double SurvivalFunction(int k)
	{
		if (k < Minimum)
			return 1.0;

		if (k >= Maximum)
			return 0.0;

		return _survival[k];
	}

	public double LogSurvivalFunction(int k)
	{
		if (k < Minimum)
			return 0.0;

		if (k >= Maximum)
			return double.NegativeInfinity;

		var lower = _cumulative[k];

		return lower < 0.5
			? double.LogP1(-lower)
			: Math.Log(_survival[k]);
	}

	public double HazardFunction(int k)
	{
		if (k < Minimum || k > Maximum)
			return double.NaN;

		if (k == Maximum)
			return 1.0;

		return Math.Min(1.0, _probabilities[k] / SurvivalFunction(k - 1));
	}

	public int Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		if (Minimum == Maximum)
			return Minimum;

		return CategoricalSampler.Sample(random, _cumulative);
	}

	public int Quantile(double p)
	{
		if (!double.IsFinite(p) || p < 0.0 || p > 1.0)
			throw new ArgumentOutOfRangeException(nameof(p));

		if (p == 0.0 || Minimum == Maximum)
			return Minimum;

		if (p == 1.0)
			return Maximum;

		var low = Minimum;
		var high = Maximum;

		var upperTail = p > 0.5;
		var target = upperTail ? 1.0 - p : p;

		while (low < high)
		{
			var middle = low + (high - low) / 2;

			var reached = upperTail
				? _survival[middle] <= target
				: _cumulative[middle] >= target;

			if (reached)
				high = middle;
			else
				low = middle + 1;
		}

		return low;
	}

	public int[] GetModes()
	{
		var maximum = _probabilities.Max();
		var modes = new List<int>();

		for (var i = 0; i < Count; i++)
		{
			if (_probabilities[i] == maximum)
				modes.Add(i);
		}

		return [.. modes];
	}

	private static double[] BuildCumulative(ReadOnlySpan<double> probabilities)
	{
		var result = new double[probabilities.Length];
		var sum = new CompensatedSum<double>();

		for (var i = 0; i < probabilities.Length; i++)
		{
			sum.Add(probabilities[i]);

			result[i] = Math.Clamp(sum.Value, 0.0, 1.0);
		}

		return result;
	}

	private static double[] BuildSurvival(ReadOnlySpan<double> probabilities)
	{
		var result = new double[probabilities.Length];
		var sum = new CompensatedSum<double>();

		for (var i = probabilities.Length - 1; i >= 0; i--)
		{
			result[i] = Math.Clamp(sum.Value, 0.0, 1.0);

			sum.Add(probabilities[i]);
		}

		return result;
	}
}