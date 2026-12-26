using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators;

/// <summary>
/// Daniel J. Bernstein's ChaCha counter-based pseudo-random number generator with a 512-bit block and a 256-bit key.
/// </summary>
/// <remarks>
/// Based on the ChaCha20 block function defined in <see href="https://datatracker.ietf.org/doc/html/rfc8439">RFC 8439</see>.
/// Uses an addition-rotation-XOR (ARX) construction.
/// This implementation supports a configurable even number of rounds, with 20 rounds by default.
/// Uses a 32-bit counter and a 96-bit nonce.
/// When initialized with a seed, the key is generated using <see cref="SplitMix64"/>.
/// This implementation is intended for pseudo-random number generation
/// rather than cryptographic applications.
/// </remarks>
/// <seealso href="https://cr.yp.to/chacha.html"/>
public sealed class ChaCha : Random32, ICounterBasedRandom<uint>
{
	[InlineArray(KeySize)]
	private struct KeyBuffer
	{
		private uint _element0;
	}

	[InlineArray(NonceSize)]
	private struct NonceBuffer
	{
		private uint _element0;
	}

	[InlineArray(ValuesPerBlock)]
	private struct BlockBuffer
	{
		private uint _element0;
	}
	
	private const int ValuesPerBlock = 16;
	private const int KeySize = 8;
	private const int NonceSize = 3;
	private const int DefaultRounds = 20;

	private const int Rotation1 = 16;
	private const int Rotation2 = 12;
	private const int Rotation3 = 8;
	private const int Rotation4 = 7;

	private const uint Constant0 = 0x61707865U;
	private const uint Constant1 = 0x3320646EU;
	private const uint Constant2 = 0x79622D32U;
	private const uint Constant3 = 0x6B206574U;
	
	private const int KeyOffset = 4;
	private const int CounterOffset = 12;
	private const int NonceOffset = 13;
	
	private readonly int _rounds;

	/// <summary>Initializes ChaCha with a seed obtained from the system random source.</summary>
	public ChaCha() : this(RandomSeed.Create64()) { }

	/// <summary>Initializes a reproducible ChaCha stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	/// <param name="nonce">Nonce words used to distinguish streams.</param>
	/// <param name="rounds">Number of rounds used to generate a block.</param>
	/// <param name="counter">Initial block counter.</param>
	public ChaCha(ulong seed, ReadOnlySpan<uint> nonce = default, int rounds = DefaultRounds, uint counter = 0) : this(RandomSeed.Expand32(seed, KeySize), nonce, rounds, counter) { }
	
	/// <summary>Initializes ChaCha from explicit key material and the supplied stream parameters.</summary>
	/// <param name="key">Key material used to initialize the generator.</param>
	/// <param name="nonce">Nonce words used to distinguish streams.</param>
	/// <param name="rounds">Number of rounds used to generate a block.</param>
	/// <param name="counter">Initial block counter.</param>
	public ChaCha(ReadOnlySpan<uint> key, ReadOnlySpan<uint> nonce = default, int rounds = DefaultRounds, uint counter = 0)
	{
		MathGuard.ThrowIfNegativeOrZero(rounds);
		MathGuard.ThrowIfOdd(rounds);
		MathGuard.ThrowIfNotEquals(key.Length, KeySize, nameof(key));

		if (!nonce.IsEmpty)
		{
			MathGuard.ThrowIfNotEquals(nonce.Length, NonceSize, nameof(nonce));
			nonce.CopyTo(_nonce);
		}

		key.CopyTo(_key);

		_counter = counter;
		_rounds = rounds;
	}
	
	private KeyBuffer _key;
	private NonceBuffer _nonce;
	private BlockBuffer _buffer;
	
	private uint _counter;
	private int _bufferOffset = ValuesPerBlock;
	
	/// <summary>Returns the next unsigned 32-bit value.</summary>
	public override uint NextUInt32()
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
	public void Advance(uint steps)
	{
		if (!CounterAdvance.Advance(ref _counter, ref _bufferOffset, ValuesPerBlock, steps))
			return;

		GenerateBlock();
		unchecked { _counter++; }
	}

	/// <summary>Advances the counter by the supplied number of output blocks.</summary>
	/// <param name="blocks">Number of complete output blocks to skip.</param>
	public void AdvanceBlocks(uint blocks)
	{
		if (!CounterAdvance.AdvanceBlocks(ref _counter, _bufferOffset, ValuesPerBlock, blocks))
			return;

		GenerateBlock();
		unchecked { _counter++; }
	}

	private void GenerateBlock()
	{
		Span<uint> buffer = _buffer;

		buffer[0] = Constant0;
		buffer[1] = Constant1;
		buffer[2] = Constant2;
		buffer[3] = Constant3;

		ReadOnlySpan<uint> key = _key;
		ReadOnlySpan<uint> nonce = _nonce;

		key.CopyTo(buffer.Slice(KeyOffset, KeySize));

		buffer[CounterOffset] = _counter;

		nonce.CopyTo(buffer.Slice(NonceOffset, NonceSize));

		Span<uint> state = stackalloc uint[ValuesPerBlock];
		buffer.CopyTo(state);

		for (var index = 0; index < _rounds; index += 2)
		{
			ColumnRound(state);
			DiagonalRound(state);
		}

		for (var index = 0; index < ValuesPerBlock; index++)
			buffer[index] = unchecked(buffer[index] + state[index]);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void QuarterRound(ref uint a, ref uint b, ref uint c, ref uint d)
	{
		unchecked
		{
			a += b;
			d = BitOperations.RotateLeft(d ^ a, Rotation1);

			c += d;
			b = BitOperations.RotateLeft(b ^ c, Rotation2);

			a += b;
			d = BitOperations.RotateLeft(d ^ a, Rotation3);

			c += d;
			b = BitOperations.RotateLeft(b ^ c, Rotation4);
		}
	}

	private static void ColumnRound(Span<uint> state)
	{
		QuarterRound(ref state[0], ref state[4], ref state[8], ref state[12]);
		QuarterRound(ref state[1], ref state[5], ref state[9], ref state[13]);
		QuarterRound(ref state[2], ref state[6], ref state[10], ref state[14]);
		QuarterRound(ref state[3], ref state[7], ref state[11], ref state[15]);
	}

	private static void DiagonalRound(Span<uint> state)
	{
		QuarterRound(ref state[0], ref state[5], ref state[10], ref state[15]);
		QuarterRound(ref state[1], ref state[6], ref state[11], ref state[12]);
		QuarterRound(ref state[2], ref state[7], ref state[8], ref state[13]);
		QuarterRound(ref state[3], ref state[4], ref state[9], ref state[14]);
	}
}