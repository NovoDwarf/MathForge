using System.Numerics;

namespace MathForge.Geometry.Primitives;

/// <summary>Provides numeric factories for the coordinate origin in 3 dimensions.</summary>
public static class Point3
{
	/// <summary>Returns the point with all coordinates equal to zero.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Point3<T> Origin<T>() where T : INumber<T>
		=> new (T.Zero, T.Zero, T.Zero);
}

/// <summary>Stores Cartesian coordinates in three dimensions.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
/// <param name="X">Coordinate along the X axis.</param>
/// <param name="Y">Coordinate along the Y axis.</param>
/// <param name="Z">Coordinate along the Z axis.</param>
public readonly record struct Point3<T>(T X, T Y, T Z) where T : INumber<T>
{
	/// <summary>Returns the point translated by the supplied coordinate deltas.</summary>
	public Point3<T> Offset(T dx, T dy, T dz) 
		=> new(X + dx, Y + dy, Z + dz);
	
	/// <summary>Translates the point using checked coordinate arithmetic.</summary>
	public Point3<T> OffsetChecked(T dx, T dy, T dz) 
		=> new(checked(X + dx), checked(Y + dy), checked(Z + dz));

	/// <summary>Converts each component using checked numeric conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Point3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateChecked(X), TResult.CreateChecked(Y), TResult.CreateChecked(Z));

	/// <summary>Converts each component, saturating at the destination type's limits.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Point3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateSaturating(X), TResult.CreateSaturating(Y), TResult.CreateSaturating(Z));

	/// <summary>Converts each component using the destination type's truncating conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Point3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateTruncating(X), TResult.CreateTruncating(Y), TResult.CreateTruncating(Z));
}