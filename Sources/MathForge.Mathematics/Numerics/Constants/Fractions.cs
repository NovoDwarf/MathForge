using System.Numerics;

namespace MathForge.Numerics.Constants;

/// <summary>
/// Provides commonly used fractional constants computed using
/// the arithmetic and precision of the specified numeric type.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
public static class Fractions<T> where T : IFloatingPoint<T>
{
	/// <summary>One half (1 / 2).</summary>
	public static readonly T Half = T.One / Numbers<T>.Two;
	
	/// <summary>One third (1 / 3).</summary>
	public static readonly T Third = T.One / Numbers<T>.Three;
	
	/// <summary>One quarter (1 / 4).</summary>
	public static readonly T Quarter = T.One / Numbers<T>.Four;

	/// <summary>Two thirds (2 / 3).</summary>
	public static readonly T TwoThirds = Numbers<T>.Two / Numbers<T>.Three;
	
	/// <summary>Three quarters (3 / 4).</summary>
	public static readonly T ThreeQuarters = Numbers<T>.Three / Numbers<T>.Four;

	/// <summary>One eighth (1 / 8).</summary>
	public static readonly T Eighth = T.One / Numbers<T>.Eight;

	/// <summary>One tenth (1 / 10).</summary>
	public static readonly T Tenth = T.One / Numbers<T>.Ten;

	/// <summary>Three halves (3 / 2).</summary>
	public static readonly T ThreeHalves = Numbers<T>.Three / Numbers<T>.Two;
}
