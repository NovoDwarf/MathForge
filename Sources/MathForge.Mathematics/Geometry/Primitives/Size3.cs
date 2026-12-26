using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

/// <summary>Provides numeric factories for unit and zero extents in 3 dimensions.</summary>
public static class Size3
{
	/// <summary>Returns a value with all components set to zero.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Size3<T> Zero<T>() where T : INumber<T> 
		=> new(T.Zero, T.Zero, T.Zero);

	/// <summary>Returns a value with all components set to one.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Size3<T> One<T>() where T : INumber<T>
		=> new(T.One, T.One, T.One);
}

/// <summary>Stores the nonnegative extents of an axis-aligned region.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public readonly record struct Size3<T> where T : INumber<T>
{
	/// <summary>Sets the width, height and depth.</summary>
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

	/// <summary>Gets the horizontal extent.</summary>
	public T Width { get; }

	/// <summary>Gets the vertical extent.</summary>
	public T Height { get; }

	/// <summary>Gets the extent along the third axis.</summary>
	public T Depth { get; }
	
	/// <summary>Gets the smallest extent.</summary>
	public T MinDimension => T.Min(T.Min(Width, Height), Depth);

	/// <summary>Gets the largest extent.</summary>
	public T MaxDimension => T.Max(T.Max(Width, Height), Depth);

	/// <summary>Gets the product of width, height and depth.</summary>
	public T Volume => IsEmpty ? T.Zero : checked(Width * Height * Depth);
	
	/// <summary>Indicates whether all three extents are equal.</summary>
	public bool IsCube => NumericUtils.AreEqual(Width, Height) && NumericUtils.AreEqual(Height, Depth);
	
	/// <summary>Indicates whether the region contains no points.</summary>
	public bool IsEmpty => NumericUtils.AreEqual(Width, T.Zero) || NumericUtils.AreEqual(Height, T.Zero) || NumericUtils.AreEqual(Depth, T.Zero);
	
	/// <summary>Copies the components to the output parameters in declaration order.</summary>
	public void Deconstruct(out T width, out T height, out T depth)
	{
		width = Width;
		height = Height;
		depth = Depth;
	}
	
	/// <summary>Converts each component using checked numeric conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Size3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateChecked(Width), TResult.CreateChecked(Height), TResult.CreateChecked(Depth));

	/// <summary>Converts each component, saturating at the destination type's limits.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Size3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateSaturating(Width), TResult.CreateSaturating(Height), TResult.CreateSaturating(Depth));

	/// <summary>Converts each component using the destination type's truncating conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Size3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateTruncating(Width), TResult.CreateTruncating(Height), TResult.CreateTruncating(Depth));
}