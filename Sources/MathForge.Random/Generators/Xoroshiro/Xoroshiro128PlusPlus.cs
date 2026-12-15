using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Xoroshiro;

public sealed class Xoroshiro128PlusPlus : Random64
{
	private ulong _s0;
	private ulong _s1;

	public Xoroshiro128PlusPlus() : this(RandomSeed.Create64()) { }
	
	public Xoroshiro128PlusPlus(ulong seed)
	{
		var random = new SplitMix64(seed);

		_s0 = random.NextUInt64();
		_s1 = random.NextUInt64();
	}

	public Xoroshiro128PlusPlus(ulong s0, ulong s1)
	{
		MathArgumentException.ThrowIfZero(s0 | s1, message: "Random state must not be all zero.");
		
		_s0 = s0;
		_s1 = s1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var s0 = _s0;
			var s1 = _s1;

			var result = BitOperations.RotateLeft(s0 + s1, 17) + s0;

			s1 ^= s0;

			_s0 = BitOperations.RotateLeft(s0, 49) ^ s1 ^ (s1 << 21);
			_s1 = BitOperations.RotateLeft(s1, 28);

			return result;
		}
	}

	public void Jump()
	{
		JumpCore(0x2BD7A6A6E99C2DDCUL, 0x0992CCAF6A6FCA05UL);
	}

	public void LongJump()
	{
		JumpCore(0x360FD5F2CF8D5D99UL, 0x9C6E6877736C46E3UL);
	}

	private void JumpCore(ulong jump0, ulong jump1)
	{
		Span<ulong> jumps = [jump0, jump1];

		ulong s0 = 0;
		ulong s1 = 0;

		foreach (var jump in jumps)
		{
			for (var bit = 0; bit < Bits.Bits64; bit++)
			{
				if ((jump & (1UL << bit)) != 0)
				{
					s0 ^= _s0;
					s1 ^= _s1;
				}

				NextUInt64();
			}
		}

		_s0 = s0;
		_s1 = s1;
	}
}