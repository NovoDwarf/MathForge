using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Functions.Binomial;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions;

/// <summary>
/// Provides probability, reliability and moment functions
/// for the generalized Rademacher distribution.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
public sealed class RademacherFunctions<T> where T : IFloatingPointIeee754<T>
{
	private readonly BernoulliFunctions<T> _bernoulli;

	private readonly T _logP;
	private readonly T _logQ;

	/// <summary>Initializes the distribution functions.</summary>
	public RademacherFunctions(T probability)
	{
		MathArgumentException.ThrowIfNotProbability(probability);

		P = probability;
		Q = T.One - probability;

		_logP = T.Log(P);
		_logQ = T.LogP1(-P);

		_bernoulli = new BernoulliFunctions<T>(probability);

		Moments = new UnivariateMoments<T>(
			T.FusedMultiplyAdd(Numbers<T>.Two, P, -T.One),
			Numbers<T>.Four * _bernoulli.Moments.Variance,
			_bernoulli.Moments.Skewness,
			_bernoulli.Moments.ExcessKurtosis);
	}

	#region Parameters

	/// <summary>Gets the probability of a positive outcome.</summary>
	public T P { get; }

	/// <summary>Gets the probability of a negative outcome.</summary>
	public T Q { get; }

	#endregion

	#region Classification

	/// <summary>Indicates whether the distribution is degenerate.</summary>
	public bool IsDegenerate => T.IsZero(P) || P == T.One;

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => P == Fractions<T>.Half;

	/// <summary>Indicates whether the distribution is standard Rademacher.</summary>
	public bool IsStandard => IsSymmetric;

	/// <summary>Indicates whether the distribution is uniform on its support.</summary>
	public bool IsUniform => IsDegenerate || IsSymmetric;

	#endregion

	#region Support

	/// <summary>Gets the smallest possible outcome.</summary>
	[Pure]
	public TInteger Minimum<TInteger>() where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> P == T.One ? TInteger.One : TInteger.NegativeOne;

	/// <summary>Gets the largest possible outcome.</summary>
	[Pure]
	public TInteger Maximum<TInteger>() where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> T.IsZero(P) ? TInteger.NegativeOne : TInteger.One;

	/// <summary>Determines whether an outcome belongs to the support.</summary>
	[Pure]
	public bool Contains<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> (x == TInteger.NegativeOne && Q > T.Zero) || (x == TInteger.One && P > T.Zero);

	#endregion

	#region Characteristics

	/// <summary>Gets the arithmetic mean.</summary>
	public T Mean => Moments.Mean;

	/// <summary>Gets the variance.</summary>
	public T Variance => Moments.Variance;

	/// <summary>Gets the standard deviation.</summary>
	public T StandardDeviation => Numbers<T>.Two * T.Sqrt(P * Q);

	/// <summary>Gets the skewness.</summary>
	public T Skewness => Moments.Skewness;

	/// <summary>Gets the kurtosis.</summary>
	public T Kurtosis => Moments.Kurtosis;

	/// <summary>Gets the excess kurtosis.</summary>
	public T ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>Gets the Shannon entropy in nats.</summary>
	public T Entropy
	{
		get
		{
			if (IsDegenerate)
				return T.Zero;

			return -T.FusedMultiplyAdd(P, _logP, Q * _logQ);
		}
	}

	#endregion

	#region Probability Mass

