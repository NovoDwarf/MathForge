using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Stores 2 coordinates as single-precision values.</summary>
[Vector(2)]
public readonly partial record struct Float2
{
	/// <summary>Initializes the vector in coordinate order.</summary>
	public Float2(float x, float y)
	{
		X = x;
		Y = y;
	}

	/// <summary>Initializes the vector in coordinate order, narrowing each component to single precision.</summary>
	public Float2(double x, double y)
	{
		X = (float)x;
		Y = (float)y;
	}

	/// <summary>Gets the coordinate along the X axis.</summary>
	public float X { get; }
	/// <summary>Gets the coordinate along the Y axis.</summary>
	public float Y { get; }

	/// <summary>Returns the vector rotated in the plane.</summary>
	public static Float2 Rotate(Float2 v, float angle)
	{
		var cos = MathF.Cos(angle);
		var sin = MathF.Sin(angle);

		return new Float2(v.X * cos - v.Y * sin, v.Y * cos + v.X * sin);
	}

	/// <summary>Tests which side of the directed clipping edge contains the point.</summary>
	public static bool IsInside(Float2 point, Float2 edgePoint, Float2 edgeNormal)
	{
		return VectorUtils.IsInside(point.X, point.Y, edgePoint.X, edgePoint.Y, edgeNormal.X, edgeNormal.Y);
	}

	/// <summary>Computes the intersection of the subject line with the clipping line.</summary>
	public static Float2 ComputeIntersection(Float2 a, Float2 b, Float2 edgePoint, Float2 edgeNormal)
	{
		var coords = VectorUtils.ComputeIntersection(a.X, a.Y, b.X, b.Y, edgePoint.X, edgePoint.Y, edgeNormal.X, edgeNormal.Y);

		return new Float2(coords.X, coords.Y);
	}
}