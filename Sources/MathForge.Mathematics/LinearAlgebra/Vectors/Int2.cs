using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Stores 2 coordinates as 32-bit signed integers.</summary>
[Vector(2)]
public readonly partial record struct Int2
{
	/// <summary>Initializes the vector in coordinate order.</summary>
	public Int2(int x, int y)
	{
		X = x;
		Y = y;
	}

	/// <summary>Gets the coordinate along the X axis.</summary>
	public int X { get; }
	/// <summary>Gets the coordinate along the Y axis.</summary>
	public int Y { get; }
}