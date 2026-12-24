using System.Buffers.Binary;
using System.Security.Cryptography;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators;

public sealed class AesCounter : Random64, IDisposable
{
	private const int BlockSize = 16;
	
	private readonly Aes _aes;
	private readonly byte[] _buffer;

	public AesCounter() : this(RandomSeed.Create64()) { }
	
	public AesCounter(UInt128 counter = default) : this(RandomSeed.Create64(), counter) { }
	
	public AesCounter(ulong seed, UInt128 counter = default) : this(CreateKey(seed), counter) { }

	public AesCounter(byte[] key, UInt128 counter = default)
	{
		_buffer = new byte[BlockSize];

		_aes = Aes.Create();
		_aes.Key = key;

		_counter = counter;
	}

	private int _bufferOffset = BlockSize;
	private UInt128 _counter;
	
	public override ulong NextUInt64()
	{
		if (_bufferOffset >= _buffer.Length)
		{
			Span<byte> tempBuffer = stackalloc byte[16];
			
			BinaryPrimitives.WriteUInt128BigEndian(tempBuffer, _counter);
			
			_aes.EncryptEcb(tempBuffer, _buffer, PaddingMode.None);
			_counter++;
			_bufferOffset = 0;
		}
		
		var random = BinaryPrimitives.ReadUInt64BigEndian(_buffer.AsSpan(_bufferOffset));
		
		_bufferOffset += sizeof(ulong);
		
		return random;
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