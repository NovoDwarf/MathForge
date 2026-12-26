using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Stores 3 coordinates as 32-bit signed integers.</summary>
[Vector(3)]
public readonly partial record struct Int3
{
	/// <summary>Initializes the vector in coordinate order.</summary>
	public Int3(int x, int y, int z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	/// <summary>Gets the coordinate along the X axis.</summary>
	public int X { get; }
	/// <summary>Gets the coordinate along the Y axis.</summary>
	public int Y { get; }
	/// <summary>Gets the coordinate along the Z axis.</summary>
	public int Z { get; }
}