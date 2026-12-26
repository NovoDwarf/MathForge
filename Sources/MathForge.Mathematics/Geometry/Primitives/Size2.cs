using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

/// <summary>Provides numeric factories for unit and zero extents in 2 dimensions.</summary>
public static class Size2
{
	/// <summary>Returns a value with all components set to zero.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Size2<T> Zero<T>() where T : INumber<T>
		=> new(T.Zero, T.Zero);

	/// <summary>Returns a value with all components set to one.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Size2<T> One<T>() where T : INumber<T>
		=> new(T.One, T.One);
}

/// <summary>Stores the nonnegative extents of an axis-aligned region.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public readonly record struct Size2<T> where T : INumber<T>
{
	/// <summary>Sets the width and height.</summary>
	public Size2(T width, T height)
	{
		MathGuard.ThrowIfNegative(width);
		MathGuard.ThrowIfNegative(height);
		MathGuard.ThrowIfNotFinite(width);
		MathGuard.ThrowIfNotFinite(height);

		Width = width;
		Height = height;
	}

	/// <summary>Gets the horizontal extent.</summary>
	public T Width { get; }

	/// <summary>Gets the vertical extent.</summary>
	public T Height { get; }
	
	/// <summary>Gets the smallest extent.</summary>
	public T MinDimension => T.Min(Width, Height);

	/// <summary>Gets the largest extent.</summary>
	public T MaxDimension => T.Max(Width, Height);

	/// <summary>Gets the product of width and height.</summary>
	public T Area => checked(Width * Height);
	
	/// <summary>Indicates whether width and height are equal.</summary>
	public bool IsSquare => NumericUtils.AreEqual(Width, Height);
	
	/// <summary>Indicates whether the region contains no points.</summary>
	public bool IsEmpty => NumericUtils.AreEqual(Width, T.Zero) || NumericUtils.AreEqual(Height, T.Zero);
	
	/// <summary>Copies the components to the output parameters in declaration order.</summary>
	public void Deconstruct(out T width, out T height)
	{
		width = Width;
		height = Height;
	}
	
	/// <summary>Exchanges the width and height.</summary>
	public Size2<T> Transpose() 
		=> new(Height, Width);
	
	/// <summary>Converts each component using checked numeric conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Size2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateChecked(Width), TResult.CreateChecked(Height));

	/// <summary>Converts each component, saturating at the destination type's limits.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Size2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateSaturating(Width), TResult.CreateSaturating(Height));

	/// <summary>Converts each component using the destination type's truncating conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Size2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(TResult.CreateTruncating(Width), TResult.CreateTruncating(Height));
}