using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Rademacher;

/// <summary>
/// Provides probability, reliability and moment functions
/// for the generalized Rademacher distribution.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
public sealed partial class RademacherFunctions<T> where T : IFloatingPointIeee754<T>
{
	private readonly BernoulliFunctions<T> _bernoulli;
	
	private readonly T _logP;
	private readonly T _logQ;

	/// <summary>Initializes the distribution functions.</summary>
	public RademacherFunctions(T probability)
	{
		MathGuard.ThrowIfNotProbability(probability);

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

	/// <summary>Gets the probability of a positive outcome.</summary>
	public T P { get; }

	/// <summary>Gets the probability of a negative outcome.</summary>
	public T Q { get; }

	#region Classification

	/// <summary>Indicates whether the distribution is degenerate.</summary>
	public bool IsDegenerate => T.IsZero(P) || NumericUtils.AreEqual(P, T.One);

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => NumericUtils.AreEqual(P, Fractions<T>.Half);

	/// <summary>Indicates whether the distribution is standard Rademacher.</summary>
	public bool IsStandard => IsSymmetric;

	/// <summary>Indicates whether the distribution is uniform on its support.</summary>
	public bool IsUniform => IsDegenerate || IsSymmetric;

	#endregion

	#region Support

	/// <summary>Gets the smallest possible outcome.</summary>
	[Pure]
	public TInteger Minimum<TInteger>() where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> NumericUtils.AreEqual(P, T.One) ? TInteger.One : TInteger.NegativeOne;

	/// <summary>Gets the largest possible outcome.</summary>
	[Pure]
	public TInteger Maximum<TInteger>() where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> T.IsZero(P) ? TInteger.NegativeOne : TInteger.One;

	/// <summary>Determines whether an outcome belongs to the support.</summary>
	[Pure]
	public bool Contains<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> (x == TInteger.NegativeOne && NumericUtils.GreaterThan(Q, T.Zero)) || (x == TInteger.One && NumericUtils.GreaterThan(P, T.Zero));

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

	private static class Constants
	{
		public static readonly T MgfThreshold = T.One / Numbers<T>.Eight;
	}
}
