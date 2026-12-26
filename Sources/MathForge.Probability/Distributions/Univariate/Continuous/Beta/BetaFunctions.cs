using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerical.Stability;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>
/// Provides numerical functions for the beta distribution.
/// </summary>
public sealed partial class BetaFunctions<T> where T : IFloatingPointIeee754<T>
{
	private readonly T _logBeta;

	/// <summary>Initializes the beta functions.</summary>
	public BetaFunctions(T alpha, T beta)
	{
		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNegativeOrZero(alpha);

		MathGuard.ThrowIfNotFinite(beta);
		MathGuard.ThrowIfNegativeOrZero(beta);

		Alpha = alpha;
		Beta = beta;

		_logBeta = LogBetaFunction.Calculate(alpha, beta);

		MathGuard.ThrowIfNotFinite(_logBeta, MathGuardExceptionKind.Arithmetic, null, "Failed to evaluate the logarithmic beta function.");

		Mean = RatioMath.FractionOfSum(alpha, beta);
		ComplementaryMean = RatioMath.FractionOfSum(beta, alpha);
		InverseConcentration = RatioMath.ReciprocalSum(alpha, beta, T.One);
		StandardDeviation = T.Sqrt(Mean) * T.Sqrt(ComplementaryMean) * T.Sqrt(InverseConcentration);
		Moments = CalculateMoments();
	}

	/// <summary>The first shape parameter.</summary>
	public T Alpha { get; }

	/// <summary>The second shape parameter.</summary>
	public T Beta { get; }

	/// <summary>The complementary mean.</summary>
	public T ComplementaryMean { get; }

	/// <summary>The inverse concentration.</summary>
	public T InverseConcentration { get; }

	/// <summary>The location of a mode inside the support.</summary>
	public T InteriorMode => NumericUtils.GreaterThan(Alpha, T.One) && NumericUtils.GreaterThan(Beta, T.One)
		? RatioMath.FractionOfSum(Alpha - T.One, Beta - T.One)
		: T.NaN;

	#region Classification

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => NumericUtils.AreEqual(Alpha, T.One) && NumericUtils.AreEqual(Beta, T.One);

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => NumericUtils.AreEqual(Alpha, Beta);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean { get; }

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy
	{
		get
		{
			if (IsUniform)
				return T.Zero;

			var sum = Alpha + Beta;

			return _logBeta
				- (Alpha - T.One) * DigammaFunction.Calculate(Alpha)
				- (Beta - T.One) * DigammaFunction.Calculate(Beta)
				+ (sum - Numbers<T>.Two)
				* DigammaFunction.Calculate(sum);
		}
	}

	#endregion
}
