using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerical.Functions.Special.Beta;
using MathForge.Numerical.Functions.Special.Gamma;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.Stability;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Functions.Beta;

/// <summary>
/// Provides numerical functions for the beta distribution.
/// </summary>
public sealed class BetaFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	private readonly T _logBeta;

	public BetaFunctions(T alpha, T beta)
	{
		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(alpha);

		MathArgumentException.ThrowIfNotFinite(beta);
		MathArgumentException.ThrowIfNegativeOrZero(beta);

		Alpha = alpha;
		Beta = beta;

		_logBeta = LogBetaFunction.Calculate(alpha, beta);

		if (!T.IsFinite(_logBeta))
			throw new ArithmeticException("Failed to evaluate the logarithmic beta function.");

		Mean = RatioMath.FractionOfSum(alpha, beta);
		ComplementaryMean = RatioMath.FractionOfSum(beta, alpha);
		InverseConcentration = RatioMath.ReciprocalSum(alpha, beta, T.One);
		StandardDeviation = T.Sqrt(Mean) * T.Sqrt(ComplementaryMean) * T.Sqrt(InverseConcentration);
		Moments = CalculateMoments();
	}

	public T Alpha { get; }

	public T Beta { get; }

	public T Mean { get; }

	public T ComplementaryMean { get; }

	public T InverseConcentration { get; }

	public T StandardDeviation { get; }

	public UnivariateMoments<T> Moments { get; }

	public bool IsUniform => Alpha == T.One && Beta == T.One;

	public bool IsSymmetric => Alpha == Beta;

	public T InteriorMode => Alpha > T.One && Beta > T.One
		? RatioMath.FractionOfSum(Alpha - T.One, Beta - T.One)
		: T.NaN;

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

	#region Probability Functions

	[Pure]
	public T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x < T.Zero || x > T.One)
			return T.NegativeInfinity;

		if (x == T.Zero)
			return LogBoundaryDensity(Alpha, Beta);

		if (x == T.One)
			return LogBoundaryDensity(Beta, Alpha);

		if (IsUniform)
			return T.Zero;

		return (Alpha - T.One) * T.Log(x) + (Beta - T.One) * T.LogP1(-x) - _logBeta;
	}

	[Pure]
	public T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.Zero;

		if (x >= T.One)
			return T.One;

		return IsUniform ? x : RegularizedIncompleteBetaFunction.Calculate(x, Alpha, Beta);
	}

	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.NegativeInfinity;

		if (x >= T.One)
			return T.Zero;

		return IsUniform ? T.Log(x) : RegularizedIncompleteBetaFunction.LogCalculate(x, Alpha, Beta);
	}

	[Pure]
	public T Quantile(T p)
	{
		MathArgumentException.ThrowIfNotProbability(p);

		if (p == T.Zero || p == T.One || IsUniform)
			return p;

		if (IsSymmetric && p == Fractions<T>.Half)
			return Fractions<T>.Half;

		if (p <= Fractions<T>.Half)
		{
			var target = T.Log(p);
			return Bisection.LowerBoundRepresentable(x => LogCumulativeDistribution(x) >= target, T.Zero, T.One);
		}

		var logSurvival = T.LogP1(-p);

		return Bisection.LowerBoundRepresentable(x => LogSurvivalFunction(x) <= logSurvival, T.Zero, T.One);
	}

	#endregion

	#region Reliability

	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.One;

		if (x >= T.One)
			return T.Zero;

		return IsUniform ? T.One - x : RegularizedIncompleteBetaFunction.Complement(x, Alpha, Beta);
	}

	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.Zero;

		if (x >= T.One)
			return T.NegativeInfinity;

		return IsUniform ? T.LogP1(-x) : RegularizedIncompleteBetaFunction.LogComplement(x, Alpha, Beta);
	}

	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || x > T.One)
			return T.NaN;

		if (x < T.Zero)
			return T.NegativeInfinity;

		if (x == T.One)
			return T.PositiveInfinity;

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	#region Moments

	[Pure]
	public T RawMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return Mean;
		}

		var result = Mean;

		for (var i = 1; i < order; i++)
		{
			result *= RatioMath.FractionOfSum(Alpha + T.CreateChecked(i), Beta);

			if (result == T.Zero)
				break;
		}

		return result;
	}

	[Pure]
	public T LogRawMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		return T.Min(T.Zero, LogBetaRatioFunction.Calculate(Alpha, Beta, T.CreateChecked(order)));
	}

	[Pure]
	public T CentralMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Moments.Variance,
			_ => MomentMath.CentralMoment(StandardizedMoment(order), StandardDeviation, order)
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
			case 2: return T.One;
			case 3: return Moments.Skewness;
			case 4: return Moments.Kurtosis;
		}

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		var previous = Moments.Skewness;
		var current = Moments.Kurtosis;
		
		var f = InverseConcentration;
		var asymmetry = (ComplementaryMean - Mean) / StandardDeviation;
		var coefficient = IsSymmetric ? T.Zero : f * asymmetry;

		for (long n = 5; n <= order; n++)
		{
			var value = T.CreateChecked(n);
			var k = value - T.One;

			var denominator = T.FusedMultiplyAdd(value - Numbers<T>.Two, f, T.One);
			var next = k / denominator * T.FusedMultiplyAdd(coefficient, current, previous);
			
			previous = current;
			current = next;
		}

		return current;
	}

	private UnivariateMoments<T> CalculateMoments()
	{
		var p = Mean;
		var q = ComplementaryMean;
		var f = InverseConcentration;

		var pq = p * q;
		var difference = q - p;

		var variance = pq * f;
		var correction = T.One + f;

		var skewness = Numbers<T>.Two * difference * T.Sqrt(f) / (correction * T.Sqrt(p) * T.Sqrt(q));
		var excessKurtosis = Numbers<T>.Six * f * T.FusedMultiplyAdd(difference, difference, -pq * correction)
		                     / (pq * correction * T.FusedMultiplyAdd(Numbers<T>.Two, f, T.One));

		return new UnivariateMoments<T>(p, variance, skewness, excessKurtosis);
	}

	#endregion

	#region Numerical Functions

	[Pure]
	private static T LogBoundaryDensity(T shape, T oppositeShape)
	{
		if (shape < T.One)
			return T.PositiveInfinity;

		if (shape > T.One)
			return T.NegativeInfinity;

		return T.Log(oppositeShape);
	}

	#endregion
}