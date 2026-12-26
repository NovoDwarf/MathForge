using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.StudentT;

/// <summary>Evaluates probability functions for Student’s t distribution.</summary>
public sealed partial class StudentTFunctions<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T AsymptoticThreshold = T.CreateSaturating(100_000);

	private readonly T _logScale;
	private readonly T _logNormalization;
	private readonly T _logStandardDeviation;
	
	private const int QuantileIterations = 2200;

	/// <summary>Initializes the student tfunctions.</summary>
	public StudentTFunctions(T degreesOfFreedom, T location, T scale)
	{
		MathGuard.ThrowIfNotFinite(degreesOfFreedom);
		MathGuard.ThrowIfNegativeOrZero(degreesOfFreedom);

		MathGuard.ThrowIfNotFinite(location);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		DegreesOfFreedom = degreesOfFreedom;
		Location = location;
		Scale = scale;

		_logScale = T.Log(scale);
		_logNormalization = LogNormalization(degreesOfFreedom);
		_logStandardDeviation = CalculateLogStandardDeviation();

		StandardDeviation = T.Exp(_logStandardDeviation);
		Moments = CalculateMoments();
	}

	/// <summary>The degrees of freedom.</summary>
	public T DegreesOfFreedom { get; }

	/// <summary>The location parameter.</summary>
	public T Location { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	#region Classification

	/// <summary>Whether the mean is finite.</summary>
	public bool HasFiniteMean => NumericUtils.GreaterThan(DegreesOfFreedom, T.One);

	/// <summary>Whether the variance is finite.</summary>
	public bool HasFiniteVariance => NumericUtils.GreaterThan(DegreesOfFreedom, Numbers<T>.Two);

	/// <summary>Whether the skewness is finite.</summary>
	public bool HasFiniteSkewness => NumericUtils.GreaterThan(DegreesOfFreedom, Numbers<T>.Three);

	/// <summary>Whether the kurtosis is finite.</summary>
	public bool HasFiniteKurtosis => NumericUtils.GreaterThan(DegreesOfFreedom, Numbers<T>.Four);

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Location, T.Zero) && NumericUtils.AreEqual(Scale, T.One);

	/// <summary>Whether the law reduces to a Cauchy distribution.</summary>
	public bool IsCauchy => NumericUtils.AreEqual(DegreesOfFreedom, T.One);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <summary>The 0.5 quantile.</summary>
	public T Median => Location;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy
	{
		get
		{
			var half = DegreesOfFreedom * Fractions<T>.Half;
			var shifted = half + Fractions<T>.Half;

			// Asymptotic expansion for large degrees of freedom.
			if (NumericUtils.LessThan(DegreesOfFreedom, AsymptoticThreshold))
				return _logScale - _logNormalization + shifted * (DigammaFunction.Calculate(shifted) - DigammaFunction.Calculate(half));
			
			var inverse = T.One / DegreesOfFreedom;

			return _logScale
			       + Fractions<T>.Half * (T.One + Maths<T>.LnTau)
			       + inverse
			       + inverse * inverse * Fractions<T>.Quarter;

		}
	}

	#endregion

	#region Transformations

	/// <summary>Maps a value to standard coordinates.</summary>
	[Pure]
	public T Standardize(T x)
	{
		var difference = x - Location;

		if (T.IsInfinity(difference) && T.IsFinite(x))
			return x / Scale - Location / Scale;

		return difference / Scale;
	}

	/// <summary>Maps a standardized value back to the original coordinates.</summary>
	[Pure]
	public T Destandardize(T z)
		=> T.FusedMultiplyAdd(Scale, z, Location);

	#endregion

	/// <summary>Calculates the natural logarithm of the normalization.</summary>
	[Pure]
	public static T LogNormalization(T nu)
	{
		ValidateDegreesOfFreedom(nu);

		if (NumericUtils.AreEqual(nu, T.One))
			return -Maths<T>.LnPi;

		// Asymptotic expansion avoids cancellation
		// between large log-gamma values.
		if (NumericUtils.GreaterThanOrEqual(nu, AsymptoticThreshold))
		{
			var inverse = T.One / nu;
			return -Maths<T>.LnSqrtTau - inverse / Numbers<T>.Four + inverse * inverse * inverse / T.CreateChecked(24);
		}

		var halfNu = nu * Fractions<T>.Half;
		return LogGammaRatioFunction.Calculate(halfNu, Fractions<T>.Half) - Fractions<T>.Half * (T.Log(nu) + Maths<T>.LnPi);
	}

	private static void ValidateDegreesOfFreedom(T nu)
	{
		MathGuard.ThrowIfNotFinite(nu);
		MathGuard.ThrowIfNegativeOrZero(nu);
	}
}
