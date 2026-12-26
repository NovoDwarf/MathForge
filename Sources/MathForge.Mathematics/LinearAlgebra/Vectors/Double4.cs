using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Stores 4 coordinates as double-precision values.</summary>
[Vector(4)]
public readonly partial record struct Double4
{
	/// <summary>Initializes the vector in coordinate order.</summary>
	public Double4(double x, double y, double z, double w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	/// <summary>Gets the coordinate along the X axis.</summary>
	public double X { get; }
	/// <summary>Gets the coordinate along the Y axis.</summary>
	public double Y { get; }
	/// <summary>Gets the coordinate along the Z axis.</summary>
	public double Z { get; }
	/// <summary>Gets the fourth vector component.</summary>
	public double W { get; }
}