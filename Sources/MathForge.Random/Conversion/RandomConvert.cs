using System.Numerics;
using System.Runtime.CompilerServices;

namespace MathForge.Random.Conversion;

public static class  RandomConvert
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double ToDouble(ulong value) 
		=> (value >> 11) * (1.0 / (1UL << 53));

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float ToSingle(uint value)
		=> (value >> 8) * (1.0f / (1U << 24));

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float ToSingle(ulong value) 
		=> (value >> 40) * (1.0f / (1UL << 24));

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T ToSigned<T>(ulong value) where T : IFloatingPointIeee754<T> 
		=> T.CreateChecked(ToDouble(value) * 2.0 - 1.0);
}