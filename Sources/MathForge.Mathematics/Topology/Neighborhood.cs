using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

/// <summary>Provides shared traversal over relative grid offsets.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public abstract class Neighborhood<T> : INeighborhood2D<T>, INeighborhood3D<T>
	where T : IBinaryInteger<T>, ISignedNumber<T>
{
	/// <summary>Gets the number of planar neighbor offsets.</summary>
	public int Count2D => Offsets2D.Length;

	/// <summary>Gets the number of spatial neighbor offsets.</summary>
	public int Count3D => Offsets3D.Length;

	/// <summary>Gets relative coordinate offsets for the planar neighborhood.</summary>
	public abstract ReadOnlySpan<Point2<T>> Offsets2D { get; }

	/// <summary>Gets relative coordinate offsets for the spatial neighborhood.</summary>
	public abstract ReadOnlySpan<Point3<T>> Offsets3D { get; }

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public IEnumerable<Point2<T>> GetNeighbors(Point2<T> coordinate)
		=> GetNeighbors(coordinate.X, coordinate.Y);

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public IEnumerable<Point3<T>> GetNeighbors(Point3<T> coordinate)
		=> GetNeighbors(coordinate.X, coordinate.Y, coordinate.Z);

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public IEnumerable<Point2<T>> GetNeighbors(T x, T y)
	{
		var count = Count2D;
		for (var index = 0; index < count; index++)
		{
			var offset = Offsets2D[index];

			yield return new Point2<T>(checked(x + offset.X), checked(y + offset.Y));
		}
	}

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public IEnumerable<Point3<T>> GetNeighbors(T x, T y, T z)
	{
		var count = Count3D;
		for (var index = 0; index < count; index++)
		{
			var offset = Offsets3D[index];

			yield return new Point3<T>(checked(x + offset.X), checked(y + offset.Y), checked(z + offset.Z));
		}
	}

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public int GetNeighbors(Point2<T> coordinate, Span<Point2<T>> destination)
		=> NeighborhoodTranslation.Copy(Offsets2D, coordinate, destination);

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public int GetNeighbors(Point3<T> coordinate, Span<Point3<T>> destination)
		=> NeighborhoodTranslation.Copy(Offsets3D, coordinate, destination);
}
