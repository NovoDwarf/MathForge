using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators;

public sealed class BlaBla : Random64
{
	private const ulong Constant0 = 0x6170786593810fab;
	private const ulong Constant1 = 0x3320646ec7398aee;
	private const ulong Constant2 = 0x79622d3217318274;
	private const ulong Constant3 = 0x6b206574babadada;
	private const ulong Constant4 = 0x2AE36E593E46AD5F;
	private const ulong Constant5 = 0xB68F143029225FC9;
	private const ulong Constant6 = 0x8DA1E08468303AA6;
	private const ulong Constant7 = 0xA48A209ACD50A4A7;
	private const ulong Constant8 = 0x7FDC12F23F90778C;
	
	private const int BlockSize = 16;
	private const int KeySize = 4;
	private const int DefaultRounds = 10;

	private readonly ulong[] _key;
	private readonly ulong[] _buffer;
	private readonly int _rounds;

	public BlaBla() : this(RandomSeed.Create64()) { }

	public BlaBla(UInt128 counter, int rounds = DefaultRounds) : this(RandomSeed.Create64(), counter, rounds) { }

	public BlaBla(ulong seed, UInt128 counter = default, int rounds = DefaultRounds) : this(CreateKey(seed), counter, rounds) { }

	public BlaBla(ReadOnlySpan<ulong> key, UInt128 counter = default, int rounds = DefaultRounds)
	{
		MathGuard.ThrowIfNegativeOrZero(rounds);
		MathGuard.ThrowIfNotEquals(key.Length, KeySize);
		
		_buffer = new ulong[BlockSize];
		_key = key.ToArray();

		_counter = counter;
		_rounds = rounds;
	}
	
	private UInt128 _counter;
	private int _bufferOffset = BlockSize;

	public override ulong NextUInt64()
	{
		if (_bufferOffset < _buffer.Length)
			return _buffer[_bufferOffset++];
		
		GenerateBlock();

		_counter = unchecked(_counter + 1);
		_bufferOffset = 0;

		return _buffer[_bufferOffset++];
	}

	private void GenerateBlock()
	{
		_buffer[0] = Constant0;
		_buffer[1] = Constant1;
		_buffer[2] = Constant2;
		_buffer[3] = Constant3;
		
		_buffer[4] = _key[0];
		_buffer[5] = _key[1];
		_buffer[6] = _key[2];
		_buffer[7] = _key[3];
		
		_buffer[8] = Constant4;
		_buffer[9] = Constant5;
		_buffer[10] = Constant6;
		_buffer[11] =  Constant7;
		_buffer[12] =  Constant8;
		
		var counter = unchecked(_counter + 1);

		_buffer[13] = unchecked((ulong)counter);
		_buffer[14] = (ulong)(counter >> 64);
		_buffer[15] = 0;
		
		Span<ulong> state = stackalloc ulong[BlockSize];
		
		_buffer.AsSpan().CopyTo(state);
		
		for (var index = 0; index < _rounds; index++)
		{
			ColumnRound(state);
			DiagonalRound(state);
		}

		for (var index = 0; index < _buffer.Length; index++)
		{
			_buffer[index] = unchecked(_buffer[index] + state[index]);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void Mix(ref ulong a, ref ulong b, ref ulong c, ref ulong d)
	{
		unchecked
		{
			a += b;
			d = BitOperations.RotateRight(d ^ a, 32);

			c += d;
			b = BitOperations.RotateRight(b ^ c, 24);

			a += b;
			d = BitOperations.RotateRight(d ^ a, 16);

			c += d;
			b = BitOperations.RotateRight(b ^ c, 63);
		}
	}
	
	private static void ColumnRound(Span<ulong> state)
	{
		Mix(ref state[0], ref state[4], ref state[8], ref state[12]);
		Mix(ref state[1], ref state[5], ref state[9], ref state[13]);
		Mix(ref state[2], ref state[6], ref state[10], ref state[14]);
		Mix(ref state[3], ref state[7], ref state[11], ref state[15]);
	}

	private static void DiagonalRound(Span<ulong> state)
	{
		Mix(ref state[0], ref state[5], ref state[10], ref state[15]);
		Mix(ref state[1], ref state[6], ref state[11], ref state[12]);
		Mix(ref state[2], ref state[7], ref state[8], ref state[13]);
		Mix(ref state[3], ref state[4], ref state[9], ref state[14]);
	}
	
	private static ulong[] CreateKey(ulong seed)
	{
		var random = new SplitMix64(seed);
		var key = new ulong[KeySize];

		for (var index = 0; index < key.Length; index++)
			key[index] = random.NextUInt64();

		return key;
	}
}