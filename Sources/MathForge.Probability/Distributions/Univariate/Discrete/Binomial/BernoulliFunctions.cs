using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Evaluates probability functions for the outcome of one trial encoded as zero or one.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
public sealed partial class BernoulliFunctions<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	private static readonly T Two = Numbers<T>.Two;
	private static readonly T Six = Numbers<T>.Six;
	
	private readonly T _logP;
	private readonly T _logQ;
	private readonly T _logVariance;
	private readonly T _logStandardDeviation;
	
	/// <summary>Initializes the bernoulli functions.</summary>
	public BernoulliFunctions(T probability)
	{
		MathGuard.ThrowIfNotProbability(probability);

		P = probability;
		Q = T.One - probability;

		_logP = T.Log(P);
		_logQ = T.LogP1(-P);

		_logVariance = _logP + _logQ;
		_logStandardDeviation = Half * _logVariance;

		StandardDeviation = T.Sqrt(P) * T.Sqrt(Q);

		Moments = CalculateMoments();
	}
	
	/// <summary>The probability parameter.</summary>
	public T Probability => P;

	/// <summary>The success probability.</summary>
	public T P { get; }

	/// <summary>The complementary probability.</summary>
	public T Q { get; }
	
	#region Classification

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate =>
		NumericUtils.AreEqual(P, T.Zero) || NumericUtils.AreEqual(P, T.One);

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => NumericUtils.AreEqual(P, Half);

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public int Minimum => NumericUtils.AreEqual(P, T.One) ? 1 : 0;

	/// <summary>The upper support bound.</summary>
	public int Maximum => NumericUtils.AreEqual(P, T.Zero) ? 0 : 1;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => P;

	/// <summary>The 0.5 quantile.</summary>
	public int Median => NumericUtils.GreaterThan(P, Half) ? 1 : 0;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The Shannon entropy.</summary>
	public T ShannonEntropy => CalculateShannonEntropy();

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion
}
