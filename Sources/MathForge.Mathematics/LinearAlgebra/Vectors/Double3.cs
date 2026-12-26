using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Stores 3 coordinates as double-precision values.</summary>
[Vector(3)]
public readonly partial record struct Double3
{
	/// <summary>Initializes the vector in coordinate order.</summary>
	public Double3(double x, double y, double z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	/// <summary>Gets the coordinate along the X axis.</summary>
	public double X { get; }
	/// <summary>Gets the coordinate along the Y axis.</summary>
	public double Y { get; }
	/// <summary>Gets the coordinate along the Z axis.</summary>
	public double Z { get; }
}