	/// <summary>Calculates the probability mass.</summary>
	[Pure]
	public T ProbabilityMass<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x == TInteger.NegativeOne)
			return Q;

		if (x == TInteger.One)
			return P;

		return T.Zero;
	}

	/// <summary>Calculates the logarithmic probability mass.</summary>
	[Pure]
	public T LogProbabilityMass<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x == TInteger.NegativeOne)
			return _logQ;

		if (x == TInteger.One)
			return _logP;

		return T.NegativeInfinity;
	}

	#endregion

	#region Cumulative Distribution

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public T CumulativeDistribution<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < TInteger.NegativeOne)
			return T.Zero;

		return x < TInteger.One ? Q : T.One;
	}

	/// <summary>Calculates the logarithmic cumulative distribution function.</summary>
	[Pure]
	public T LogCumulativeDistribution<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < TInteger.NegativeOne)
			return T.NegativeInfinity;

		return x < TInteger.One ? _logQ : T.Zero;
	}

	#endregion

	#region Quantiles

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public TInteger Quantile<TInteger>(T probability) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		MathArgumentException.ThrowIfNotProbability(probability);

		if (IsDegenerate || T.IsZero(probability))
			return Minimum<TInteger>();

		if (probability == T.One)
			return Maximum<TInteger>();

		return probability <= Q
			? TInteger.NegativeOne
			: TInteger.One;
	}

	#endregion

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public T SurvivalFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < TInteger.NegativeOne)
			return T.One;

		return x < TInteger.One ? P : T.Zero;
	}

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public T LogSurvivalFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < TInteger.NegativeOne)
			return T.Zero;

		return x < TInteger.One ? _logP : T.NegativeInfinity;
	}

	/// <summary>Calculates the discrete hazard function.</summary>
	[Pure]
	public T HazardFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < Minimum<TInteger>() || x > Maximum<TInteger>())
			return T.NaN;

		if (x == TInteger.NegativeOne)
			return Q;

		if (x == TInteger.One)
			return T.One;

		return T.Zero;
	}

	/// <summary>Calculates the logarithmic discrete hazard function.</summary>
	[Pure]
	public T LogHazardFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < Minimum<TInteger>() || x > Maximum<TInteger>())
			return T.NaN;

		if (x == TInteger.NegativeOne)
			return _logQ;

		if (x == TInteger.One)
			return T.Zero;

		return T.NegativeInfinity;
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public T CumulativeHazardFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> -LogSurvivalFunction(x);

	/// <summary>Calculates the logarithmic cumulative hazard function.</summary>
	[Pure]
	public T LogCumulativeHazardFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> T.Log(CumulativeHazardFunction(x));

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);
		return (order & 1) == 0 ? T.One : Mean;
	}

	/// <summary>Calculates a raw moment in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<T> LogRawMoment(int order) 
		=> SignedLog<T>.FromValue(RawMoment(order));

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Variance,
			_ => LogCentralMoment(order).ToValue()
		};
	}

	/// <summary>Calculates a central moment in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<T> LogCentralMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return SignedLog<T>.One;

		if (order == 1 || IsDegenerate)
			return SignedLog<T>.Zero;

		if (IsSymmetric)
		{
			return (order & 1) == 0
				? SignedLog<T>.One
				: SignedLog<T>.Zero;
		}

		var exponent = T.CreateChecked(order - 1);

		var positive = new SignedLog<T>(T.One, exponent * _logQ);
		var negative = new SignedLog<T>((order & 1) == 0 ? T.One : -T.One, exponent * _logP);
		var logScale = T.FusedMultiplyAdd(T.CreateChecked(order), Logs<T>.NaturalTwo, _logP + _logQ);

		return (positive + negative).Scale(logScale);
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> _bernoulli.StandardizedMoment(order);

	/// <summary>
	/// Calculates a standardized moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<T> LogStandardizedMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return SignedLog<T>.One;

		if (IsDegenerate)
			return SignedLog<T>.NaN;

		if (order == 1)
			return SignedLog<T>.Zero;

		if (order == 2)
			return SignedLog<T>.One;

		var logDeviation = Logs<T>.NaturalTwo + Fractions<T>.Half * (_logP + _logQ);

		return LogCentralMoment(order).Scale(-T.CreateChecked(order) * logDeviation);
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Variance,
			_ => T.ScaleB(_bernoulli.Cumulant(order), order)
		};
	}

	/// <summary>Calculates a cumulant in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<T> LogCumulant(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		if (order == 1)
			return SignedLog<T>.FromValue(Mean);

		if (IsDegenerate)
			return SignedLog<T>.Zero;

		if (order == 2)
			return new SignedLog<T>(T.One, Numbers<T>.Two * Logs<T>.NaturalTwo + _logP + _logQ);
		
		return SignedLog<T>.FromValue(_bernoulli.Cumulant(order)).Scale(T.CreateChecked(order) * Logs<T>.NaturalTwo);
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		if (IsDegenerate)
			return T.NaN;

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			3 => Skewness,
			4 => ExcessKurtosis,
			_ => MomentMath.CumulantFromCentralMoments<T>(StandardizedMoment, order)
		};
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (T.IsZero(t))
			return T.Zero;

		if (T.IsZero(P))
			return -t;

		if (P == T.One)
			return t;

		if (T.IsInfinity(t))
			return T.PositiveInfinity;

		if (T.Abs(t) > Constants.MgfThreshold) 
			return LogMath.LogAddExp(_logP + t, _logQ - t);
		
		var delta = T.FusedMultiplyAdd(P, T.ExpM1(t), Q * T.ExpM1(-t));
		return T.LogP1(delta);

	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public T CumulantGeneratingFunction(T t)
		=> LogMomentGeneratingFunction(t);

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public T LaplaceTransform(T s)
		=> T.Exp(LogLaplaceTransform(s));

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public T LogLaplaceTransform(T s)
		=> LogMomentGeneratingFunction(-s);

	#endregion

	private static class Constants
	{
		public static readonly T MgfThreshold = T.One / Numbers<T>.Eight;
	}
}