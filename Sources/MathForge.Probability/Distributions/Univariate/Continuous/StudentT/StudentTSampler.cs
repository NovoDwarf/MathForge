using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.StudentT;

/// <summary>Generates random samples from Student’s t distribution.</summary>
public static class StudentTSampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T degreesOfFreedom)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(degreesOfFreedom);
		MathArgumentException.ThrowIfNegativeOrZero(degreesOfFreedom);

		var nu = degreesOfFreedom;
		var z = StandardNormalSampler<T>.Sample(random);

		if (z == T.Zero)
			return T.Zero;

		var logGamma = GammaSampler<T>.SampleLog(random, nu * Fractions<T>.Half);
		var logMagnitude = T.Log(T.Abs(z)) + Fractions<T>.Half * (T.Log(nu) - Logs<T>.NaturalTwo - logGamma);
		var sample = T.CopySign(T.Exp(logMagnitude), z);

		return sample;
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T degreesOfFreedom, T location, T scale)
	{
		MathArgumentException.ThrowIfNotFinite(location);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		var sample = Sample(random, degreesOfFreedom);

		return T.FusedMultiplyAdd(scale, sample, location);
	}
}
