using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>Scales standard gamma moments using log(scale) or, for Erlang, −log(rate).</summary>
internal static class GammaMoments
{
	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	internal static T RawMoment<T>(T shape, T logScale, int order, T mean) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);
		return order switch
		{
			0 => T.One,
			1 => mean,
			_ => T.Exp(StandardGammaFunctions.LogRawMoment(shape, order) + T.CreateChecked(order) * logScale)
		};
	}

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	internal static T CentralMoment<T>(T shape, T logScale, int order, T variance) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);
		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => variance,
			_ => T.Exp(StandardGammaFunctions.LogCentralMoment(shape, order) + T.CreateChecked(order) * logScale)
		};
	}

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	internal static T Cumulant<T>(T shape, T logScale, int order, T mean, T variance) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);
		return order switch
		{
			1 => mean,
			2 => variance,
			_ => T.Exp(T.Log(shape) + LogGammaFunction.Calculate<T>(T.CreateChecked(order)) + T.CreateChecked(order) * logScale)
		};
	}
}
