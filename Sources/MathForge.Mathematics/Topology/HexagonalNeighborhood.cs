using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

/// <summary>Six neighbors on a hexagonal grid using axial (q, r) coordinates.</summary>
public sealed class HexagonalNeighborhood<T> : INeighborhood2D<T> where T : IBinaryInteger<T>, ISignedNumber<T>
{
	private static readonly Point2<T>[] Offsets =
	[
		new(T.One, T.Zero),
		new(T.One, -T.One),
		new(T.Zero, -T.One),
		new(-T.One, T.Zero),
		new(-T.One, T.One),
		new(T.Zero, T.One)
	];

	internal static HexagonalNeighborhood<T> Default { get; } = new();

	private HexagonalNeighborhood() { }

	/// <summary>Gets the number of planar neighbor offsets.</summary>
	public int Count2D => Offsets.Length;

	/// <summary>Gets relative coordinate offsets for the planar neighborhood.</summary>
	public ReadOnlySpan<Point2<T>> Offsets2D => Offsets;

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public IEnumerable<Point2<T>> GetNeighbors(T x, T y)
	{
		foreach (var offset in Offsets)
			yield return new Point2<T>(checked(x + offset.X), checked(y + offset.Y));
	}

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public IEnumerable<Point2<T>> GetNeighbors(Point2<T> coordinate)
		=> GetNeighbors(coordinate.X, coordinate.Y);

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public int GetNeighbors(Point2<T> coordinate, Span<Point2<T>> destination)
		=> NeighborhoodTranslation.Copy(Offsets2D, coordinate, destination);
}
