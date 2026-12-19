using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

public abstract class Neighborhood<T> : INeighborhood2D<T>, INeighborhood3D<T>
	where T : IBinaryInteger<T>, ISignedNumber<T>
{
	public abstract ReadOnlySpan<Point2<T>> Offsets2D { get; }

	public abstract ReadOnlySpan<Point3<T>> Offsets3D { get; }
	
	public IEnumerable<Point2<T>> GetNeighbors(Point2<T> coordinate) 
		=> GetNeighbors(coordinate.X, coordinate.Y);
	
	public IEnumerable<Point3<T>> GetNeighbors(Point3<T> coordinate) 
		=> GetNeighbors(coordinate.X, coordinate.Y, coordinate.Z);
	
	public IEnumerable<Point2<T>> GetNeighbors(T x, T y)
	{
		for (var i = 0; i < Offsets2D.Length; i++)
		{
			var offset = Offsets2D[i];

			yield return new Point2<T>(x + offset.X, y + offset.Y);
		}
	}
	
	public IEnumerable<Point3<T>> GetNeighbors(T x, T y, T z)
	{
		for (var i = 0; i < Offsets3D.Length; i++)
		{
			var offset = Offsets3D[i];

			yield return new Point3<T>(x + offset.X, y + offset.Y, z + offset.Z);
		}
	}
}