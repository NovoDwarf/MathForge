using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

public static class Size2
{
	public static Size2<T> Zero<T>() where T : INumber<T>
		=> new(T.Zero, T.Zero);

	public static Size2<T> One<T>() where T : INumber<T>
		=> new(T.One, T.One);
}

public readonly record struct Size2<T> where T : INumber<T>
{
	public Size2(T width, T height)
	{
		MathArgumentException.ThrowIfNegative(width);
		MathArgumentException.ThrowIfNegative(height);
		MathArgumentException.ThrowIfNotFinite(width);
		MathArgumentException.ThrowIfNotFinite(height);

		Width = width;
		Height = height;
	}

	public T Width { get; }

	public T Height { get; }
	
	public T MinDimension => T.Min(Width, Height);

	public T MaxDimension => T.Max(Width, Height);

	public T Area => checked(Width * Height);
	
	public bool IsSquare => Width == Height;
	
	public bool IsEmpty => Width == T.Zero || Height == T.Zero;
	
	public void Deconstruct(out T width, out T height)
	{
		width = Width;
		height = Height;
	}
	
	public Size2<T> Transpose() 
		=> new(Height, Width);
	
	public Size2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateChecked(Width), TResult.CreateChecked(Height));

	public Size2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateSaturating(Width), TResult.CreateSaturating(Height));

	public Size2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateTruncating(Width), TResult.CreateTruncating(Height));
}