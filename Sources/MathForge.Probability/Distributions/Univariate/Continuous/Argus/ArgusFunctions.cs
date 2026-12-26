using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Integration.Quadrature;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Argus;

/// <summary>Evaluates probability functions for the ARGUS law on a bounded interval.</summary>
public sealed partial class ArgusFunctions<T> where T : IFloatingPointIeee754<T>
{
	private const int IntegrationSteps = 2048;
	private const int QuantileIterations = 1100;

	private static readonly T MaximumExtent = T.CreateChecked(16);

	private readonly T _extent;
	private readonly T _ratio;
	private readonly T _normalization;
	private readonly T _logNormalization;
	private readonly T _logScale;
	private readonly T _logRatio;
	private readonly T _meanDeficit;
	private readonly T _deficitVariance;
	private readonly T _deficitDeviation;

	private readonly UnivariateMoments<T> _moments;

	/// <summary>Initializes the argus functions.</summary>
	public ArgusFunctions(T chi, T scale)
	{
		MathGuard.ThrowIfNotFinite(chi);
		MathGuard.ThrowIfNegative(chi);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		Chi = chi;
		Scale = scale;

		_extent = T.Min(chi, MaximumExtent);
		_ratio = NumericUtils.LessThanOrEqual(chi, MaximumExtent)
			? T.One
			: MaximumExtent / chi;

		_logScale = T.Log(scale);
		_logRatio = T.Log(_ratio);

		_normalization = Integrate(Weight, T.Zero, T.One);
		_logNormalization = T.Log(_normalization);

		_meanDeficit = Expectation(NormalizedDeficit);

		_deficitVariance = DeficitCentralMoment(2);
		_deficitDeviation = T.Sqrt(_deficitVariance);

		StandardDeviation = (Scale * _ratio) * _ratio * _deficitDeviation;

		_moments = CalculateMomentsCore();
	}

	/// <summary>The ARGUS shape parameter.</summary>
	public T Chi { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	#region Classification

	/// <summary>Whether the shape corresponds to the limiting law.</summary>
	public bool IsLimit => NumericUtils.AreEqual(Chi, T.Zero);

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper support bound.</summary>
	public T Maximum => Scale;

	#endregion

	#region Characteristics

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode
	{
		get
		{
			T u2;

			if (NumericUtils.LessThanOrEqual(Chi, T.One))
			{
				var a = Chi * Chi;

				u2 = Numbers<T>.Two / (a + Numbers<T>.Two + T.Sqrt(a * a + Numbers<T>.Four));
			}
			else
			{
				var inverse = T.One / Chi;
				var b = inverse * inverse;

				u2 = Numbers<T>.Two * b / (T.One + Numbers<T>.Two * b + T.Sqrt(T.One + Numbers<T>.Four * b * b));
			}

			return Scale * T.Sqrt(T.One - u2);
		}
	}

	#endregion

	#region Transformations

	private T TransformToU(T x)
	{
		var y = x / Scale;
		return T.Sqrt(((Scale - x) / Scale) * (T.One + y));
	}

	private T TransformToT(T x)
		=> TransformToU(x) / _ratio;

	private T TransformFromT(T t)
		=> Scale * NormalizedValue(t);

	#endregion

	#region Numerical Helpers

	private T Expectation(Func<T, T> function)
		=> Integrate(t => function(t) * Weight(t), T.Zero, T.One) / _normalization;

	private T NormalizedValue(T t)
	{
		var u = _ratio * t;
		return T.Sqrt(T.Max(T.Zero, (T.One - u) * (T.One + u)));
	}

	private T NormalizedDeficit(T t)
		=> t * t / (T.One + NormalizedValue(t));

	private T Weight(T t)
	{
		var z = _extent * t;
		return t * t * T.Exp(-Fractions<T>.Half * z * z);
	}

	private T LogSurvivalFromT(T t)
	{
		switch (t)
		{
			case var _ when NumericUtils.LessThanOrEqual(t, T.Zero): return T.NegativeInfinity;
			case var _ when NumericUtils.GreaterThanOrEqual(t, T.One): return T.Zero;
			default:
			{
				var integral = Integrate(v =>
				{
					var z = _extent * t * v;
					return v * v * T.Exp(-Fractions<T>.Half * z * z);

				}, T.Zero, T.One);

				return T.Min(T.Zero, Numbers<T>.Three * T.Log(t) + T.Log(integral) - _logNormalization);
			}
		}
	}

	private static T Integrate(Func<T, T> function, T minimum, T maximum)
		=> SimpsonIntegrator.Integrate(function, minimum, maximum, IntegrationSteps);

	#endregion
}
