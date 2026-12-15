using System.Numerics;

namespace MathForge.Numerics.Constants;

/// <summary>
/// Provides commonly used natural logarithmic constants
/// and their derived values.
/// </summary>
/// <typeparam name="T">
/// The numeric type supporting logarithmic operations.
/// </typeparam>
public static class Logs<T> where T : INumberBase<T>, ILogarithmicFunctions<T>
{
	/// <summary>The natural logarithm of two (ln 2).</summary>
	public static readonly T NaturalTwo = T.Log(Numbers<T>.Two);
	
	/// <summary>The natural logarithm of three (ln 3).</summary>
	public static readonly T NaturalThree = T.Log(Numbers<T>.Three);
	
	/// <summary>The natural logarithm of five (ln 5).</summary>
	public static readonly T NaturalFive = T.Log(Numbers<T>.Five);
	
	/// <summary>The natural logarithm of ten (ln 10).</summary>
	public static readonly T NaturalTen = T.Log(Numbers<T>.Ten);

	/// <summary>The negative natural logarithm of two (-ln 2).</summary>
	public static readonly T NegativeNaturalTwo = -NaturalTwo;

	/// <summary>The reciprocal of the natural logarithm of two (1 / ln 2).</summary>
	public static readonly T InverseNaturalTwo = T.One / NaturalTwo;
	
	/// <summary>The reciprocal of the natural logarithm of ten (1 / ln 10).</summary>
	public static readonly T InverseNaturalTen = T.One / NaturalTen;
}