using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

/// <summary>Eight adjacent cells in 2D and eighteen face- or edge-adjacent cells in 3D.</summary>
public sealed class FaceEdgeNeighborhood<T> : Neighborhood<T> where T : IBinaryInteger<T>, ISignedNumber<T>
{
	private static readonly Point3<T>[] Offsets = CreateOffsets();

	internal static FaceEdgeNeighborhood<T> Default { get; } = new();

	private FaceEdgeNeighborhood() { }

	/// <summary>Gets relative coordinate offsets for the planar neighborhood.</summary>
	public override ReadOnlySpan<Point2<T>> Offsets2D => MooreNeighborhood<T>.Default.Offsets2D;

	/// <summary>Gets relative coordinate offsets for the spatial neighborhood.</summary>
	public override ReadOnlySpan<Point3<T>> Offsets3D => Offsets;

	private static Point3<T>[] CreateOffsets()
	{
		var offsets = new Point3<T>[18];
		var index = 0;
		
		foreach (var point in MooreNeighborhood<T>.Default.Offsets3D)
		{
			if (point.X == T.Zero || point.Y == T.Zero || point.Z == T.Zero)
				offsets[index++] = point;
		}
		
		return offsets;
	}
}
