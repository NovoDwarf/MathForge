using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>Generates random samples from the beta distribution on the unit interval.</summary>
public static class BetaSampler<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T alpha, T beta)
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNotFinite(beta);

		MathGuard.ThrowIfNegativeOrZero(alpha);
		MathGuard.ThrowIfNegativeOrZero(beta);

		if (NumericUtils.AreEqual(alpha, T.One) && NumericUtils.AreEqual(beta, T.One))
			return random.NextFloatingPoint<T>();

		return SampleCore(random, alpha, beta);
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill(IRandom random, Span<T> destination, T alpha, T beta)
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNegativeOrZero(alpha);

		MathGuard.ThrowIfNotFinite(beta);
		MathGuard.ThrowIfNegativeOrZero(beta);

		var a = alpha;
		var b = beta;

		for (var i = 0; i < destination.Length; i++)
			destination[i] = SampleCore(random, a, b);
	}

	private static T SampleCore(IRandom random, T alpha, T beta)
	{
		if (NumericUtils.AreEqual(alpha, T.One) && NumericUtils.AreEqual(beta, T.One))
			return random.NextFloatingPoint<T>();

		var logX = GammaSampler<T>.SampleLog(random, alpha);
		var logY = GammaSampler<T>.SampleLog(random, beta);

		var difference = logX - logY;

		switch (difference)
		{
			case var candidate when T.IsNaN(candidate):
			{
				var functions = new BetaFunctions<T>(alpha, beta);
				return functions.Quantile(random.NextFloatingPoint<T>());
			}
			case var candidate when NumericUtils.GreaterThanOrEqual(candidate, T.Zero): return T.One / (T.One + T.Exp(-difference));
			default:
			{
				var exp = T.Exp(difference);
				return exp / (T.One + exp);
			}
		}
	}
}
