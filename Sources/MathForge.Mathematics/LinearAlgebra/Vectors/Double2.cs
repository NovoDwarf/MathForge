using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Stores 2 coordinates as double-precision values.</summary>
[Vector(2)]
public readonly partial record struct Double2
{
	/// <summary>Initializes the vector in coordinate order.</summary>
	public Double2(double x, double y)
	{
		X = x;
		Y = y;
	}

	/// <summary>Gets the coordinate along the X axis.</summary>
	public double X { get; }
	/// <summary>Gets the coordinate along the Y axis.</summary>
	public double Y { get; }

}