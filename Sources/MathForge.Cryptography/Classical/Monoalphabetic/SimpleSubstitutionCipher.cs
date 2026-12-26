using MathForge.Numerics.Exceptions;
using MathForge.Buffers.Transformers;
using MathForge.Numerics.Constants;

namespace MathForge.Cryptography.Classical.Monoalphabetic;

public sealed class SimpleSubstitutionCipher : Cipher
{
	private readonly byte[] _encryptionMap;
	private readonly byte[] _decryptionMap;

	public SimpleSubstitutionCipher(IReadOnlyDictionary<byte, byte> substitutionMap)
	{
		MathGuard.ThrowIfNull(substitutionMap);

		_encryptionMap = CreateMap(substitutionMap);
		_decryptionMap = LookupTableTransformer.CreateInverseMap(_encryptionMap);
	}

	public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination) 
		=> LookupTableTransformer.Transform(source, destination, _encryptionMap);

	public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
		=> LookupTableTransformer.Transform(source, destination, _decryptionMap);

	private static byte[] CreateMap(IReadOnlyDictionary<byte, byte> substitutionMap)
	{
		var map = new byte[Bits.Cardinality8];

		for (var i = 0; i < map.Length; i++)
			map[i] = (byte)i;

		foreach (var pair in substitutionMap)
			map[pair.Key] = pair.Value;

		return map;
	}
}