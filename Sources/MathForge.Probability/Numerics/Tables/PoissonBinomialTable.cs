using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerics.Tables;

/// <summary>Stores log probabilities for a sum of independent Bernoulli trials.</summary>
public sealed class PoissonBinomialTable<T> where T : IFloatingPointIeee754<T>
{
	private readonly T[] _logMass;
	private readonly T[] _logCumulative;
	private readonly T[] _logSurvival;

	/// <summary>Builds the table from trial probabilities strictly between zero and one.</summary>
	public PoissonBinomialTable(ReadOnlySpan<T> probabilities)
	{
		foreach (var p in probabilities)
		{
			MathGuard.ThrowIfNotFinite(p, nameof(probabilities));
			MathGuard.ThrowIfNegativeOrZero(p, nameof(probabilities));
			MathGuard.ThrowIfGreaterThanOrEqual(p, T.One, nameof(probabilities));
		}

		TrialCount = probabilities.Length;

		_logMass = BuildLogMass(probabilities);
		_logCumulative = BuildLogCumulative(_logMass);
		_logSurvival = BuildLogSurvival(_logMass);
	}

	/// <summary>Number of independent trials.</summary>
	public int TrialCount { get; }

	/// <summary>Number of entries in the table.</summary>
	public int Count => _logMass.Length;

	/// <summary>Returns the probability of outcome k.</summary>
	[Pure]
	public T ProbabilityMass(int k) 
		=> T.Exp(LogProbabilityMass(k));

	/// <summary>Returns the natural logarithm of the probability of k.</summary>
	[Pure]
	public T LogProbabilityMass(int k)
	{
		if (k < 0 || k > TrialCount)
			return T.NegativeInfinity;

		return _logMass[k];
	}

	/// <summary>Returns the probability of an outcome at most k.</summary>
	[Pure]
	public T CumulativeDistribution(int k) 
		=> T.Exp(LogCumulativeDistribution(k));

	/// <summary>Returns the natural logarithm of the cumulative probability through k.</summary>
	[Pure]
	public T LogCumulativeDistribution(int k)
	{
		if (k < 0)
			return T.NegativeInfinity;

		if (k >= TrialCount)
			return T.Zero;

		var upper = _logSurvival[k];

		if (NumericUtils.LessThan(upper, -Logs<T>.NaturalTwo))
			return LogMath.LogOneMinusExp(upper);

		return _logCumulative[k];
	}

	/// <summary>Returns the probability of an outcome greater than k.</summary>
	[Pure]
	public T SurvivalFunction(int k) 
		=> T.Exp(LogSurvivalFunction(k));

	/// <summary>Returns the natural logarithm of the probability above k.</summary>
	[Pure]
	public T LogSurvivalFunction(int k)
	{
		if (k < 0)
			return T.Zero;

		if (k >= TrialCount)
			return T.NegativeInfinity;

		var lower = _logCumulative[k];

		if (NumericUtils.LessThan(lower, -Logs<T>.NaturalTwo))
			return LogMath.LogOneMinusExp(lower);

		return _logSurvival[k];
	}

	/// <summary>Returns the conditional probability of k given an outcome of at least k.</summary>
	[Pure]
	public T HazardFunction(int k)
	{
		if (k < 0 || k > TrialCount)
			return T.NaN;

		if (k == TrialCount)
			return T.One;

		var logMass = _logMass[k];

		var logSurvival = LogSurvivalFunction(k - 1);

		return T.Min(
			T.One,
			T.Exp(logMass - logSurvival));
	}

	/// <summary>Returns the smallest supported index whose cumulative probability reaches p.</summary>
	[Pure]
	public int Quantile(T p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero) || TrialCount == 0)
			return 0;

		if (NumericUtils.AreEqual(p, T.One))
			return TrialCount;

		var upperTail = NumericUtils.GreaterThan(p, Fractions<T>.Half);

		var target = upperTail
			? T.LogP1(-p)
			: T.Log(p);

		var low = 0;
		var high = TrialCount;

		while (low < high)
		{
			var middle = low + (high - low) / 2;
			var reached = upperTail
				? NumericUtils.LessThanOrEqual(LogSurvivalFunction(middle), target)
				: NumericUtils.GreaterThanOrEqual(LogCumulativeDistribution(middle), target);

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
		var maximum = T.NegativeInfinity;

		foreach (var value in _logMass)
			maximum = T.Max(maximum, value);

		var modes = new List<int>(2);

		var tolerance = Numbers<T>.Eight * Floats<T>.MachineEpsilon * T.Max(T.One, T.Abs(maximum));

		for (var k = 0; k < _logMass.Length; k++)
		{
			if (NumericUtils.Approximately(_logMass[k], maximum, tolerance))
				modes.Add(k);
		}

		return [.. modes];
	}

	private static T[] BuildLogMass(ReadOnlySpan<T> probabilities)
	{
		var n = probabilities.Length;

		var mass = new T[checked(n + 1)];

		Array.Fill(mass, T.NegativeInfinity);

		mass[0] = T.Zero;

		for (var i = 0; i < n; i++)
		{
			var p = probabilities[i];

			var logP = T.Log(p);
			var logQ = T.LogP1(-p);

			for (var k = i + 1; k >= 1; k--)
				mass[k] = LogMath.LogAddExp(mass[k] + logQ, mass[k - 1] + logP);
			
			mass[0] += logQ;
		}

		var normalization = LogMath.LogSumExp(mass);

		for (var k = 0; k < mass.Length; k++)
			mass[k] -= normalization;

		return mass;
	}

	private static T[] BuildLogCumulative(ReadOnlySpan<T> mass)
	{
		var result = new T[mass.Length];
		var sum = T.NegativeInfinity;

		for (var k = 0; k < mass.Length; k++)
		{
			sum = LogMath.LogAddExp(sum, mass[k]);
			result[k] = T.Min(T.Zero, sum);
		}

		result[^1] = T.Zero;

		return result;
	}

	private static T[] BuildLogSurvival(ReadOnlySpan<T> mass)
	{
		var result = new T[mass.Length];
		var sum = T.NegativeInfinity;

		for (var k = mass.Length - 1; k >= 0; k--)
		{
			result[k] = T.Min(T.Zero, sum);
			sum = LogMath.LogAddExp(sum, mass[k]);
		}

		return result;
	}
}
