using System.Numerics;

namespace MathForge.Numerics.Constants;

/// <summary>
/// Provides additional mathematical constants not directly exposed
/// by the standard .NET generic math interfaces.
/// </summary>
/// <typeparam name="T">The numeric type of the constants.</typeparam>
public static class Maths<T> where T : IFloatingPointConstants<T>, INumberBase<T>, IRootFunctions<T>, ILogarithmicFunctions<T>
{
	/// <summary>Euler–Mascheroni constant.</summary>
	public static readonly T EulerMascheroni = T.CreateChecked(0.57721566490153286060651209);

	/// <summary>The golden ratio (φ = (1 + √5) / 2).</summary>
	public static readonly T GoldenRatio = (T.One + T.Sqrt(Numbers<T>.Five)) / Numbers<T>.Two;
	
	/// <summary>The reciprocal of the golden ratio (1 / φ).</summary>
	public static readonly T InverseGoldenRatio = T.One / GoldenRatio;

	/// <summary>The square root of π.</summary>
	public static readonly T SqrtPi = T.Sqrt(T.Pi);
	
	/// <summary>The square root of τ (√(2π)).</summary>
	public static readonly T SqrtTau = T.Sqrt(T.Tau);

	/// <summary>The natural logarithm of π.</summary>
	public static readonly T LnPi = T.Log(T.Pi);
	
	/// <summary>The natural logarithm of τ (ln (2π)).</summary>
	public static readonly T LnTau = T.Log(T.Tau);

	/// <summary>The natural logarithm of √(2π).</summary>
	public static readonly T LnSqrtTau = LnTau / Numbers<T>.Two;
	
	/// <summary>The reciprocal of √(2π), commonly used as the normalization factor of the standard normal distribution.</summary>
	public static readonly T InverseSqrtTau = T.One / SqrtTau;
}