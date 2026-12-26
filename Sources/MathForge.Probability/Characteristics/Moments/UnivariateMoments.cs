using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Characteristics.Moments;

/// <summary>Stores the mean, variance, skewness and excess kurtosis of a scalar law.</summary>
public static class UnivariateMoments
{
	/// <summary>Returns the moments of a variable concentrated at zero.</summary>
	public static UnivariateMoments<double> Zero => UnivariateMoments<double>.Zero;

	/// <summary>Returns the moments of a constant random variable equal to one.</summary>
	public static UnivariateMoments<double> MeanOne => UnivariateMoments<double>.MeanOne;

	/// <summary>Returns a set of moments with every component set to NaN.</summary>
	public static UnivariateMoments<double> Undefined => UnivariateMoments<double>.Undefined;

	/// <summary>Constructs the moment summary from the supplied statistics.</summary>
	/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
	public static UnivariateMoments<T> Create<T>(T mean, T variance, T skewness, T excessKurtosis) where T : IFloatingPointIeee754<T> 
		=> new(mean, variance, skewness, excessKurtosis);

	/// <summary>Constructs moments for a constant value, with zero variance and undefined standardized shape.</summary>
	/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
	public static UnivariateMoments<T> Degenerate<T>(T value) where T : IFloatingPointIeee754<T> 
		=> UnivariateMoments<T>.Degenerate(value);
}

/// <summary>Stores the mean, variance, skewness and excess kurtosis of a scalar law.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
/// <param name="Mean">Expected value.</param>
/// <param name="Variance">Expected squared deviation from the mean.</param>
/// <param name="Skewness">Third standardized moment.</param>
/// <param name="ExcessKurtosis">Fourth standardized moment minus three.</param>
public readonly record struct UnivariateMoments<T>(T Mean, T Variance, T Skewness, T ExcessKurtosis) : IUnivariateMoments<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Returns the square root of the variance.</summary>
	public T StandardDeviation => T.Sqrt(Variance);

	/// <summary>Gets the fourth standardized moment.</summary>
	public T Kurtosis => ExcessKurtosis + Numbers<T>.Three;

	/// <summary>Returns the moments of a variable concentrated at zero.</summary>
	public static UnivariateMoments<T> Zero => Degenerate(T.Zero);

	/// <summary>Returns the moments of a constant random variable equal to one.</summary>
	public static UnivariateMoments<T> MeanOne => Degenerate(T.One);

	/// <summary>Returns a set of moments with every component set to NaN.</summary>
	public static UnivariateMoments<T> Undefined => new(T.NaN, T.NaN, T.NaN, T.NaN);

	/// <summary>Constructs moments for a constant value, with zero variance and undefined standardized shape.</summary>
	public static UnivariateMoments<T> Degenerate(T value)
	{
		MathGuard.ThrowIfNotFinite(value);
		return new UnivariateMoments<T>(value, T.Zero, T.NaN, T.NaN);
	}
	
	/// <summary>Converts the representation to the requested numeric type.</summary>
	/// <typeparam name="TTarget">Destination numeric representation.</typeparam>
	public UnivariateMoments<TTarget> ConvertTo<TTarget>() where TTarget : IFloatingPointIeee754<TTarget>
	{
		return new UnivariateMoments<TTarget>(
			TTarget.CreateSaturating(Mean),
			TTarget.CreateSaturating(Variance),
			TTarget.CreateSaturating(Skewness),
			TTarget.CreateSaturating(ExcessKurtosis));
	}
}

