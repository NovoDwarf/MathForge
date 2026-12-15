using System.Numerics;

namespace MathForge.Geometry.Primitives;

public static class Point3
{
	public static Point3<T> Origin<T>() where T : INumber<T>
		=> new (T.Zero, T.Zero, T.Zero);
}

public readonly record struct Point3<T>(T X, T Y, T Z) where T : INumber<T>
{
	public Point3<T> Offset(T dx, T dy, T dz) 
		=> new(X + dx, Y + dy, Z + dz);
	
	public Point3<T> OffsetChecked(T dx, T dy, T dz) 
		=> new(checked(X + dx), checked(Y + dy), checked(Z + dz));

	public Point3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateChecked(X), TResult.CreateChecked(Y), TResult.CreateChecked(Z));

	public Point3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateSaturating(X), TResult.CreateSaturating(Y), TResult.CreateSaturating(Z));

	public Point3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateTruncating(X), TResult.CreateTruncating(Y), TResult.CreateTruncating(Z));
}