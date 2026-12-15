using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Argus;

/// <summary>Represents the ARGUS law on a bounded interval.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class ArgusDistribution<T> : ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	IIntervalSupport<T>,
	IMode<T>,
	IHazardFunction<T>
	where T : IFloatingPointIeee754<T>
{
	private readonly ArgusFunctions _functions;
	
	/// <summary>Initializes the default parameters.</summary>
	public ArgusDistribution() : this(T.One, T.One) { }

	/// <summary>Initializes the ARGUS law on a bounded interval.</summary>
	public ArgusDistribution(T chi) : this(chi, T.One) { }

	/// <summary>Initializes the ARGUS law on a bounded interval.</summary>
	public ArgusDistribution(T chi, T scale)
	{
		MathArgumentException.ThrowIfNotFinite(chi);
		MathArgumentException.ThrowIfNegative(chi);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		Chi = chi;
		Scale = scale;

		_functions = new ArgusFunctions(double.CreateChecked(chi), double.CreateChecked(scale));

		Moments = _functions.CalculateMoments().ConvertTo<T>();
		StandardDeviation = T.CreateSaturating(_functions.StandardDeviation);
		Mode = T.CreateSaturating(_functions.Mode);
		Support = Interval.Closed(T.Zero, scale);
		ModalSet = new SingletonModalSet<T>(Mode);
	}
	
	/// <summary>The ARGUS shape parameter.</summary>
	public T Chi { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }
	
	/// <summary>Whether the shape corresponds to the limiting law.</summary>
	public bool IsLimit => Chi == T.Zero;

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper support bound.</summary>
	public T Maximum => Scale;

	/// <summary>The interval of possible values.</summary>
	public Interval<T> Support { get; }

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <summary>The second central moment.</summary>
	public T Variance => Moments.Variance;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The third standardized moment.</summary>
	public T Skewness => Moments.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => Moments.Kurtosis;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
		=> T.CreateSaturating(_functions.ProbabilityDensity(double.CreateChecked(x)));

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> T.CreateSaturating(_functions.LogProbabilityDensity(double.CreateChecked(x)));

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> T.CreateSaturating(_functions.CumulativeDistribution(double.CreateChecked(x)));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
		=> T.CreateSaturating(_functions.LogCumulativeDistribution(double.CreateChecked(x)));

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
	{
		ValidateProbability(p);

		return T.CreateSaturating(_functions.Quantile(double.CreateChecked(p)));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.CreateSaturating(_functions.SurvivalFunction(double.CreateChecked(x)));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> T.CreateSaturating(_functions.LogSurvivalFunction(double.CreateChecked(x)));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.CreateSaturating(_functions.HazardFunction(double.CreateChecked(x)));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> T.CreateSaturating(_functions.LogHazardFunction(double.CreateChecked(x)));

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> T.CreateSaturating(_functions.RawMoment(order));

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> T.CreateSaturating(_functions.CentralMoment(order));

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> T.CreateSaturating(_functions.StandardizedMoment(order));

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Argus Distribution [Chi = {Chi}, Scale = {Scale}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is ArgusDistribution<T> other && Chi.Equals(other.Chi) && Scale.Equals(other.Scale);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(ArgusDistribution<T>), Chi, Scale);

	#endregion
}
