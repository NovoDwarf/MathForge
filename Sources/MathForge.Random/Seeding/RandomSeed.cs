using System.Buffers.Binary;
using System.Security.Cryptography;

namespace MathForge.Random.Seeding;

public static class RandomSeed
{
	public static uint Create32()
	{
		Span<byte> buffer = stackalloc byte[sizeof(uint)];

		RandomNumberGenerator.Fill(buffer);

		return BinaryPrimitives.ReadUInt32LittleEndian(buffer);
	}
	
	public static ulong Create64()
	{
		Span<byte> buffer = stackalloc byte[sizeof(ulong)];

		RandomNumberGenerator.Fill(buffer);

		return BinaryPrimitives.ReadUInt64LittleEndian(buffer);
	}
}