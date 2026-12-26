using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Stores 4 coordinates as single-precision values.</summary>
[Vector(4)]
public readonly partial record struct Float4
{
	/// <summary>Initializes the vector in coordinate order.</summary>
	public Float4(float x, float y, float z, float w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	/// <summary>Initializes the vector in coordinate order, narrowing each component to single precision.</summary>
	public Float4(double x, double y, double z, double w)
	{
		X = (float)x;
		Y = (float)y;
		Z = (float)z;
		W = (float)w;
	}

	/// <summary>Gets the coordinate along the X axis.</summary>
	public float X { get; }
	/// <summary>Gets the coordinate along the Y axis.</summary>
	public float Y { get; }
	/// <summary>Gets the coordinate along the Z axis.</summary>
	public float Z { get; }
	/// <summary>Gets the fourth vector component.</summary>
	public float W { get; }
}