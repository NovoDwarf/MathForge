using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Tables;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Categorical;

/// <summary>Represents a category index drawn according to the supplied weights.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class CategoricalDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMultipleModes<TInteger>,
	IBoundedSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IProbabilityGeneratingFunction<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IFactorialMoments<TReal>,
	ISupport<TInteger>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly CategoricalTable _table;
	private readonly UnivariateMoments<double> _moments;
	private readonly CategoricalSampler _sampler;
	private readonly IReadOnlyList<TInteger> _modes;
	
	/// <summary>Initializes the default parameters.</summary>
	public CategoricalDistribution() : this([Fractions<TReal>.Half, Fractions<TReal>.Half]) { }

	/// <summary>Initializes a category index drawn according to the supplied weights.</summary>
	public CategoricalDistribution(IEnumerable<TReal> weights)
	{
		ArgumentNullException.ThrowIfNull(weights);

		var values = weights
			.Select(static w => double.CreateChecked(w))
			.ToArray();

		_table = new CategoricalTable(values);
		_sampler = new CategoricalSampler(_table);

		_ = TInteger.CreateChecked(_table.Count - 1);

		Probabilities = Array.AsReadOnly([.. _table.Probabilities.ToArray().Select(static p => TReal.CreateSaturating(p))]);
		Minimum = TInteger.CreateChecked(_table.Minimum);
		Maximum = TInteger.CreateChecked(_table.Maximum);

		_moments = CategoricalFunctions.CalculateMoments(_table.Probabilities);
		_modes = Array.AsReadOnly(Array.ConvertAll(_table.GetModes(), static k => TInteger.CreateChecked(k)));
	}
	
	/// <summary>The probabilities associated with the components or trials.</summary>
	public IReadOnlyList<TReal> Probabilities { get; }

	/// <summary>The number of categories.</summary>
	public int CategoryCount => _table.Count;

	/// <summary>The number of categories with positive weight.</summary>
	public int ActiveCategoryCount => _table.ActiveCategoryCount;
	
	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => ActiveCategoryCount == 1;

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum { get; }

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum { get; }

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum && value <= Maximum && _table.ProbabilityMass(int.CreateChecked(value)) > 0.0;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => TReal.CreateSaturating(_moments.Mean);

	/// <summary>The second central moment.</summary>
	public TReal Variance => TReal.CreateSaturating(_moments.Variance);

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_moments.Variance));

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => TReal.CreateSaturating(_moments.Skewness);

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => TReal.CreateSaturating(_moments.ExcessKurtosis);

	/// <summary>The locations of maximal probability mass.</summary>
	public IReadOnlyList<TInteger> Modes => _modes;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		return IsDegenerate ? Minimum : TInteger.CreateChecked(_sampler.Sample(random));
	}

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(_table.ProbabilityMass(int.CreateChecked(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(_table.LogProbabilityMass(int.CreateChecked(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return TReal.CreateSaturating(_table.CumulativeDistribution(int.CreateChecked(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(_table.LogCumulativeDistribution(int.CreateChecked(x)));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		return TInteger.CreateChecked(_table.Quantile(double.CreateChecked(p)));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.One;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(_table.SurvivalFunction(int.CreateChecked(x)));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(_table.LogSurvivalFunction(int.CreateChecked(x)));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NaN;

		return TReal.CreateSaturating(_table.HazardFunction(int.CreateChecked(x)));
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order)
		=> TReal.CreateSaturating(CategoricalFunctions.RawMoment(_table.Probabilities, order));

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public TReal CentralMoment(int order)
		=> TReal.CreateSaturating(CategoricalFunctions.CentralMoment(_table.Probabilities, _moments.Mean, order));

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public TReal FactorialMoment(int order)
		=> TReal.CreateSaturating(CategoricalFunctions.FactorialMoment(_table.Probabilities, order));

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
	{
		MathArgumentException.ThrowIfNotProbability(z);

		return TReal.CreateSaturating(CategoricalFunctions.ProbabilityGeneratingFunction(_table.Probabilities, double.CreateChecked(z)));
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Categorical Distribution [Categories = {CategoryCount}, Active = {ActiveCategoryCount}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is CategoricalDistribution<TInteger, TReal> other && _table.Probabilities.SequenceEqual(other._table.Probabilities);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
	{
		var hash = new HashCode();

		hash.Add(typeof(CategoricalDistribution<TInteger, TReal>));

		foreach (var probability in _table.Probabilities)
			hash.Add(probability);

		return hash.ToHashCode();
	}

	#endregion
}
