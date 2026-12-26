using System.Numerics;

namespace MathForge.Numerics.Constants;

/// <summary>
/// Provides representation limits and precision characteristics
/// of standard IEEE 754 binary floating-point types.
/// </summary>
public static class Floats
{
	/// <summary>The significand precision of binary16, in bits.</summary>
	public const int HalfSignificandBits = 11;

	/// <summary>The significand precision of binary32, in bits.</summary>
	public const int SingleSignificandBits = 24;

	/// <summary>The significand precision of binary64, in bits.</summary>
	public const int DoubleSignificandBits = 53;

	/// <summary>The maximum safe integer for binary16 (2^11 - 1).</summary>
	public const int HalfMaxSafeInteger = (1 << 11) - 1;

	/// <summary>The maximum safe integer for binary32 (2^24 - 1).</summary>
	public const int SingleMaxSafeInteger = (1 << 24) - 1;

	/// <summary>The maximum safe integer for binary64 (2^53 - 1).</summary>
	public const long DoubleMaxSafeInteger = (1L << 53) - 1;

	/// <summary>The distance between 1 and the next binary16 value.</summary>
	public const double HalfMachineEpsilon = 1.0 / (1 << 10);

	/// <summary>The distance between 1 and the next binary32 value.</summary>
	public const double SingleMachineEpsilon = 1.0 / (1 << 23);

	/// <summary>The distance between 1 and the next binary64 value.</summary>
	public const double DoubleMachineEpsilon = 1.0 / (1L << 52);
}

/// <summary>
/// Provides type-specific floating-point characteristics.
/// </summary>
public static class Floats<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>
	/// The distance between one and the next representable value.
	/// </summary>
	public static readonly T MachineEpsilon = T.BitIncrement(T.One) - T.One;

	/// <summary>
	/// The square root of the spacing at one, used for precision-dependent tolerances.
	/// </summary>
	public static readonly T SqrtMachineEpsilon = T.Sqrt(MachineEpsilon);

	/// <summary>
	/// The smallest positive representable value.
	/// </summary>
	public static readonly T MinPositive = T.Epsilon;

	/// <summary>
	/// The largest safe integer for consecutive integer arithmetic.
	/// </summary>
	public static readonly T MaxSafeInteger = Numbers<T>.Two / MachineEpsilon - T.One;

	/// <summary>
	/// The number of bits in the significand, including
	/// the implicit leading bit.
	/// </summary>
	public static readonly int SignificandBits = 1 - int.CreateChecked(T.ILogB(MachineEpsilon));
}