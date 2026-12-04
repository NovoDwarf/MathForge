using System.Buffers.Binary;
using System.Security.Cryptography;

namespace MathForge.Random;

public static class RandomSeed
{
	public static ulong Create()
	{
		Span<byte> buffer = stackalloc byte[sizeof(ulong)];

		RandomNumberGenerator.Fill(buffer);

		return BinaryPrimitives.ReadUInt64LittleEndian(buffer);
	}
}