using System.Numerics;
using MathForge.Numerical.Integration.Adaptive;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Logarithmic;

public static partial class LogarithmicFunctions
{
	#region Probability Functions

	/// <summary>Calculates the probability mass.</summary>
	[Pure]
	public static T ProbabilityMass<T>(T k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityMass(k, p));

	/// <summary>Calculates the logarithmic probability mass.</summary>
	[Pure]
	public static T LogProbabilityMass<T>(T k, T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNegativeOrZero(p);
		MathGuard.ThrowIfGreaterThanOrEqual(p, T.One);
		
		if (T.IsNaN(k))
			return T.NaN;

		if (!IsSupported(k))
			return T.NegativeInfinity;

		var logP = T.Log(p);
		var logNormalization = T.Log(-T.LogP1(-p));

		// Factor out the probability mass at one.
		return T.FusedMultiplyAdd(k - T.One, logP, LogMath.LogRatio(p, -T.LogP1(-p)) - T.Log(k));
	}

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
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNegativeOrZero(p);
		MathGuard.ThrowIfGreaterThanOrEqual(p, T.One);
		
		if (T.IsNaN(k))
			return T.NaN;

		if (NumericUtils.LessThan(k, T.One))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(k))
			return T.Zero;

		k = T.Floor(k);

		if (NumericUtils.AreEqual(k, T.One))
			return LogProbabilityMass(T.One, p);

		var logSurvival = LogSurvivalFunctionCore(k, p);

		if (NumericUtils.LessThanOrEqual(logSurvival, Logs<T>.NegativeNaturalTwo))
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

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public static TInteger Quantile<TInteger, TReal>(TReal probability, TReal p)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNegativeOrZero(p);
		MathGuard.ThrowIfGreaterThanOrEqual(p, TReal.One);
		MathGuard.ThrowIfNotProbability(probability);

		if (TReal.IsZero(probability))
			return TInteger.One;

		MathGuard.ThrowIfEquals(probability, TReal.One, MathGuardExceptionKind.Overflow, null, "The quantile is infinite.");

		var upperTail = NumericUtils.GreaterThan(probability, Fractions<TReal>.Half);

		var target = upperTail
			? TReal.LogP1(-probability)
			: TReal.Log(probability);

		bool Predicate(BigInteger k)
		{
			var value = TReal.CreateChecked(k);

			return upperTail
				? NumericUtils.LessThanOrEqual(LogSurvivalFunction(value, p), target)
				: NumericUtils.GreaterThanOrEqual(LogCumulativeDistribution(value, p), target);
		}

		if (Predicate(BigInteger.One))
			return TInteger.One;

		var maximum = BigInteger.CreateChecked(Floats<TReal>.MaxSafeInteger);
		var (lower, upper) = ExponentialSearch.Bracket(Predicate, new BigInteger(2), maximum);
		var result = Bisection.LowerBound(Predicate, lower, upper);

		return TInteger.CreateChecked(result);
	}

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public static T SurvivalFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(k, p));

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNegativeOrZero(p);
		MathGuard.ThrowIfGreaterThanOrEqual(p, T.One);
		
		if (T.IsNaN(k))
			return T.NaN;

		if (NumericUtils.LessThan(k, T.One))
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

			if (NumericUtils.LessThanOrEqual(u, T.Zero))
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

	/// <summary>Calculates the discrete hazard function.</summary>
	[Pure]
	public static T HazardFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogHazardFunction(k, p));

	/// <summary>Calculates the logarithmic discrete hazard function.</summary>
	[Pure]
	public static T LogHazardFunction<T>(T k, T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNegativeOrZero(p);
		MathGuard.ThrowIfGreaterThanOrEqual(p, T.One);
		
		if (!IsSupported(k))
			return T.NaN;

		if (NumericUtils.AreEqual(k, T.One))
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
}
