using System.Numerics;

namespace MathForge.Random.Abstractions;

public interface IRandom
{
	public ulong NextUInt64();

	public uint NextUInt32();

	public ushort NextUInt16();
	
	public int Next();

	public int Next(int max);

	public int Next(int min, int max);

	public void NextBytes(Span<byte> buffer);

	public double NextDouble();

	public double NextDouble(double min, double max);

	public float NextSingle();

	public bool NextBoolean();
	
	/// <summary>
	/// Returns a value in the half-open interval [0, 1).
	/// </summary>
	public T NextFloatingPoint<T>() where T : IFloatingPointIeee754<T>;
}

