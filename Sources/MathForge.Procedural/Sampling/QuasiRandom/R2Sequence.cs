using System.Numerics;

namespace MathForge.Sampling.QuasiRandom;

public sealed class R2Sequence<T> : ISequence<(T X, T Y)> where T : IFloatingPointIeee754<T>
{
	private static readonly T G = T.CreateChecked(1.324717957244746);

	private static readonly T AlphaX = T.One / G;
	private static readonly T AlphaY = T.One / (G * G);
	
	public R2Sequence(T seedX, T seedY)
	{
		SeedX = seedX;
		SeedY = seedY;
	}

	public T SeedX { get; }
	public T SeedY { get; }
	
	public (T X, T Y) Sample(ulong index)
	{
		var n = T.CreateChecked(index);

		return (Frac(SeedX + AlphaX * n), Frac(SeedY + AlphaY * n));
	}

	private static T Frac(T value)
	{
		return value - T.Floor(value);
	}
}