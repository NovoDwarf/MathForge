using System.Numerics;

namespace MathForge.Numerics.Constants;

/// <summary>
/// Provides commonly used roots and their multiplicative inverses.
/// </summary>
/// <typeparam name="T">
/// The numeric type supporting root operations.
/// </typeparam>
public static class Roots<T> where T : INumberBase<T>, IRootFunctions<T>
{
	/// <summary>The square root of two.</summary>
	public static readonly T SquareTwo = T.Sqrt(Numbers<T>.Two);
	
	/// <summary>The square root of three.</summary>
	public static readonly T SquareThree = T.Sqrt(Numbers<T>.Three);
	
	/// <summary>The square root of five.</summary>
	public static readonly T SquareFive = T.Sqrt(Numbers<T>.Five);
	
	/// <summary>The square root of ten.</summary>
	public static readonly T SquareTen = T.Sqrt(Numbers<T>.Ten);

	/// <summary>The reciprocal of the square root of two.</summary>
	public static readonly T InverseSquareTwo = T.One / SquareTwo;
	
	/// <summary>The reciprocal of the square root of three.</summary>
	public static readonly T InverseSquareThree = T.One / SquareThree;
	
	/// <summary>The reciprocal of the square root of five.</summary>
	public static readonly T InverseSquareFive = T.One / SquareFive;

	/// <summary>The cube root of two.</summary>
	public static readonly T CubeTwo = T.Cbrt(Numbers<T>.Two);

	/// <summary>The cube root of three.</summary>
	public static readonly T CubeThree = T.Cbrt(Numbers<T>.Three);
}