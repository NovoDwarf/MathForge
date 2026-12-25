using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Xoshiro;

public class Xoshiro512StarStar : Random64, IJumpableRandom
{
	private ulong _s0;
	private ulong _s1;
	private ulong _s2;
	private ulong _s3;
	private ulong _s4;
	private ulong _s5;
	private ulong _s6;
	private ulong _s7;

	public Xoshiro512StarStar() : this(RandomSeed.Create64()) { }
	
	public Xoshiro512StarStar(ulong seed)
	{
		var random = new SplitMix64(seed);

		_s0 = random.NextUInt64();
		_s1 = random.NextUInt64();
		_s2 = random.NextUInt64();
		_s3 = random.NextUInt64();
		_s4 = random.NextUInt64();
		_s5 = random.NextUInt64();
		_s6 = random.NextUInt64();
		_s7 = random.NextUInt64();
	}

	public Xoshiro512StarStar(ulong s0, ulong s1, ulong s2, ulong s3, ulong s4, ulong s5, ulong s6, ulong s7, ulong s8)
	{
		if ((s0 | s1 | s2 | s3 | s4 | s5 | s6 | s7 | s8) == 0)
			throw new ArgumentException("Random state must not be all zero.");

		_s0 = s0;
		_s1 = s1;
		_s2 = s2;
		_s3 = s3;
		_s4 = s4;
		_s5 = s5;
		_s6 = s6;
		_s7 = s7;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var result = BitOperations.RotateLeft(_s1 * 5, 7) * 9;
			var t = _s1 << 11;

			_s2 ^= _s0;
			_s5 ^= _s1;
			_s1 ^= _s2;
			_s7 ^= _s3;
			_s3 ^= _s4;
			_s4 ^= _s5;
			_s0 ^= _s6;
			_s6 ^= _s7;
			
			_s6 ^= t;
			_s7 = BitOperations.RotateLeft(_s7, 21);

			return result;
		}
	}

	public void Jump()
	{
		JumpCore([0x33ed89b6e7a353f9, 0x760083d7955323be, 0x2837f2fbb5f22fae, 0x4b8c5674d309511c, 0xb11ac47a7ba28c25, 0xf1be7667092bcc1c, 0x53851efdb6df0aaf, 0x1ebbc8b23eaf25db]);
	}

	public void LongJump()
	{
		JumpCore([0x11467fef8f921d28, 0xa2a819f2e79c8ea8, 0xa8299fc284b3959a, 0xb4d347340ca63ee1, 0x1cb0940bedbff6ce, 0xd956c5c4fa1f8e17, 0x915e38fd4eda93bc, 0x5b3ccdfa5d7daca5]);
	}

	private void JumpCore(ReadOnlySpan<ulong> jumps)
	{
		ulong s0 = 0;
		ulong s1 = 0;
		ulong s2 = 0;
		ulong s3 = 0;
		ulong s4 = 0;
		ulong s5 = 0;
		ulong s6 = 0;
		ulong s7 = 0;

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
					s4 ^= _s4;
					s5 ^= _s5;
					s6 ^= _s6;
					s7 ^= _s7;
				}

				NextUInt64();
			}
		}

		_s0 = s0;
		_s1 = s1;
		_s2 = s2;
		_s3 = s3;
		_s4 = s4;
		_s5 = s5;
		_s6 = s6;
		_s7 = s7;
	}
}