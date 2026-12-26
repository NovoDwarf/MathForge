using System.Numerics;

namespace MathForge.Random.Abstractions;

/// <summary>Supplies pseudorandom words, bounded numbers, bits and byte sequences.</summary>
public interface IRandom
{
	/// <summary>Returns the next unsigned 64-bit value.</summary>
	public ulong NextUInt64();

	/// <summary>Returns the next unsigned 32-bit value.</summary>
	public uint NextUInt32();

	/// <summary>Returns the next unsigned 16-bit value.</summary>
	public ushort NextUInt16();
	
	/// <summary>Returns a nonnegative integer strictly below Int32.MaxValue.</summary>
	public int Next();

	/// <summary>Returns an integer in [0, max), or zero when max is zero.</summary>
	/// <param name="max">Exclusive upper bound, or the common value for a zero-width range.</param>
	public int Next(int max);

	/// <summary>Returns an integer in [min, max), or min when the bounds coincide.</summary>
	/// <param name="min">Inclusive lower bound.</param>
	/// <param name="max">Exclusive upper bound, or the common value for a zero-width range.</param>
	public int Next(int min, int max);

	/// <summary>Fills the supplied buffer with pseudorandom bytes.</summary>
	/// <param name="buffer">Destination to fill.</param>
	public void NextBytes(Span<byte> buffer);

	/// <summary>Returns a double-precision sample in [0, 1).</summary>
	public double NextDouble();

	/// <summary>Returns a double in [min, max), or min when the bounds coincide.</summary>
	/// <param name="min">Inclusive lower bound.</param>
	/// <param name="max">Exclusive upper bound, or the common value for a zero-width range.</param>
	public double NextDouble(double min, double max);

	/// <summary>Returns a single-precision sample in [0, 1).</summary>
	public float NextSingle();

	/// <summary>Returns a Boolean sample from the generator's random bits.</summary>
	public bool NextBoolean();
	
	/// <summary>
	/// Returns a value in the half-open interval [0, 1).
	/// </summary>
	public T NextFloatingPoint<T>() where T : IFloatingPointIeee754<T>;
}

