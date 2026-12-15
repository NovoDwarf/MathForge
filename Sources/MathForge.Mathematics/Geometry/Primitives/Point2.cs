using System.Numerics;

namespace MathForge.Geometry.Primitives;

public static class Point2
{
	public static Point2<T> Origin<T>() where T : INumber<T>
		=> new (T.Zero, T.Zero);
}

public readonly record struct Point2<T>(T X, T Y) where T : INumber<T>
{
	public Point2<T> Offset(T dx, T dy) 
		=> new(X + dx, Y + dy);
	
	public Point2<T> OffsetChecked(T dx, T dy) 
		=> new(checked(X + dx), checked(Y + dy));

	public Point2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateChecked(X), TResult.CreateChecked(Y));

	public Point2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateSaturating(X), TResult.CreateSaturating(Y));

	public Point2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateTruncating(X), TResult.CreateTruncating(Y));
}