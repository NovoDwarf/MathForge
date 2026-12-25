using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators;

/// <summary>
/// Implements the ChaCha pseudorandom number generator.
/// </summary>
/// <remarks>
/// Based on <see href="https://datatracker.ietf.org/doc/html/rfc8439">RFC 8439</see>.
/// </remarks>
public sealed class ChaCha : Random32
{
	private const uint Constant0 = 0x61707865;
	private const uint Constant1 = 0x3320646E;
	private const uint Constant2 = 0x79622D32;
	private const uint Constant3 = 0x6B206574;
	
	private const int BlockSize = 16;
	private const int KeySize = 8;
	private const int NonceSize = 3;
	private const int DefaultRounds = 20;
	
	private readonly uint[] _key;
	private readonly uint[] _nonce;
	private readonly uint[] _buffer;
	private readonly int _rounds;

	public ChaCha() : this(RandomSeed.Create64()) { }

	public ChaCha(ulong seed, ReadOnlySpan<uint> nonce = default, int rounds = DefaultRounds, uint counter = 0) : this(CreateKey(seed), nonce, rounds, counter) { }

	public ChaCha(ReadOnlySpan<uint> key, ReadOnlySpan<uint> nonce = default, int rounds = DefaultRounds, uint counter = 0)
	{
		MathGuard.ThrowIfNegativeOrZero(rounds);
		MathGuard.ThrowIfOdd(rounds);
		MathGuard.ThrowIfNotEquals(key.Length, KeySize);

		if (!nonce.IsEmpty)
			MathGuard.ThrowIfNotEquals(nonce.Length, NonceSize);

		_nonce = nonce.IsEmpty ? new uint[NonceSize] : [.. nonce];
		_buffer = new uint[BlockSize];
		_key = [.. key];

		_counter = counter;
		_rounds = rounds;
	}
	
	private uint _counter;
	private int _bufferOffset = BlockSize;
	
	public override uint NextUInt32()
	{
		if (_bufferOffset < BlockSize) 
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
		_buffer[8] = _key[4];
		_buffer[9] = _key[5];
		_buffer[10] = _key[6];
		_buffer[11] = _key[7];
		
		_buffer[12] = _counter;
		
		_buffer[13] = _nonce[0];
		_buffer[14] = _nonce[1];
		_buffer[15] = _nonce[2];
		
		Span<uint> state = stackalloc uint[BlockSize];
		
		_buffer.AsSpan().CopyTo(state);
		
		for (var index = 0; index < _rounds; index += 2)
		{
			ColumnRound(state);
			DiagonalRound(state);
		}

		for (var index = 0; index < _buffer.Length; index++)
		{
			_buffer[index] = unchecked(_buffer[index] + state[index]);
		}
	}

	private static void QuarterRound(ref uint a, ref uint b, ref uint c, ref uint d)
	{
		unchecked
		{
			a += b;
			d ^= a;
			d = BitOperations.RotateLeft(d, 16);

			c += d;
			b ^= c;
			b = BitOperations.RotateLeft(b, 12);

			a += b;
			d ^= a;
			d = BitOperations.RotateLeft(d, 8);

			c += d;
			b ^= c;
			b = BitOperations.RotateLeft(b, 7);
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
	
	private static uint[] CreateKey(ulong seed)
	{
		var random = new SplitMix64(seed);
		var key = new uint[KeySize];

		for (var index = 0; index < key.Length; index++)
			key[index] = random.NextUInt32();

		return key;
	}
}