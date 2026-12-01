namespace MathForge.Numerics.Constants;

public static class BitConstants
{
	public const int Bits8 = 8;
	public const int Bits16 = 16;
	public const int Bits32 = 32;
	public const int Bits64 = 64;
	public const int Bits128 = 128;
	public const int Bits256 = 256;
	public const int Bits512 = 512;

	public const int Bytes8 = Bits8 / 8;
	public const int Bytes16 = Bits16 / 8;
	public const int Bytes32 = Bits32 / 8;
	public const int Bytes64 = Bits64 / 8;
	public const int Bytes128 = Bits128 / 8;
	public const int Bytes256 = Bits256 / 8;
	public const int Bytes512 = Bits512 / 8;

	public const byte Mask8 = 0xFF;
	public const ushort Mask16 = 0xFFFF;
	public const uint Mask32 = 0xFFFFFFFF;
	public const ulong Mask64 = 0xFFFFFFFFFFFFFFFFUL;

	public const int Range8 = 1 << Bits8;
	public const int Range16 = 1 << Bits16;
	public const long Range32 = 1L << Bits32;

	public const int Shift8 = 3;
	public const int Shift16 = 4;
	public const int Shift32 = 5;
	public const int Shift64 = 6;
	public const int Shift128 = 7;
	public const int Shift256 = 8;
	public const int Shift512 = 9;
}