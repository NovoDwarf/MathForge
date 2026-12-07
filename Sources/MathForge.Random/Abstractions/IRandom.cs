using System.Numerics;

namespace MathForge.Random.Abstractions;

public interface IRandom
{
	public ulong NextUInt64();

	public uint NextUInt32();

	public int Next();

	public int Next(int max);

	public int Next(int min, int max);

	public void NextBytes(Span<byte> buffer);

	public double NextDouble();

	public double NextDouble(double min, double max);

	public float NextSingle();

	public bool NextBoolean();
	
	public T NextFloatingPoint<T>() where T : IFloatingPointIeee754<T>;
}

