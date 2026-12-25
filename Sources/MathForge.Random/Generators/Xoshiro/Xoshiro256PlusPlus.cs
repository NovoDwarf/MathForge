using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Xoshiro;

public sealed class Xoshiro256PlusPlus : Random64, IJumpableRandom
{
	private ulong _s0;
	private ulong _s1;
	private ulong _s2;
	private ulong _s3;

	public Xoshiro256PlusPlus() : this(RandomSeed.Create64()) { }
	
	public Xoshiro256PlusPlus(ulong seed)
	{
		var random = new SplitMix64(seed);

		_s0 = random.NextUInt64();
		_s1 = random.NextUInt64();
		_s2 = random.NextUInt64();
		_s3 = random.NextUInt64();
	}

	public Xoshiro256PlusPlus(ulong s0, ulong s1, ulong s2, ulong s3)
	{
		if ((s0 | s1 | s2 | s3) == 0)
			throw new ArgumentException("Random state must not be all zero.");

		_s0 = s0;
		_s1 = s1;
		_s2 = s2;
		_s3 = s3;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var result = BitOperations.RotateLeft(_s0 + _s3, 23) + _s0;
			var t = _s1 << 17;

			_s2 ^= _s0;
			_s3 ^= _s1;
			_s1 ^= _s2;
			_s0 ^= _s3;

			_s2 ^= t;
			_s3 = BitOperations.RotateLeft(_s3, 45);

			return result;
		}
	}

	public void Jump()
	{
		JumpCore([0x180EC6D33CFD0ABAUL, 0xD5A61266F0C9392CUL, 0xA9582618E03FC9AAUL, 0x39ABDC4529B1661CUL]);
	}

	public void LongJump()
	{
		JumpCore([0x76E15D3EFEFDCBBFUL, 0xC5004E441C522FB3UL, 0x77710069854EE241UL, 0x39109BB02ACBE635UL]);
	}

	private void JumpCore(ReadOnlySpan<ulong> jumps)
	{
		ulong s0 = 0;
		ulong s1 = 0;
		ulong s2 = 0;
		ulong s3 = 0;

		foreach (var jump in jumps)
		{
			for (var bit = 0; bit < Bits.Bits64; bit++)
			{
				if ((jump & (1UL << bit)) != 0)
				{
					s0 ^= _s0;
					s1 ^= _s1;
					s2 ^= _s2;
					s3 ^= _s3;
				}

				NextUInt64();
			}
		}

		_s0 = s0;
		_s1 = s1;
		_s2 = s2;
		_s3 = s3;
	}
}