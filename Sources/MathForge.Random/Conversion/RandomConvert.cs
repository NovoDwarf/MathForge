using System.Numerics;
using System.Runtime.CompilerServices;

namespace MathForge.Random.Conversion;

/// <summary>Converts random bits to floating-point samples using the high-order bits.</summary>
public static class  RandomConvert
{
	/// <summary>Maps the high 53 bits of the word to a double in [0, 1).</summary>
	/// <param name="value">Unsigned word supplying the random bits.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double ToDouble(ulong value) 
		=> (value >> 11) * (1.0 / (1UL << 53));

	/// <summary>Maps the high 24 bits of the word to a float in [0, 1).</summary>
	/// <param name="value">Unsigned word supplying the random bits.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float ToSingle(uint value)
		=> (value >> 8) * (1.0f / (1U << 24));

	/// <summary>Maps the high 24 bits of the word to a float in [0, 1).</summary>
	/// <param name="value">Unsigned word supplying the random bits.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float ToSingle(ulong value) 
		=> (value >> 40) * (1.0f / (1UL << 24));

	/// <summary>Maps a unit sample to a signed value by doubling it and subtracting one before conversion.</summary>
	/// <typeparam name="T">Numeric representation of a sample.</typeparam>
	/// <param name="value">Unsigned word supplying the random bits.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T ToSigned<T>(ulong value) where T : IFloatingPointIeee754<T> 
		=> T.CreateChecked(ToDouble(value) * 2.0 - 1.0);
}