using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Stores 4 coordinates as 32-bit signed integers.</summary>
[Vector(4)]
public readonly partial record struct Int4
{
	/// <summary>Initializes the vector in coordinate order.</summary>
	public Int4(int x, int y, int z, int w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	/// <summary>Gets the coordinate along the X axis.</summary>
	public int X { get; }
	/// <summary>Gets the coordinate along the Y axis.</summary>
	public int Y { get; }
	/// <summary>Gets the coordinate along the Z axis.</summary>
	public int Z { get; }
	/// <summary>Gets the fourth vector component.</summary>
	public int W { get; }
}