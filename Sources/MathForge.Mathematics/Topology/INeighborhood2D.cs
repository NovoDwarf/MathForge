using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

public interface INeighborhood2D<T> where T : IBinaryInteger<T>, ISignedNumber<T>
{
	public ReadOnlySpan<Point2<T>> Offsets2D { get; }

	public IEnumerable<Point2<T>> GetNeighbors(T x, T y);

	public IEnumerable<Point2<T>> GetNeighbors(Point2<T> coordinate)
		=> GetNeighbors(coordinate.X, coordinate.Y);
}