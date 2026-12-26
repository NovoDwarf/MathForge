using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

/// <summary>Selects every adjacent cell, including diagonals.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public sealed class MooreNeighborhood<T> : Neighborhood<T> where T : IBinaryInteger<T>, ISignedNumber<T>
{
	private static readonly Point2<T>[] OffsetsInternal2D = CreateOffsets2D();
	private static readonly Point3<T>[] OffsetsInternal3D = CreateOffsets3D();

	internal static MooreNeighborhood<T> Default { get; } = new();

	private MooreNeighborhood() { }

	/// <summary>Gets relative coordinate offsets for the planar neighborhood.</summary>
	public override ReadOnlySpan<Point2<T>> Offsets2D => OffsetsInternal2D;
	
	/// <summary>Gets relative coordinate offsets for the spatial neighborhood.</summary>
	public override ReadOnlySpan<Point3<T>> Offsets3D => OffsetsInternal3D;

	private static Point2<T>[] CreateOffsets2D()
	{
		var offsets = new Point2<T>[8];
		var index = 0;

		for (var y = -1; y <= 1; y++)
		for (var x = -1; x <= 1; x++)
		{
			if (x == 0 && y == 0)
				continue;

			offsets[index++] = new Point2<T>(T.CreateChecked(x), T.CreateChecked(y));
		}

		return offsets;
	}

	private static Point3<T>[] CreateOffsets3D()
	{
		var offsets = new Point3<T>[26];
		var index = 0;

		for (var z = -1; z <= 1; z++)
		for (var y = -1; y <= 1; y++)
		for (var x = -1; x <= 1; x++)
		{
			if (x == 0 && y == 0 && z == 0)
				continue;

			offsets[index++] = new Point3<T>(T.CreateChecked(x), T.CreateChecked(y), T.CreateChecked(z));
		}

		return offsets;
	}
}