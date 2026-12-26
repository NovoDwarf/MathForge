using System.Numerics;

namespace MathForge.Sampling.QuasiRandom;

/// <summary>Generates a two-dimensional low-discrepancy sequence with an initial offset.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed class R2Sequence<T> : ISequence<(T X, T Y)> where T : IFloatingPointIeee754<T>
{
	private static readonly T G = T.CreateChecked(1.324717957244746);

	private static readonly T AlphaX = T.One / G;
	private static readonly T AlphaY = T.One / (G * G);
	
	/// <summary>Sets the initial offsets along both axes.</summary>
	public R2Sequence(T seedX, T seedY)
	{
		SeedX = seedX;
		SeedY = seedY;
	}

	/// <summary>Gets the initial horizontal sequence offset.</summary>
	public T SeedX { get; }
	/// <summary>Gets the initial vertical sequence offset.</summary>
	public T SeedY { get; }
	
	/// <summary>Returns the sequence element at the supplied index.</summary>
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