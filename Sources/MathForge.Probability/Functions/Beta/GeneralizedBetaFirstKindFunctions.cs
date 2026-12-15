using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Functions.Special.Beta;
using MathForge.Numerical.Functions.Special.Gamma;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions.Beta;

/// <summary>
/// Provides numerical functions for the generalized beta
/// distribution of the first kind.
/// </summary>
public sealed class GeneralizedBetaFirstKindFunctions<T> where T : IFloatingPointIeee754<T>
{
	private readonly BetaFunctions<T> _functions;

	private readonly T _logBeta;
	private readonly T _logScale;
	private readonly T _logP;
	private readonly T _logNormalization;
	private readonly T _logStandardDeviation;

	private readonly UnivariateMoments<T> _standardMoments;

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

	public T Alpha { get; }

	public T Beta { get; }

	public T P { get; }

	public T Scale { get; }

	public T AlphaP { get; }

	public T Minimum => T.Zero;

	public T Maximum => Scale;

	public T Mean => Moments.Mean;

	public T Median => IsSymmetric ? Scale * Fractions<T>.Half : Quantile(Fractions<T>.Half);

	public T StandardDeviation { get; }

	public UnivariateMoments<T> Moments { get; }

	public bool IsBeta => P == T.One && Scale == T.One;

	public bool IsScaledBeta => P == T.One;

	public bool IsUniform => AlphaP == T.One && Beta == T.One;

	public bool IsSymmetric => IsUniform || (IsScaledBeta && Alpha == Beta);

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
	
	#region Probability Functions

	[Pure]
	public T Quantile(T p)
	{
		MathArgumentException.ThrowIfNotProbability(p);

		if (p == T.Zero)
			return Minimum;

		if (p == T.One)
			return Maximum;

		if (IsUniform)
			return Scale * p;

		if (IsSymmetric && p == Fractions<T>.Half)
			return Scale * Fractions<T>.Half;

		if (p <= Fractions<T>.Half)
		{
			var target = T.Log(p);
			
			return Bisection.LowerBoundRepresentable(x => LogCumulativeDistribution(x) >= target, Minimum, Maximum);
		}

		var logSurvival = T.LogP1(-p);

		return Bisection.LowerBoundRepresentable(x => LogSurvivalFunction(x) <= logSurvival, Minimum, Maximum);
	}

