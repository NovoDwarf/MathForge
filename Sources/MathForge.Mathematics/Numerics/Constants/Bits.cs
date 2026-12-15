namespace MathForge.Numerics.Constants;

/// <summary>
/// Provides standard bit widths, byte sizes, bit masks,
/// cardinalities, and binary logarithms of bit widths.
/// </summary>
public static class Bits
{
	/// <summary>The number of bits in a byte.</summary>
	public const int BitsPerByte = 8;

	#region Bits

	/// <summary>A bit width of 8 bits (2^3).</summary>
	public const int Bits8 = 8;

	/// <summary>A bit width of 16 bits (2^4).</summary>
	public const int Bits16 = 16;

	/// <summary>A bit width of 32 bits (2^5).</summary>
	public const int Bits32 = 32;

	/// <summary>A bit width of 64 bits (2^6).</summary>
	public const int Bits64 = 64;

	/// <summary>A bit width of 128 bits (2^7).</summary>
	public const int Bits128 = 128;

	/// <summary>A bit width of 256 bits (2^8).</summary>
	public const int Bits256 = 256;

	/// <summary>A bit width of 512 bits (2^9).</summary>
	public const int Bits512 = 512;

	#endregion

	#region Bytes

	/// <summary>The number of bytes in 8 bits (1).</summary>
	public const int Bytes8 = Bits8 / BitsPerByte;

	/// <summary>The number of bytes in 16 bits (2).</summary>
	public const int Bytes16 = Bits16 / BitsPerByte;

	/// <summary>The number of bytes in 32 bits (4).</summary>
	public const int Bytes32 = Bits32 / BitsPerByte;

	/// <summary>The number of bytes in 64 bits (8).</summary>
	public const int Bytes64 = Bits64 / BitsPerByte;

	/// <summary>The number of bytes in 128 bits (16).</summary>
	public const int Bytes128 = Bits128 / BitsPerByte;

	/// <summary>The number of bytes in 256 bits (32).</summary>
	public const int Bytes256 = Bits256 / BitsPerByte;

	/// <summary>The number of bytes in 512 bits (64).</summary>
	public const int Bytes512 = Bits512 / BitsPerByte;

	#endregion

	#region Masks

	/// <summary>A mask with all 8 bits set.</summary>
	public const byte Mask8 = byte.MaxValue;

	/// <summary>A mask with all 16 bits set.</summary>
	public const ushort Mask16 = ushort.MaxValue;

	/// <summary>A mask with all 32 bits set.</summary>
	public const uint Mask32 = uint.MaxValue;

	/// <summary>A mask with all 64 bits set.</summary>
	public const ulong Mask64 = ulong.MaxValue;

	/// <summary>A mask with all 128 bits set.</summary>
	public static readonly UInt128 Mask128 = UInt128.MaxValue;

	#endregion

	#region Cardinality

	/// <summary>The number of distinct 8-bit values (2^8).</summary>
	public const int Cardinality8 = 1 << Bits8;

	/// <summary>The number of distinct 16-bit values (2^16).</summary>
	public const int Cardinality16 = 1 << Bits16;

	/// <summary>The number of distinct 32-bit values (2^32).</summary>
	public const long Cardinality32 = 1L << Bits32;

	/// <summary>The number of distinct 64-bit values (2^64).</summary>
	public static readonly UInt128 Cardinality64 = UInt128.One << Bits64;

	#endregion

	#region Logs

	/// <summary>The binary logarithm of 8 (3).</summary>
	public const int Log2Bits8 = 3;

	/// <summary>The binary logarithm of 16 (4).</summary>
	public const int Log2Bits16 = 4;

	/// <summary>The binary logarithm of 32 (5).</summary>
	public const int Log2Bits32 = 5;

	/// <summary>The binary logarithm of 64 (6).</summary>
	public const int Log2Bits64 = 6;

	/// <summary>The binary logarithm of 128 (7).</summary>
	public const int Log2Bits128 = 7;

	/// <summary>The binary logarithm of 256 (8).</summary>
	public const int Log2Bits256 = 8;

	/// <summary>The binary logarithm of 512 (9).</summary>
	public const int Log2Bits512 = 9;

	#endregion
}