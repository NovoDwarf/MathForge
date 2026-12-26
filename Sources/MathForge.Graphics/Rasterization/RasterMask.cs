using System.Collections;
using System.Numerics;
using JetBrains.Annotations;
using MathForge.Geometry.Primitives;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Rasterization;

/// <summary>
/// Represents a mutable bit mask over a rectangular raster.
/// </summary>
public sealed class RasterMask<T> where T : IBinaryInteger<T>
{
	private readonly BitArray _bits;
	private readonly int _stride;

	/// <summary>Creates a mask for the given raster dimensions.</summary>
	public RasterMask(Size2<T> size)
	{
		MathGuard.ThrowIfNegative(size.Width);
		MathGuard.ThrowIfNegative(size.Height);

		Size = size;

		_stride = int.CreateChecked(size.Width);

		var height = int.CreateChecked(size.Height);
		var length = checked(_stride * height);

		_bits = new BitArray(length);
	}

	/// <summary>The raster dimensions.</summary>
	public Size2<T> Size { get; }

	/// <summary>Checks whether a coordinate lies inside the raster.</summary>
	[Pure]
	public bool Contains(T x, T y)
		=> x >= T.Zero && y >= T.Zero && x < Size.Width && y < Size.Height;

	/// <summary>Gets or sets the state of a raster cell.</summary>
	public bool this[T x, T y]
	{
		get => _bits[GetIndex(x, y)];
		set => _bits[GetIndex(x, y)] = value;
	}

	/// <summary>
	/// Marks a previously unmarked cell and returns whether
	/// its state has changed.
	/// </summary>
	public bool TryMark(T x, T y)
	{
		var index = GetIndex(x, y);

		if (_bits[index])
			return false;

		_bits[index] = true;

		return true;
	}

	/// <summary>Clears all marked cells.</summary>
	public void Clear()
		=> _bits.SetAll(value: false);

	private int GetIndex(T x, T y)
	{
		if (!Contains(x, y))
			throw new ArgumentOutOfRangeException();

		return int.CreateChecked(y) * _stride + int.CreateChecked(x);
	}
}