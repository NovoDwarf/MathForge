using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Functions.Special.Gamma;
using MathForge.Numerical.Integration;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.Summation;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions;

/// <summary>
/// Provides probability, reliability, moment and generating functions
/// for the logarithmic series distribution.
/// </summary>
public static class LogarithmicFunctions
{
	#region Probability Mass

	/// <summary>Calculates the probability mass.</summary>
	[Pure]
	public static T ProbabilityMass<T>(T k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityMass(k, p));

	/// <summary>Calculates the logarithmic probability mass.</summary>
	[Pure]
	public static T LogProbabilityMass<T>(T k, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);

		if (T.IsNaN(k))
			return T.NaN;

		if (!IsSupported(k))
			return T.NegativeInfinity;

		var logP = T.Log(p);
		var logNormalization = T.Log(-T.LogP1(-p));

		// Factor out the probability mass at one.
		return T.FusedMultiplyAdd(k - T.One, logP, LogMath.LogRatio(p, -T.LogP1(-p)) - T.Log(k));
	}

	#endregion

	#region Cumulative Distribution

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public static T CumulativeDistribution<T>(T k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(k, p));

	/// <summary>
	/// Calculates the logarithmic cumulative distribution function.
	/// </summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T k, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);

		if (T.IsNaN(k))
			return T.NaN;

		if (k < T.One)
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(k))
			return T.Zero;

		k = T.Floor(k);

		if (k == T.One)
			return LogProbabilityMass(T.One, p);

		var logSurvival = LogSurvivalFunctionCore(k, p);

		if (logSurvival <= Logs<T>.NegativeNaturalTwo)
			return LogMath.LogOneMinusExp(logSurvival);

		var normalization = -T.LogP1(-p);

		T Integrand(T t)
		{
			if (T.IsZero(t))
				return T.One;

			var u = normalization * t;
			var logBase = LogMath.LogOneMinusExp(-u);

			return -T.ExpM1(k * logBase);
		}

		var integral = AdaptiveSimpsonIntegrator.Integrate(
			Integrand,
			T.Zero,
			T.One,
			Constants<T>.IntegrationTolerance);

		return T.Log(T.Clamp(integral, T.Zero, T.One));
	}

	#endregion

	#region Survival Function

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public static T SurvivalFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(k, p));

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);

		if (T.IsNaN(k))
			return T.NaN;

		if (k < T.One)
			return T.Zero;

		if (T.IsPositiveInfinity(k))
			return T.NegativeInfinity;

		return LogSurvivalFunctionCore(T.Floor(k), p);
	}

	private static T LogSurvivalFunctionCore<T>(T k, T p)
		where T : IFloatingPointIeee754<T>
	{
		var normalization = -T.LogP1(-p);
		var logP = T.Log(p);
		var logScale = k * logP;

		// Rescale the integration variable to reduce the
		// concentration of the integrand near the endpoint.
		var slope = k * normalization * ((T.One - p) / p);
		var scale = T.Max(T.One, slope);
		var extent = T.Min(scale, Constants<T>.IntegrationExtent);

		T Integrand(T t)
		{
			if (T.IsZero(t))
				return T.One;

			var offset = t / scale;
			var u = normalization * (T.One - offset);

			if (u <= T.Zero)
				return T.Zero;

			var logBase = LogMath.LogOneMinusExp(-u);

			return T.Exp(T.Min(T.Zero, k * (logBase - logP)));
		}

		var integral = AdaptiveSimpsonIntegrator.Integrate(
			Integrand,
			T.Zero,
			extent,
			Constants<T>.IntegrationTolerance);

		return T.Min(T.Zero, logScale + T.Log(integral) - T.Log(scale));
	}

	#endregion

	#region Quantiles

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public static TInteger Quantile<TInteger, TReal>(TReal probability, TReal p)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNotProbability(probability);

		if (TReal.IsZero(probability))
			return TInteger.One;

		if (probability == TReal.One)
			throw new OverflowException("The quantile is infinite.");

		var upperTail = probability > Fractions<TReal>.Half;

		var target = upperTail
			? TReal.LogP1(-probability)
			: TReal.Log(probability);

		bool Predicate(BigInteger k)
		{
			var value = TReal.CreateChecked(k);

			return upperTail
				? LogSurvivalFunction(value, p) <= target
				: LogCumulativeDistribution(value, p) >= target;
		}

		if (Predicate(BigInteger.One))
			return TInteger.One;

		var maximum = BigInteger.CreateChecked(Floats<TReal>.MaxSafeInteger);
		var (lower, upper) = ExponentialSearch.Bracket(Predicate, new BigInteger(2), maximum);
		var result = Bisection.LowerBound(Predicate, lower, upper);

		return TInteger.CreateChecked(result);
	}

	#endregion

	#region Reliability

	/// <summary>Calculates the discrete hazard function.</summary>
	[Pure]
	public static T HazardFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogHazardFunction(k, p));

	/// <summary>Calculates the logarithmic discrete hazard function.</summary>
	[Pure]
	public static T LogHazardFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);

		if (!IsSupported(k))
			return T.NaN;

		if (k == T.One)
			return LogProbabilityMass(k, p);

		return T.Min(T.Zero, LogProbabilityMass(k, p) - LogSurvivalFunctionCore(k - T.One, p));
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public static T CumulativeHazardFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
		=> -LogSurvivalFunction(k, p);

	/// <summary>
	/// Calculates the logarithmic cumulative hazard function.
	/// </summary>
	[Pure]
	public static T LogCumulativeHazardFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
		=> T.Log(CumulativeHazardFunction(k, p));

	#endregion

	#region Characteristics

	/// <summary>Calculates the arithmetic mean.</summary>
	[Pure]
	public static T Mean<T>(T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);

		var q = T.One - p;
		var normalization = -T.LogP1(-p);

		return (p / normalization) / q;
	}

	/// <summary>Gets the mode of the distribution.</summary>
	[Pure]
	public static TInteger Mode<TInteger>() where TInteger : IBinaryInteger<TInteger>
		=> TInteger.One;

	/// <summary>Calculates the univariate moment characteristics.</summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);

		if (p < Constants<T>.SmallParameterThreshold)
			return CalculateSmallParameterMoments(p);

		var q = T.One - p;
		var normalization = -T.LogP1(-p);

		// Raw moments of Y = q * X.
		var m1 = p / normalization;
		var m2 = m1;
		var m3 = m1 * (T.One + p);
		var m4 = m1 * T.FusedMultiplyAdd(p, p + Numbers<T>.Four, T.One);

		var moments = MomentMath.FromRawMoments(m1, m2, m3, m4);

		return new UnivariateMoments<T>(
			moments.Mean / q,
			moments.Variance / q / q,
			moments.Skewness,
			moments.ExcessKurtosis);
	}

	private static UnivariateMoments<T> CalculateSmallParameterMoments<T>(
		T p)
		where T : IFloatingPointIeee754<T>
	{
		var normalization = -T.LogP1(-p);

		// Calculate normalized raw moments of Y = X - 1,
		// factoring out p to prevent premature underflow.
		var mass = p / normalization / Numbers<T>.Two;

		var m1 = new CompensatedSum<T>();
		var m2 = new CompensatedSum<T>();
		var m3 = new CompensatedSum<T>();
		var m4 = new CompensatedSum<T>();

		for (var k = 2; k <= Constants<T>.MaximumMomentTerms; k++)
		{
			var y = T.CreateChecked(k - 1);
			var y2 = y * y;

			m1.Add(y * mass);
			m2.Add(y2 * mass);
			m3.Add(y2 * y * mass);

			var term = y2 * y2 * mass;

			m4.Add(term);

			if (T.IsZero(mass) || term <= Floats<T>.MachineEpsilon * m4.Value)
				break;
			
			var current = T.CreateChecked(k);
			var next = T.CreateChecked(k + 1);

			mass *= p * (current / next);
		}

		var mean = p * m1.Value;

		var varianceFactor = T.FusedMultiplyAdd(
			-mean,
			m1.Value,
			m2.Value);

		var thirdFactor =
			m3.Value
			- Numbers<T>.Three * mean * m2.Value
			+ Numbers<T>.Two * mean * mean * m1.Value;

		var fourthFactor =
			m4.Value
			- Numbers<T>.Four * mean * m3.Value
			+ Numbers<T>.Six * mean * mean * m2.Value
			- Numbers<T>.Three * mean * mean * mean * m1.Value;

		var variance = p * varianceFactor;
		var deviation = T.Sqrt(p) * T.Sqrt(varianceFactor);
		var skewness = (thirdFactor / varianceFactor) / deviation;
		var excessKurtosis = ((fourthFactor / varianceFactor) / varianceFactor) / p - Numbers<T>.Three;

		return new UnivariateMoments<T>(T.One + mean, variance, skewness, excessKurtosis);
	}

	#endregion

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public static T FactorialMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogFactorialMoment(p, order));

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public static T LogFactorialMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		var normalization = -T.LogP1(-p);
		var logQ = T.LogP1(-p);

		return T.FusedMultiplyAdd(
			T.CreateChecked(order - 1),
			T.Log(p) - logQ,
			LogGammaFunction.Calculate(T.CreateChecked(order)) + LogMath.LogRatio(p, normalization) - logQ);
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => Mean(p),
			_ => T.Exp(LogRawMoment(p, order))
		};
	}

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public static T LogRawMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		return MomentMath.LogRawMomentFromLogFactorialMoments<T>(r => LogFactorialMoment(p, r), order);
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order == 1)
			return T.Zero;

		var moments = CalculateMoments(p);

		return order switch
		{
			2 => moments.Variance,
			3 => MomentMath.CentralMoment(moments.Skewness, moments.StandardDeviation, order),
			4 => MomentMath.CentralMoment(moments.Kurtosis, moments.StandardDeviation, order),
			_ => SignedLogCentralMoment(p, order).ToValue()
		};
	}

	/// <summary>
	/// Calculates a central moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public static SignedLog<T> SignedLogCentralMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => SignedLog<T>.One,
			1 => SignedLog<T>.Zero,
			<= 4 => SignedLog<T>.FromValue(CentralMoment(p, order)),
			_ => MomentMath.LogCentralMomentFromLogRawMoments<T>(r => LogRawMoment(p, r), order)
		};
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return T.One;
			default:
			{
				var moments = CalculateMoments(p);

				return order switch
				{
					3 => moments.Skewness,
					4 => moments.Kurtosis,
					_ => MomentMath.LogStandardizedMomentFromLogRawMoments<T>(r => LogRawMoment(p, r), order).ToValue()
				};
			}
		}
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public static T Cumulant<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		var moments = CalculateMoments(p);

		return order switch
		{
			1 => moments.Mean,
			2 => moments.Variance,
			3 => CentralMoment(p, order),
			_ => MomentMath.LogScaleCentralMoment(StandardizedCumulant(p, order), T.Log(moments.StandardDeviation), order)
		};
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public static T StandardizedCumulant<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		var moments = CalculateMoments(p);

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			3 => moments.Skewness,
			4 => moments.ExcessKurtosis,
			_ => MomentMath.CumulantFromCentralMoments<T>(r => StandardizedMoment(p, r), order)
		};
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(T p, T z) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityGeneratingFunction(p, z));

	/// <summary>
	/// Calculates the logarithmic probability generating function
	/// for arguments in the unit interval.
	/// </summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(T p, T z) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		MathArgumentException.ThrowIfNotProbability(z);

		if (T.IsZero(z))
			return T.NegativeInfinity;

		if (z == T.One)
			return T.Zero;

		return LogMomentGeneratingFunctionCore(p, T.Log(z));
	}

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public static T MomentGeneratingFunction<T>(T p, T t) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogMomentGeneratingFunction(p, t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public static T LogMomentGeneratingFunction<T>(T p, T t) where T : IFloatingPointIeee754<T>
	{
		ValidateParameter(p);
		return LogMomentGeneratingFunctionCore(p, t);
	}

	private static T LogMomentGeneratingFunctionCore<T>(T p, T t) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (T.IsZero(t))
			return T.Zero;

		var logP = T.Log(p);

		if (t >= -logP)
			return T.PositiveInfinity;

		var normalization = -T.LogP1(-p);
		var logArgument = logP + t;

		// Preserve the first-order variation near t = 0.
		if (T.Abs(t) <= Constants<T>.MgfThreshold)
		{
			var ratio = (p / (T.One - p)) * T.ExpM1(t);

			if (T.Abs(ratio) <= Fractions<T>.Half)
			{
				var delta = -T.LogP1(-ratio);

				return T.LogP1(delta / normalization);
			}
		}

		if (logArgument <= Constants<T>.LogMachineEpsilon)
			return logArgument - T.Log(normalization);

		var logComplement =
			LogMath.LogOneMinusExp(logArgument);

		return T.Log(-logComplement) - T.Log(normalization);
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public static T CumulantGeneratingFunction<T>(T p, T t) where T : IFloatingPointIeee754<T>
		=> LogMomentGeneratingFunction(p, t);

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public static T LaplaceTransform<T>(T p, T s) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogLaplaceTransform(p, s));

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public static T LogLaplaceTransform<T>(T p, T s) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(s);
		return LogMomentGeneratingFunction(p, -s);
	}

	#endregion

	#region Validation

	[Pure]
	private static bool IsSupported<T>(T k) where T : IFloatingPointIeee754<T>
		=> T.IsFinite(k) && k >= T.One && T.IsInteger(k);

	private static void ValidateParameter<T>(T p) where T : IFloatingPointIeee754<T>
	{
		if (!T.IsFinite(p) || p <= T.Zero || p >= T.One)
			throw new ArgumentOutOfRangeException(nameof(p));
	}

	#endregion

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