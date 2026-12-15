using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>
/// Provides numerical functions for the generalized beta
/// distribution of the first kind.
/// </summary>
public sealed partial class GeneralizedBetaFirstKindFunctions<T> where T : IFloatingPointIeee754<T>
{
	private readonly BetaFunctions<T> _functions;
	private readonly T _logBeta;
	private readonly T _logScale;
	private readonly T _logP;
	private readonly T _logNormalization;
	private readonly T _logStandardDeviation;
	private readonly UnivariateMoments<T> _standardMoments;
	
	/// <summary>Initializes the generalized beta first kind functions.</summary>
	public GeneralizedBetaFirstKindFunctions(T alpha, T beta, T p, T scale)
	{
		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNotFinite(beta);
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNotFinite(scale);

		MathArgumentException.ThrowIfNegativeOrZero(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(beta);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		Alpha = alpha;
		Beta = beta;
		P = p;
		Scale = scale;

		AlphaP = alpha * p;

		_logBeta = LogBetaFunction.Calculate(alpha, beta);
		_logScale = T.Log(scale);
		_logP = T.Log(p);

		_logNormalization = _logP - _logScale - _logBeta;
		_functions = new BetaFunctions<T>(alpha, beta);
		_standardMoments = IsScaledBeta ? _functions.Moments : GeneralizedBetaFunctions.CalculateMoments(alpha, beta, p);
		_logStandardDeviation = _logScale + Fractions<T>.Half * T.Log(_standardMoments.Variance);

		StandardDeviation = T.Exp(_logStandardDeviation);
		Moments = new UnivariateMoments<T>(
			Scale * _standardMoments.Mean,
			T.Exp(Numbers<T>.Two * _logStandardDeviation),
			_standardMoments.Skewness,
			_standardMoments.ExcessKurtosis);
	}

	#region Parameters

	/// <summary>The first shape parameter.</summary>
	public T Alpha { get; }

	/// <summary>The second shape parameter.</summary>
	public T Beta { get; }

	/// <summary>The positive power parameter.</summary>
	public T P { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	/// <summary>The product of the first shape parameter and the power parameter.</summary>
	public T AlphaP { get; }

	/// <summary>The location of a mode inside the support.</summary>
	public T InteriorMode
	{
		get
		{
			if (!(AlphaP > T.One && Beta > T.One))
				return T.NaN;

			var a = T.IsPositiveInfinity(AlphaP)
				? Alpha - T.One / P
				: (AlphaP - T.One) / P;

			var b = Beta - T.One;

			var logRatio = a >= b
				? -T.LogP1(b / a)
				: T.Log(a) - T.Log(b) - T.LogP1(a / b);

			return TransformLogBeta(logRatio);
		}
	}

	#endregion

	#region Classification

	/// <summary>Whether the parameters give a beta distribution.</summary>
	public bool IsBeta => P == T.One && Scale == T.One;

	/// <summary>Whether the law reduces to a scaled beta distribution.</summary>
	public bool IsScaledBeta => P == T.One;

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => AlphaP == T.One && Beta == T.One;

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => IsUniform || (IsScaledBeta && Alpha == Beta);

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper support bound.</summary>
	public T Maximum => Scale;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <summary>The 0.5 quantile.</summary>
	public T Median => IsSymmetric ? Scale * Fractions<T>.Half : Quantile(Fractions<T>.Half);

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
				return _logScale;

			if (IsScaledBeta)
				return _functions.DifferentialEntropy + _logScale;

			var expectedLog = DigammaFunction.Calculate(Alpha) - DigammaFunction.Calculate(Alpha + Beta);

			return _functions.DifferentialEntropy
				   + _logScale
				   - _logP
				   + (T.One / P - T.One) * expectedLog;
		}
	}

	#endregion

	#region Transformations

	/// <summary>Calculates the transform beta.</summary>
	[Pure]
	internal T TransformBeta(T value)
		=> TransformBeta(value, P, Scale);

	/// <summary>Calculates the transform beta.</summary>
	[Pure]
	internal static T TransformBeta(T value, T p, T scale)
	{
		if (T.IsNaN(value))
			return T.NaN;

		if (value <= T.Zero)
			return T.Zero;

		return value >= T.One ? scale : TransformLogBeta(T.Log(value), p, scale);
	}

	[Pure]
	private T TransformLogBeta(T logValue)
		=> TransformLogBeta(logValue, P, Scale);

	[Pure]
	private static T TransformLogBeta(T logValue, T p, T scale)
	{
		var exponent = logValue / p;
		var factor = T.Exp(exponent);
		var result = T.IsNormal(factor)
			? scale * factor
			: LogMath.Scale(scale, exponent);

		return T.Clamp(result, T.Zero, scale);
	}

	#endregion

	#region Numerical Helpers

	[Pure]
	private T EvaluateLogBetaSurvival(T logRatio, T logPower)
	{
		if (logPower <= Logs<T>.NegativeNaturalTwo)
			return LogMath.LogOneMinusExp(EvaluateLogBetaLowerTail(Alpha, Beta, logPower));

		return EvaluateLogBetaLowerTail(Beta, Alpha, CalculateLogPowerComplement(logRatio, logPower));
	}

	[Pure]
	private T CalculateLogPowerComplement(T logRatio, T logPower)
	{
		if (logPower == T.Zero && logRatio < T.Zero)
			return _logP + T.Log(-logRatio);

		return LogMath.LogOneMinusExp(logPower);
	}

	#endregion

	private static class Constants
	{
		public static readonly T LogAsymptoticTolerance = T.Log(Floats<T>.MachineEpsilon);
	}
}
