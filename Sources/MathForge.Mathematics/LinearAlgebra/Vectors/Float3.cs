using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Stores 3 coordinates as single-precision values.</summary>
[Vector(3)]
public readonly partial record struct Float3
{
	/// <summary>Initializes the vector in coordinate order.</summary>
	public Float3(float x, float y, float z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	/// <summary>Initializes the vector in coordinate order, narrowing each component to single precision.</summary>
	public Float3(double x, double y, double z)
	{
		X = (float)x;
		Y = (float)y;
		Z = (float)z;
	}

	/// <summary>Gets the coordinate along the X axis.</summary>
	public float X { get; }
	/// <summary>Gets the coordinate along the Y axis.</summary>
	public float Y { get; }
	/// <summary>Gets the coordinate along the Z axis.</summary>
	public float Z { get; }
}