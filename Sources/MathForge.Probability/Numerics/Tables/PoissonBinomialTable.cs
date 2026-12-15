using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerics.Tables;

public sealed class PoissonBinomialTable
{
	private readonly double[] _logMass;
	private readonly double[] _logCumulative;
	private readonly double[] _logSurvival;

	public PoissonBinomialTable(
		ReadOnlySpan<double> probabilities)
	{
		foreach (var p in probabilities)
		{
			if (!double.IsFinite(p) || p <= 0.0 || p >= 1.0)
			{
				throw new ArgumentOutOfRangeException(
					nameof(probabilities),
					"Table requires probabilities in (0, 1).");
			}
		}

		TrialCount = probabilities.Length;

		_logMass = BuildLogMass(probabilities);

		_logCumulative = BuildLogCumulative(_logMass);

		_logSurvival = BuildLogSurvival(_logMass);
	}

	public int TrialCount { get; }

	public int Count => _logMass.Length;

	public double ProbabilityMass(int k)
	{
		return Math.Exp(LogProbabilityMass(k));
	}

	public double LogProbabilityMass(int k)
	{
		if (k < 0 || k > TrialCount)
			return double.NegativeInfinity;

		return _logMass[k];
	}

	public double CumulativeDistribution(int k)
	{
		return Math.Exp(LogCumulativeDistribution(k));
	}

	public double LogCumulativeDistribution(int k)
	{
		if (k < 0)
			return double.NegativeInfinity;

		if (k >= TrialCount)
			return 0.0;

		var upper = _logSurvival[k];

		if (upper < -Math.Log(2.0))
			return LogMath.LogOneMinusExp(upper);

		return _logCumulative[k];
	}

	public double SurvivalFunction(int k)
	{
		return Math.Exp(LogSurvivalFunction(k));
	}

	public double LogSurvivalFunction(int k)
	{
		if (k < 0)
			return 0.0;

		if (k >= TrialCount)
			return double.NegativeInfinity;

		var lower = _logCumulative[k];

		if (lower < -Math.Log(2.0))
			return LogMath.LogOneMinusExp(lower);

		return _logSurvival[k];
	}

	public double HazardFunction(int k)
	{
		if (k < 0 || k > TrialCount)
			return double.NaN;

		if (k == TrialCount)
			return 1.0;

		var logMass = _logMass[k];

		var logSurvival = LogSurvivalFunction(k - 1);

		return Math.Min(
			1.0,
			Math.Exp(logMass - logSurvival));
	}

	public int Quantile(double p)
	{
		if (!double.IsFinite(p) || p < 0.0 || p > 1.0)
			throw new ArgumentOutOfRangeException(nameof(p));

		if (p == 0.0 || TrialCount == 0)
			return 0;

		if (p == 1.0)
			return TrialCount;

		var upperTail = p > 0.5;

		var target = upperTail
			? double.LogP1(-p)
			: Math.Log(p);

		var low = 0;
		var high = TrialCount;

		while (low < high)
		{
			var middle = low + (high - low) / 2;

			var reached = upperTail
				? LogSurvivalFunction(middle) <= target
				: LogCumulativeDistribution(middle) >= target;

			if (reached)
				high = middle;
			else
				low = middle + 1;
		}

		return low;
	}

	public int[] GetModes()
	{
		var maximum = double.NegativeInfinity;

		foreach (var value in _logMass)
			maximum = Math.Max(maximum, value);

		var modes = new List<int>(2);

		const double tolerance = 1e-13;

		for (var k = 0; k < _logMass.Length; k++)
		{
			if (Math.Abs(_logMass[k] - maximum) <= tolerance)
				modes.Add(k);
		}

		return [.. modes];
	}

	private static double[] BuildLogMass(
		ReadOnlySpan<double> probabilities)
	{
		var n = probabilities.Length;

		var mass = new double[checked(n + 1)];

		Array.Fill(mass, double.NegativeInfinity);

		mass[0] = 0.0;

		for (var i = 0; i < n; i++)
		{
			var p = probabilities[i];

			var logP = Math.Log(p);
			var logQ = double.LogP1(-p);

			for (var k = i + 1; k >= 1; k--)
			{
				mass[k] = LogMath.LogAddExp(
					mass[k] + logQ,
					mass[k - 1] + logP);
			}

			mass[0] += logQ;
		}

		// Correct accumulated normalization error.
		var normalization =
			LogMath.LogSumExp<double>(mass);

		for (var k = 0; k < mass.Length; k++)
			mass[k] -= normalization;

		return mass;
	}

	private static double[] BuildLogCumulative(
		ReadOnlySpan<double> mass)
	{
		var result = new double[mass.Length];

		var sum = double.NegativeInfinity;

		for (var k = 0; k < mass.Length; k++)
		{
			sum = LogMath.LogAddExp(sum, mass[k]);

			result[k] = Math.Min(0.0, sum);
		}

		result[^1] = 0.0;

		return result;
	}

	private static double[] BuildLogSurvival(
		ReadOnlySpan<double> mass)
	{
		var result = new double[mass.Length];

		var sum = double.NegativeInfinity;

		for (var k = mass.Length - 1; k >= 0; k--)
		{
			result[k] = Math.Min(0.0, sum);

			sum = LogMath.LogAddExp(sum, mass[k]);
		}

		return result;
	}
}