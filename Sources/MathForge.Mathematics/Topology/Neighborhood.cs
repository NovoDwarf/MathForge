using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

public abstract class Neighborhood<T> : INeighborhood2D<T>, INeighborhood3D<T>
	where T : IBinaryInteger<T>, ISignedNumber<T>
{
	public int Count2D => Offsets2D.Length;

	public int Count3D => Offsets3D.Length;

	public abstract ReadOnlySpan<Point2<T>> Offsets2D { get; }

	public abstract ReadOnlySpan<Point3<T>> Offsets3D { get; }

	public IEnumerable<Point2<T>> GetNeighbors(Point2<T> coordinate)
		=> GetNeighbors(coordinate.X, coordinate.Y);

	public IEnumerable<Point3<T>> GetNeighbors(Point3<T> coordinate)
		=> GetNeighbors(coordinate.X, coordinate.Y, coordinate.Z);

	public IEnumerable<Point2<T>> GetNeighbors(T x, T y)
	{
		var count = Count2D;
		for (var index = 0; index < count; index++)
		{
			var offset = Offsets2D[index];

			yield return new Point2<T>(checked(x + offset.X), checked(y + offset.Y));
		}
	}

	public IEnumerable<Point3<T>> GetNeighbors(T x, T y, T z)
	{
		var count = Count3D;
		for (var index = 0; index < count; index++)
		{
			var offset = Offsets3D[index];

			yield return new Point3<T>(checked(x + offset.X), checked(y + offset.Y), checked(z + offset.Z));
		}
	}

	public int GetNeighbors(Point2<T> coordinate, Span<Point2<T>> destination)
		=> NeighborhoodTranslation.Copy(Offsets2D, coordinate, destination);

	public int GetNeighbors(Point3<T> coordinate, Span<Point3<T>> destination)
		=> NeighborhoodTranslation.Copy(Offsets3D, coordinate, destination);
}
