using System.Numerics;
using MathForge.Numerical.RootFinding;

namespace MathForge.Distributions.Univariate.Discrete;

/// <summary>Numerical operations shared by integer-valued distributions.</summary>
internal static class DiscreteProbability
{
	/// <summary>Finds the first nonnegative integer whose CDF reaches the target.</summary>
	[Pure]
	internal static TInteger Quantile<TInteger>(Func<BigInteger, bool> reached, BigInteger maximum) where TInteger : IBinaryInteger<TInteger>
	{
		var (lower, upper) = ExponentialSearch.Bracket(reached, BigInteger.One, maximum);
		return TInteger.CreateChecked(Bisection.LowerBound(reached, lower, upper));
	}

	/// <summary>Computes log P(X = k | X ≥ k) using the preceding survival probability.</summary>
	[Pure]
	internal static T LogHazard<T>(T logMass, T logPreviousSurvival) where T : IFloatingPointIeee754<T>
		=> T.Min(T.Zero, logMass - logPreviousSurvival);
}