	[Pure]
	public T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x < Minimum || x > Maximum)
			return T.NegativeInfinity;

		if (IsUniform)
			return -_logScale;

		if (x == Minimum)
			return LogBoundaryDensity(AlphaP);

		if (x == Maximum)
			return LogBoundaryDensity(Beta);

		var logRatio = LogMath.LogRatio(x, Scale);
		var logPower = P * logRatio;

		var result = _logNormalization;

		if (AlphaP != T.One)
			result += T.FusedMultiplyAdd(Alpha, logPower, -logRatio);
		
		if (Beta == T.One)
			return result;

		return T.FusedMultiplyAdd(Beta - T.One, CalculateLogPowerComplement(logRatio, logPower), result);
	}

	[Pure]
	public T CumulativeDistribution(T x)
		=> T.Exp(LogCumulativeDistribution(x));

	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.NegativeInfinity;

		if (x >= Maximum)
			return T.Zero;

		var logRatio = LogMath.LogRatio(x, Scale);

		if (IsUniform)
			return logRatio;

		return EvaluateLogBetaCumulative(logRatio, P * logRatio);
	}

	#endregion
	
	#region Reliability

	[Pure]
	public T SurvivalFunction(T x)
		=> T.Exp(LogSurvivalFunction(x));

	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.Zero;

		if (x >= Maximum)
			return T.NegativeInfinity;

		if (IsUniform)
			return LogMath.LogRatio(Scale - x, Scale);

		var logRatio = LogMath.LogRatio(x, Scale);

		return EvaluateLogBetaSurvival(logRatio, P * logRatio);
	}

	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || x > Maximum)
			return T.NaN;

		if (x < Minimum)
			return T.NegativeInfinity;

		if (x == Maximum)
			return T.PositiveInfinity;

		if (IsUniform)
			return -T.Log(Scale - x);

		if (x == Minimum)
			return LogProbabilityDensity(x);

		var logRatio = LogMath.LogRatio(x, Scale);
		var logPower = P * logRatio;
		var logComplement = CalculateLogPowerComplement(logRatio, logPower);

		var threshold = Constants.LogAsymptoticTolerance;

		if (logComplement >= threshold || T.Log(Alpha) + logComplement >= threshold || T.Log(Beta) + logComplement >= threshold)
			return LogProbabilityDensity(x) - EvaluateLogBetaSurvival(logRatio, logPower);
		
		var logJacobian = _logP - _logScale + logPower - logRatio;

		return T.Log(Beta) + logJacobian - logComplement;

	}

	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion
	
	#region Moments

	[Pure]
	public T RawMoment(int order) 
		=> T.Exp(LogRawMoment(order));

	[Pure]
	public T LogRawMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		return MomentMath.ScaleLogMoment(LogStandardRawMoment(order), _logScale, order);
	}

	[Pure]
	public T CentralMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return Moments.Variance;
		}

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		if (IsUniform)
		{
			var n = T.CreateChecked(order);
			return T.Exp(n * (_logScale - Logs<T>.NaturalTwo) - T.Log(n + T.One));
		}

		if (IsScaledBeta)
			return LogMath.Scale(_functions.CentralMoment(order), T.CreateChecked(order) * _logScale);
		
		return order switch
		{
			3 => LogMath.Scale(Moments.Skewness, Numbers<T>.Three * _logStandardDeviation),
			4 => LogMath.Scale(Moments.Kurtosis, Numbers<T>.Four * _logStandardDeviation),
			_ => CalculateLogStandardCentralMoment(order).Scale(T.CreateChecked(order) * _logScale).ToValue()
		};
	}

	[Pure]
	public T StandardizedMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
		}

		if (!(_standardMoments.Variance > T.Zero))
			return T.NaN;

		switch (order)
		{
			case 2: return T.One;
			case 3: return Moments.Skewness;
			case 4: return Moments.Kurtosis;
		}

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		if (IsUniform)
		{
			var n = T.CreateChecked(order);
			return T.Exp(Fractions<T>.Half * n * Logs<T>.NaturalThree - T.Log(n + T.One));
		}

		if (IsScaledBeta)
			return _functions.StandardizedMoment(order);

		var logStandardDeviation = Fractions<T>.Half * T.Log(_standardMoments.Variance);

		return CalculateLogStandardCentralMoment(order)
			.Scale(-T.CreateChecked(order) * logStandardDeviation)
			.ToValue();
	}

	[Pure]
	private T LogStandardRawMoment(int order)
	{
		if (order == 0)
			return T.Zero;

		if (IsUniform)
			return -T.Log(T.CreateChecked(order) + T.One);

		if (IsScaledBeta)
			return _functions.LogRawMoment(order);

		return GeneralizedBetaFunctions.LogRawMomentCore(
			Alpha, Beta, P, order);
	}

	[Pure]
	private SignedLog<T> CalculateLogStandardCentralMoment(int order)
		=> MomentMath.LogCentralMomentFromLogRawMoments(LogStandardRawMoment, order);

	#endregion
	
	#region Numerical Functions

	[Pure]
	private T EvaluateLogBetaCumulative(T logRatio, T logPower)
	{
		if (logPower <= Logs<T>.NegativeNaturalTwo)
			return EvaluateLogBetaLowerTail(Alpha, Beta, logPower);
		
		var logComplement = CalculateLogPowerComplement(logRatio, logPower);

		return LogMath.LogOneMinusExp(EvaluateLogBetaLowerTail(Beta, Alpha, logComplement));

	}

	[Pure]
	private T EvaluateLogBetaSurvival(T logRatio, T logPower)
	{
		if (logPower <= Logs<T>.NegativeNaturalTwo)
			return LogMath.LogOneMinusExp(EvaluateLogBetaLowerTail(Alpha, Beta, logPower));
		
		return EvaluateLogBetaLowerTail(Beta, Alpha, CalculateLogPowerComplement(logRatio, logPower));
	}

	[Pure]
	private T EvaluateLogBetaLowerTail(T shape, T oppositeShape, T logValue)
	{
		var value = T.Exp(logValue);

		if (value > T.Zero)
			return RegularizedIncompleteBetaFunction.LogCalculate(value, shape, oppositeShape);
		
		return T.Min(
			T.Zero,
			T.FusedMultiplyAdd(shape, logValue, -T.Log(shape) - _logBeta));
	}

	[Pure]
	private T CalculateLogPowerComplement(T logRatio, T logPower)
	{
		if (logPower == T.Zero && logRatio < T.Zero)
			return _logP + T.Log(-logRatio);

		return LogMath.LogOneMinusExp(logPower);
	}

	[Pure]
	private T LogBoundaryDensity(T shape)
	{
		if (shape < T.One)
			return T.PositiveInfinity;

		return shape > T.One ? T.NegativeInfinity : _logNormalization;
	}

	[Pure]
	internal T TransformBeta(T value)
		=> TransformBeta(value, P, Scale);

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

	private static class Constants
	{
		public static readonly T LogAsymptoticTolerance = T.Log(Floats<T>.MachineEpsilon);
	}
}