using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

public static class Size3
{
	public static Size3<T> Zero<T>() where T : INumber<T> 
		=> new(T.Zero, T.Zero, T.Zero);

	public static Size3<T> One<T>() where T : INumber<T>
		=> new(T.One, T.One, T.One);
}

public readonly record struct Size3<T> where T : INumber<T>
{
	public Size3(T width, T height, T depth)
	{
		MathGuard.ThrowIfNegative(width);
		MathGuard.ThrowIfNegative(height);
		MathGuard.ThrowIfNegative(depth);
		MathGuard.ThrowIfNotFinite(width);
		MathGuard.ThrowIfNotFinite(height);
		MathGuard.ThrowIfNotFinite(depth);
		
		Width = width;
		Height = height;
		Depth = depth;
	}

	public T Width { get; }

	public T Height { get; }

	public T Depth { get; }
	
	public T MinDimension => T.Min(T.Min(Width, Height), Depth);

	public T MaxDimension => T.Max(T.Max(Width, Height), Depth);

	public T Volume => IsEmpty ? T.Zero : checked(Width * Height * Depth);
	
	public bool IsCube => NumericUtils.AreEqual(Width, Height) && NumericUtils.AreEqual(Height, Depth);
	
	public bool IsEmpty => NumericUtils.AreEqual(Width, T.Zero) || NumericUtils.AreEqual(Height, T.Zero) || NumericUtils.AreEqual(Depth, T.Zero);
	
	public void Deconstruct(out T width, out T height, out T depth)
	{
		width = Width;
		height = Height;
		depth = Depth;
	}
	
	public Size3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateChecked(Width), TResult.CreateChecked(Height), TResult.CreateChecked(Depth));

	public Size3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateSaturating(Width), TResult.CreateSaturating(Height), TResult.CreateSaturating(Depth));

	public Size3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateTruncating(Width), TResult.CreateTruncating(Height), TResult.CreateTruncating(Depth));
}