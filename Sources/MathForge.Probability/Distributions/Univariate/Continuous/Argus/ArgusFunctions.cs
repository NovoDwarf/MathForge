using MathForge.Characteristics.Moments;
using MathForge.Numerical.Integration.Quadrature;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Argus;

/// <summary>Evaluates probability functions for the ARGUS law on a bounded interval.</summary>
public sealed partial class ArgusFunctions
{
	private const int IntegrationSteps = 2048;
	private const int QuantileIterations = 1100;
	
	private const double MaximumExtent = 16.0;
	
	private readonly double _extent;
	private readonly double _ratio;
	private readonly double _normalization;
	private readonly double _logNormalization;
	private readonly double _logScale;
	private readonly double _logRatio;
	private readonly double _meanDeficit;
	private readonly double _deficitVariance;
	private readonly double _deficitDeviation;
	
	private readonly UnivariateMoments<double> _moments;
	
	/// <summary>Initializes the argus functions.</summary>
	public ArgusFunctions(double chi, double scale)
	{
		MathArgumentException.ThrowIfNotFinite(chi);
		MathArgumentException.ThrowIfNegative(chi);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		Chi = chi;
		Scale = scale;

		_extent = Math.Min(chi, MaximumExtent);
		_ratio = chi <= MaximumExtent
			? 1.0
			: MaximumExtent / chi;

		_logScale = Math.Log(scale);
		_logRatio = Math.Log(_ratio);

		_normalization = Integrate(Weight, 0.0, 1.0);
		_logNormalization = Math.Log(_normalization);

		_meanDeficit = Expectation(NormalizedDeficit);

		_deficitVariance = DeficitCentralMoment(2);
		_deficitDeviation = Math.Sqrt(_deficitVariance);

		StandardDeviation = (Scale * _ratio) * _ratio * _deficitDeviation;

		_moments = CalculateMomentsCore();
	}

	#region Parameters

	/// <summary>The ARGUS shape parameter.</summary>
	public double Chi { get; }

	/// <summary>The scale parameter.</summary>
	public double Scale { get; }

	#endregion

	#region Classification

	/// <summary>Whether the shape corresponds to the limiting law.</summary>
	public bool IsLimit => Chi == 0.0;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public double Minimum => 0.0;

	/// <summary>The upper support bound.</summary>
	public double Maximum => Scale;

	#endregion

	#region Characteristics

	/// <summary>The square root of the variance.</summary>
	public double StandardDeviation { get; }

	/// <summary>A point at which the density or mass is maximal.</summary>
	public double Mode
	{
		get
		{
			double u2;

			if (Chi <= 1.0)
			{
				var a = Chi * Chi;

				u2 = 2.0 /
					(a + 2.0 + Math.Sqrt(a * a + 4.0));
			}
			else
			{
				var inverse = 1.0 / Chi;
				var b = inverse * inverse;

				u2 = 2.0 * b /
					(1.0 + 2.0 * b
					 + Math.Sqrt(1.0 + 4.0 * b * b));
			}

			return Scale * Math.Sqrt(1.0 - u2);
		}
	}

	#endregion

	#region Transformations

	private double TransformToU(double x)
	{
		var y = x / Scale;

		return Math.Sqrt(((Scale - x) / Scale) * (1.0 + y));
	}

	private double TransformToT(double x)
		=> TransformToU(x) / _ratio;

	private double TransformFromT(double t)
		=> Scale * NormalizedValue(t);

	#endregion

	#region Numerical Helpers

	private double Expectation(Func<double, double> function)
		=> Integrate(t => function(t) * Weight(t), 0.0, 1.0) / _normalization;

	private double NormalizedValue(double t)
	{
		var u = _ratio * t;
		return Math.Sqrt(Math.Max(0.0, (1.0 - u) * (1.0 + u)));
	}

	private double NormalizedDeficit(double t)
		=> t * t / (1.0 + NormalizedValue(t));

	private double Weight(double t)
	{
		var z = _extent * t;
		return t * t * Math.Exp(-0.5 * z * z);
	}

	private double LogSurvivalFromT(double t)
	{
		switch (t)
		{
			case <= 0.0: return double.NegativeInfinity;
			case >= 1.0: return 0.0;
			default:
			{
				var integral = Integrate(v =>
				{
					var z = _extent * t * v;
					return v * v * Math.Exp(-0.5 * z * z);

				}, 0.0, 1.0);

				return Math.Min(0.0, 3.0 * Math.Log(t) + Math.Log(integral) - _logNormalization);
			}
		}
	}

	private static double Integrate(Func<double, double> function, double minimum, double maximum)
		=> SimpsonIntegrator.Integrate(function, minimum, maximum, IntegrationSteps);

	#endregion
}
