using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators;

/// <summary>
/// A BlaBla counter-based pseudo-random number generator with a 1024-bit block and a 256-bit key.
/// </summary>
/// <remarks>
/// Based on the BlaBla implementation provided by <see href="https://github.com/bashtage/randomgen/tree/main/randomgen/src/blabla">RandomGen</see>.
/// Uses an addition-rotation-XOR (ARX) construction inspired by ChaCha.
/// Each round consists of a column round and a diagonal round.
/// This implementation uses a 128-bit counter and 10 double rounds by default.
/// When initialized with a seed, the key is generated using
/// <see cref="SplitMix64"/>.
/// This implementation is intended for pseudo-random number generation
/// rather than cryptographic applications.
/// </remarks>
public sealed class BlaBla : Random64, ICounterBasedRandom<UInt128>
{
	[InlineArray(KeySize)]
	private struct KeyBuffer
	{
		private ulong _element0;
	}

	[InlineArray(ValuesPerBlock)]
	private struct BlockBuffer
	{
		private ulong _element0;
	}
	
	private const int ValuesPerBlock = 16;
	private const int KeySize = 4;
	private const int DefaultRounds = 10;

	private const int Rotation1 = 32;
	private const int Rotation2 = 24;
	private const int Rotation3 = 16;
	private const int Rotation4 = 63;

	private const ulong Constant0 = 0x6170786593810FABUL;
	private const ulong Constant1 = 0x3320646EC7398AEEUL;
	private const ulong Constant2 = 0x79622D3217318274UL;
	private const ulong Constant3 = 0x6B206574BABADADAUL;
	private const ulong Constant4 = 0x2AE36E593E46AD5FUL;
	private const ulong Constant5 = 0xB68F143029225FC9UL;
	private const ulong Constant6 = 0x8DA1E08468303AA6UL;
	private const ulong Constant7 = 0xA48A209ACD50A4A7UL;
	private const ulong Constant8 = 0x7FDC12F23F90778CUL;

	private readonly int _rounds;

	/// <summary>Initializes BlaBla with a seed obtained from the system random source.</summary>
	public BlaBla() : this(RandomSeed.Create64()) { }

	/// <summary>Starts a newly seeded stream at the specified counter position.</summary>
	/// <param name="counter">Initial block counter.</param>
	/// <param name="rounds">Number of rounds used to generate a block.</param>
	public BlaBla(UInt128 counter, int rounds = DefaultRounds) : this(RandomSeed.Create64(), counter, rounds) { }

	/// <summary>Initializes a reproducible BlaBla stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	/// <param name="counter">Initial block counter.</param>
	/// <param name="rounds">Number of rounds used to generate a block.</param>
	public BlaBla(ulong seed, UInt128 counter = default, int rounds = DefaultRounds) : this(RandomSeed.Expand64(seed, KeySize), counter, rounds) { }

	/// <summary>Initializes BlaBla from explicit key material and the supplied stream parameters.</summary>
	/// <param name="key">Key material used to initialize the generator.</param>
	/// <param name="counter">Initial block counter.</param>
	/// <param name="rounds">Number of rounds used to generate a block.</param>
	public BlaBla(ReadOnlySpan<ulong> key, UInt128 counter = default, int rounds = DefaultRounds)
	{
		MathGuard.ThrowIfNegativeOrZero(rounds);
		MathGuard.ThrowIfNotEquals(key.Length, KeySize, nameof(key));

		key.CopyTo(_key);

		_counter = counter;
		_rounds = rounds;
	}
	
	private KeyBuffer _key;
	private BlockBuffer _buffer;
	private UInt128 _counter;
	private int _bufferOffset = ValuesPerBlock;

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	public override ulong NextUInt64()
	{
		if (_bufferOffset < ValuesPerBlock)
			return _buffer[_bufferOffset++];
		
		GenerateBlock();

		_counter = unchecked(_counter + 1);
		_bufferOffset = 0;

		return _buffer[_bufferOffset++];
	}

	/// <summary>Gets the number of native output values produced by one counter block.</summary>
	public int BlockSize => ValuesPerBlock;

	/// <summary>Skips the specified number of native output values without returning them.</summary>
	/// <param name="steps">Number of native outputs to skip.</param>
	public void Advance(UInt128 steps)
	{
		if (!CounterAdvance.Advance(ref _counter, ref _bufferOffset, ValuesPerBlock, steps))
			return;

		GenerateBlock();
		unchecked { _counter++; }
	}

	/// <summary>Advances the counter by the supplied number of output blocks.</summary>
	/// <param name="blocks">Number of complete output blocks to skip.</param>
	public void AdvanceBlocks(UInt128 blocks)
	{
		if (!CounterAdvance.AdvanceBlocks(ref _counter, _bufferOffset, ValuesPerBlock, blocks))
			return;

		GenerateBlock();
		unchecked { _counter++; }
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
		
		Span<ulong> state = stackalloc ulong[ValuesPerBlock];
		ReadOnlySpan<ulong> buffer = _buffer;

		buffer.CopyTo(state);
		
		for (var index = 0; index < _rounds; index++)
		{
			ColumnRound(state);
			DiagonalRound(state);
		}

		for (var index = 0; index < ValuesPerBlock; index++)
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
			d = BitOperations.RotateRight(d ^ a, Rotation1);

			c += d;
			b = BitOperations.RotateRight(b ^ c, Rotation2);

			a += b;
			d = BitOperations.RotateRight(d ^ a, Rotation3);

			c += d;
			b = BitOperations.RotateRight(b ^ c, Rotation4);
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
}