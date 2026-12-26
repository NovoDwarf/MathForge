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

	/// <summary>Initializes AesCounter with a seed obtained from the system random source.</summary>
	public AesCounter() : this(RandomSeed.Create64()) { }
	
	/// <summary>Starts a newly seeded stream at the specified counter position.</summary>
	/// <param name="counter">Initial block counter.</param>
	public AesCounter(UInt128 counter = default) : this(RandomSeed.Create64(), counter) { }
	
	/// <summary>Initializes a reproducible AesCounter stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	/// <param name="counter">Initial block counter.</param>
	public AesCounter(ulong seed, UInt128 counter = default) : this(CreateKey(seed), counter) { }

	/// <summary>Initializes AesCounter from explicit key material and the supplied stream parameters.</summary>
	/// <param name="key">Key material used to initialize the generator.</param>
	/// <param name="counter">Initial block counter.</param>
	public AesCounter(byte[] key, UInt128 counter = default)
	{
		_buffer = new byte[ByteBlockSize];

		_aes = Aes.Create();
		_aes.Key = key;

		_counter = counter;
	}

	private int _bufferOffset = ValuesPerBlock;
	private UInt128 _counter;

	/// <summary>Gets the number of native output values produced by one counter block.</summary>
	public int BlockSize => ValuesPerBlock;

	/// <summary>Returns the next unsigned 64-bit value.</summary>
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

	/// <summary>Skips the specified number of native output values without returning them.</summary>
	/// <param name="steps">Number of native outputs to skip.</param>
	public void Advance(UInt128 steps)
	{
		if (!CounterAdvance.Advance(ref _counter, ref _bufferOffset, ValuesPerBlock, steps))
			return;

		GenerateBlock();
		_counter = unchecked(_counter + 1);
	}

	/// <summary>Advances the counter by the supplied number of output blocks.</summary>
	/// <param name="blocks">Number of complete output blocks to skip.</param>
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

	/// <summary>Releases the resources used to generate counter blocks.</summary>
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