using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Characteristics.Moments;

public readonly record struct UnivariateMoments<T>(T Mean, T Variance, T Skewness, T ExcessKurtosis) : IUnivariateMoments<T>
	where T : IFloatingPointIeee754<T>
{
	public T StandardDeviation => T.Sqrt(Variance);

	public T Kurtosis => ExcessKurtosis + Numbers<T>.Three;

	public static UnivariateMoments<T> Zero => Degenerate(T.Zero);

	public static UnivariateMoments<T> MeanOne => Degenerate(T.One);

	public static UnivariateMoments<T> Undefined => new(T.NaN, T.NaN, T.NaN, T.NaN);

	public static UnivariateMoments<T> Degenerate(T value)
	{
		MathArgumentException.ThrowIfNotFinite(value);
		return new UnivariateMoments<T>(value, T.Zero, T.NaN, T.NaN);
	}
	
	public UnivariateMoments<TTarget> ConvertTo<TTarget>() where TTarget : IFloatingPointIeee754<TTarget>
	{
		return new UnivariateMoments<TTarget>(
			TTarget.CreateSaturating(Mean),
			TTarget.CreateSaturating(Variance),
			TTarget.CreateSaturating(Skewness),
			TTarget.CreateSaturating(ExcessKurtosis));
	}
}

public static class UnivariateMoments
{
	public static UnivariateMoments<double> Zero => UnivariateMoments<double>.Zero;

	public static UnivariateMoments<double> MeanOne => UnivariateMoments<double>.MeanOne;

	public static UnivariateMoments<double> Undefined => UnivariateMoments<double>.Undefined;

	public static UnivariateMoments<T> Create<T>(T mean, T variance, T skewness, T excessKurtosis) where T : IFloatingPointIeee754<T>
	{
		return new UnivariateMoments<T>(mean, variance, skewness, excessKurtosis);
	}

	public static UnivariateMoments<T> Degenerate<T>(T value) where T : IFloatingPointIeee754<T>
	{
		return UnivariateMoments<T>.Degenerate(value);
	}
}