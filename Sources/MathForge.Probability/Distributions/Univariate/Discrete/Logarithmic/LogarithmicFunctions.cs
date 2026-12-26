using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Distributions.Univariate.Discrete.Logarithmic;

/// <summary>
/// Provides probability, reliability, moment and generating functions
/// for the logarithmic series distribution.
/// </summary>
public static partial class LogarithmicFunctions
{
	[Pure]
	private static bool IsSupported<T>(T k) where T : IFloatingPointIeee754<T>
		=> T.IsFinite(k) && NumericUtils.GreaterThanOrEqual(k, T.One) && T.IsInteger(k);

	/// <summary>Gets the mode of the distribution.</summary>
	[Pure]
	public static TInteger Mode<TInteger>() where TInteger : IBinaryInteger<TInteger>
		=> TInteger.One;

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		public const int MaximumMomentTerms = 128;

		public static readonly T SmallParameterThreshold = T.One / Numbers<T>.Ten;

		public static readonly T IntegrationTolerance = Numbers<T>.Eight * Floats<T>.MachineEpsilon;

		public static readonly T LogMachineEpsilon = T.Log(Floats<T>.MachineEpsilon);

		public static readonly T IntegrationExtent = -LogMachineEpsilon + Numbers<T>.Eight;

		public static readonly T MgfThreshold = T.One / Numbers<T>.Eight;
	}
}
