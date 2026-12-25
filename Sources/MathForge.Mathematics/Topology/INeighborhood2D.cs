using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

/// <summary>Defines relative cell offsets in an unbounded 2D grid.</summary>
public interface INeighborhood2D<T> where T : IBinaryInteger<T>, ISignedNumber<T>
{
	public ReadOnlySpan<Point2<T>> Offsets2D { get; }

	public int Count2D => Offsets2D.Length;

	public IEnumerable<Point2<T>> GetNeighbors(T x, T y);

	public IEnumerable<Point2<T>> GetNeighbors(Point2<T> coordinate)
		=> GetNeighbors(coordinate.X, coordinate.Y);

	/// <summary>Writes translated offsets in order, without allocating a result collection.</summary>
	/// <remarks>The destination must have space for Count2D cells. A short span is rejected before writes.
	/// Built-in neighborhoods use checked coordinates; arithmetic overflow may occur after partial writes.</remarks>
	public int GetNeighbors(Point2<T> coordinate, Span<Point2<T>> destination)
		=> NeighborhoodTranslation.Copy(Offsets2D, coordinate, destination);
}