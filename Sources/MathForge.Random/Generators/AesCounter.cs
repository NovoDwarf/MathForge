using System.Buffers.Binary;
using System.Security.Cryptography;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators;

/// <summary>
/// An AES-based counter-mode pseudo-random number generator with a 128-bit counter.
/// </summary>
/// <remarks>
/// Based on the Advanced Encryption Standard (AES) defined in <see href="https://doi.org/10.6028/NIST.FIPS.197-upd1">FIPS 197</see>.
/// Each counter value is encrypted to produce a 128-bit output block.
/// The counter and output values use big-endian byte order.
/// When initialized with a seed, the AES-256 key is derived using SHA-256.
/// The counter has a period of 2^128 blocks.
/// This implementation is intended for pseudo-random number generation
/// rather than cryptographic applications.
/// </remarks>
/// <seealso href="https://bashtage.github.io/randomgen/bit_generators/aesctr.html"/>
public sealed class AesCounter : Random64, ICounterBasedRandom<UInt128>, IDisposable
{
	private const int ByteBlockSize = 16;
	private const int ValuesPerBlock = ByteBlockSize / sizeof(ulong);
	
	private readonly Aes _aes;
	private readonly byte[] _buffer;

	public AesCounter() : this(RandomSeed.Create64()) { }
	
	public AesCounter(UInt128 counter = default) : this(RandomSeed.Create64(), counter) { }
	
	public AesCounter(ulong seed, UInt128 counter = default) : this(CreateKey(seed), counter) { }

	public AesCounter(byte[] key, UInt128 counter = default)
	{
		_buffer = new byte[ByteBlockSize];

		_aes = Aes.Create();
		_aes.Key = key;

		_counter = counter;
	}

	private int _bufferOffset = ValuesPerBlock;
	private UInt128 _counter;

	public int BlockSize => ValuesPerBlock;

	public override ulong NextUInt64()
	{
		if (_bufferOffset == ValuesPerBlock)
		{
			GenerateBlock();
			_counter = unchecked(_counter + 1);
			_bufferOffset = 0;
		}

		var result = BinaryPrimitives.ReadUInt64BigEndian(_buffer.AsSpan(_bufferOffset * sizeof(ulong)));
		_bufferOffset++;
		return result;
	}

	public void Advance(UInt128 steps)
	{
		if (!CounterAdvance.Advance(ref _counter, ref _bufferOffset, ValuesPerBlock, steps))
			return;

		GenerateBlock();
		_counter = unchecked(_counter + 1);
	}

	public void AdvanceBlocks(UInt128 blocks)
	{
		if (!CounterAdvance.AdvanceBlocks(ref _counter, _bufferOffset, ValuesPerBlock, blocks))
			return;

		GenerateBlock();
		_counter = unchecked(_counter + 1);
	}

	private void GenerateBlock()
	{
		Span<byte> counterBuffer = stackalloc byte[ByteBlockSize];
		BinaryPrimitives.WriteUInt128BigEndian(counterBuffer, _counter);
		_aes.EncryptEcb(counterBuffer, _buffer, PaddingMode.None);
	}

	public void Dispose()
	{
		_aes.Dispose();
	}
	
	private static byte[] CreateKey(ulong seed)
	{
		Span<byte> seedBytes = stackalloc byte[sizeof(ulong)];
		BinaryPrimitives.WriteUInt64BigEndian(seedBytes, seed);

		return SHA256.HashData(seedBytes);
	}
}