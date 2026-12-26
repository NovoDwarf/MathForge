using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hypoexponential;

/// <summary>Provides hypoexponential transitions.</summary>
internal static class HypoexponentialTransitions
{
	/// <summary>Evaluates the density and both cumulative tails together.</summary>
	[Pure]
	public static HypoexponentialEvaluation<T> Evaluate<T>(ReadOnlySpan<T> rates, T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return HypoexponentialEvaluation<T>.NaN;
		
		if (NumericUtils.LessThan(x, T.Zero))
			return HypoexponentialEvaluation<T>.BelowSupport;
		
		if (T.IsPositiveInfinity(x))
			return HypoexponentialEvaluation<T>.AboveSupport;

		if (rates.Length == 1)
		{
			var tail = -rates[0] * x;
			return new HypoexponentialEvaluation<T>(T.Log(rates[0]) + tail, LogMath.LogOneMinusExp(tail), tail);
		}

		if (T.IsZero(x))
			return HypoexponentialEvaluation<T>.BelowSupport;

		var transitions = PhaseTypeFunctions.SequentialLogProbabilities(rates, x);
		var n = rates.Length;
		var density = transitions[n - 1] + T.Log(rates[^1]);
		var cdf = transitions[n];
		var survival = T.NegativeInfinity;
		
		for (var i = 0; i < n; i++)
			survival = LogMath.LogAddExp(survival, transitions[i]);

		// Form the larger probability from the smaller tail to avoid cancellation.
		if (NumericUtils.LessThan(cdf, survival))
			survival = LogMath.LogOneMinusExp(cdf);
		else
			cdf = LogMath.LogOneMinusExp(survival);

		return new HypoexponentialEvaluation<T>(density, cdf, survival);
	}

	/// <summary>Calculates the mode.</summary>
	[Pure]
	public static T Mode<T>(ReadOnlySpan<T> rates) where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
	{
		// At the mode the incoming and outgoing flux of the final stage agree.
		// The logarithmic density derivative lies between (n-1)/x minus
		// the largest rate and (n-1)/x minus the smallest rate.
		var minimum = rates[0];
		var maximum = rates[0];
		
		foreach (var rate in rates)
		{
			minimum = T.Min(minimum, rate);
			maximum = T.Max(maximum, rate);
		}

		var logOrder = T.Log(T.CreateChecked(rates.Length - 1));
		var lower = logOrder - T.Log(maximum);
		var upper = logOrder - T.Log(minimum);
		var logIn = T.Log(rates[^2]);
		var logOut = T.Log(rates[^1]);
	
		while (true)
		{
			var middle = (lower + upper) / (T.One + T.One);
			
			if (NumericUtils.AreEqual(middle, lower) || NumericUtils.AreEqual(middle, upper))
				return T.Exp(middle);

			var x = T.Exp(middle);
			
			if (T.IsPositiveInfinity(x))
			{
				upper = middle;
				continue;
			}

			var transitions = PhaseTypeFunctions.SequentialLogProbabilities(rates, x);
			
			if (NumericUtils.GreaterThan(transitions[rates.Length - 2] + logIn, transitions[rates.Length - 1] + logOut))
				lower = middle;
			else
				upper = middle;
		}
	}
}
