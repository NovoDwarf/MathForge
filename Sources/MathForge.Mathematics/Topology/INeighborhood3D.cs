using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

public interface INeighborhood3D<T>
	where T : IBinaryInteger<T>, ISignedNumber<T>
{
	public ReadOnlySpan<Point3<T>> Offsets3D { get; }

	public IEnumerable<Point3<T>> GetNeighbors(T x, T y, T z);

	public IEnumerable<Point3<T>> GetNeighbors(Point3<T> coordinate)
		=> GetNeighbors(coordinate.X, coordinate.Y, coordinate.Z);
}