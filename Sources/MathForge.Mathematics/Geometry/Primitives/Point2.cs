using System.Numerics;

namespace MathForge.Geometry.Primitives;

/// <summary>Provides numeric factories for the coordinate origin in 2 dimensions.</summary>
public static class Point2
{
	/// <summary>Returns the point with all coordinates equal to zero.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Point2<T> Origin<T>() where T : INumber<T>
		=> new (T.Zero, T.Zero);
}

/// <summary>Stores Cartesian coordinates in the plane.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
/// <param name="X">Coordinate along the X axis.</param>
/// <param name="Y">Coordinate along the Y axis.</param>
public readonly record struct Point2<T>(T X, T Y) where T : INumber<T>
{
	/// <summary>Returns the point translated by the supplied coordinate deltas.</summary>
	public Point2<T> Offset(T dx, T dy) 
		=> new(X + dx, Y + dy);
	
	/// <summary>Translates the point using checked coordinate arithmetic.</summary>
	public Point2<T> OffsetChecked(T dx, T dy) 
		=> new(checked(X + dx), checked(Y + dy));

	/// <summary>Converts each component using checked numeric conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Point2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateChecked(X), TResult.CreateChecked(Y));

	/// <summary>Converts each component, saturating at the destination type's limits.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Point2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateSaturating(X), TResult.CreateSaturating(Y));

	/// <summary>Converts each component using the destination type's truncating conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Point2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateTruncating(X), TResult.CreateTruncating(Y));
}