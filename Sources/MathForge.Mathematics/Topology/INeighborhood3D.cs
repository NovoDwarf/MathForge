using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

/// <summary>Defines relative cell offsets in an unbounded 3D grid.</summary>
public interface INeighborhood3D<T> where T : IBinaryInteger<T>, ISignedNumber<T>
{
	/// <summary>Gets relative coordinate offsets for the spatial neighborhood.</summary>
	public ReadOnlySpan<Point3<T>> Offsets3D { get; }

	/// <summary>Gets the number of spatial neighbor offsets.</summary>
	public int Count3D => Offsets3D.Length;

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public IEnumerable<Point3<T>> GetNeighbors(T x, T y, T z);

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	public IEnumerable<Point3<T>> GetNeighbors(Point3<T> coordinate)
		=> GetNeighbors(coordinate.X, coordinate.Y, coordinate.Z);

	/// <summary>Writes translated offsets in order, without allocating a result collection.</summary>
	/// <remarks>The destination must have space for Count3D cells. A short span is rejected before writes.
	/// Built-in neighborhoods use checked coordinates; arithmetic overflow may occur after partial writes.</remarks>
	public int GetNeighbors(Point3<T> coordinate, Span<Point3<T>> destination)
		=> NeighborhoodTranslation.Copy(Offsets3D, coordinate, destination);
}