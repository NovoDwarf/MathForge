using System.Numerics;
using MathForge.Numerics;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>
/// Vector math class
/// </summary>
public static class VectorUtils
{
	/// <summary>Tests which side of the directed clipping edge contains the point.</summary>
	/// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
	public static bool IsInside<TNumber>(
		TNumber pointX, TNumber pointY,
		TNumber edgePointX, TNumber edgePointY,
		TNumber edgeNormalX, TNumber edgeNormalY)
		where TNumber : INumber<TNumber>
	{
		var vx = pointX - edgePointX;
		var vy = pointY - edgePointY;

		return NumericUtils.GreaterThanOrEqual(Dot(vx, vy, edgeNormalX, edgeNormalY), TNumber.Zero);
	}

	/// <summary>Computes the intersection of the subject line with the clipping line.</summary>
	/// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
	public static (TNumber X, TNumber Y) ComputeIntersection<TNumber>(
		TNumber ax, TNumber ay,
		TNumber bx, TNumber by,
		TNumber edgePointX, TNumber edgePointY,
		TNumber edgeNormalX, TNumber edgeNormalY)
		where TNumber : INumber<TNumber>
	{
		var dx = bx - ax;
		var dy = by - ay;

		var ex = edgePointX - ax;
		var ey = edgePointY - ay;

		var t = Dot(ex, ey, edgeNormalX, edgeNormalY) / Dot(dx, dy, edgeNormalX, edgeNormalY);

		return (ax + t * dx, ay + t * dy);
	}

	#region 2D Vector Math

	/// <summary>Computes the sum of products of corresponding coordinates.</summary>
	/// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
	public static TNumber Dot<TNumber>(TNumber ax, TNumber ay, TNumber bx, TNumber by) where TNumber : INumber<TNumber> 
		=> ax * bx + ay * by;

	/// <summary>Computes the oriented cross product of the supplied vectors.</summary>
	/// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
	public static TNumber Cross<TNumber>(TNumber ax, TNumber ay, TNumber bx, TNumber by) where TNumber : INumber<TNumber> 
		=> ax * by - ay * bx;

	/// <summary>Returns the squared Euclidean separation without taking a square root.</summary>
	/// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
	public static TNumber DistanceSquared<TNumber>(TNumber ax, TNumber ay, TNumber bx, TNumber by) where TNumber : INumber<TNumber>
	{
		var dx = ax - bx;
		var dy = ay - by;

		return dx * dx + dy * dy;
	}

	#endregion

}