using System.Numerics;

namespace MathForge.Topology;

public static class Neighborhoods
{
	public static VonNeumannNeighborhood<T> VonNeumann<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> VonNeumannNeighborhood<T>.Default;

	public static MooreNeighborhood<T> Moore<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> MooreNeighborhood<T>.Default;

	/// <summary>Chebyshev-distance neighborhood excluding the center.</summary>
	public static Neighborhood<T> Moore<T>(int radius) where T : IBinaryInteger<T>, ISignedNumber<T>
		=> radius == 1 ? Moore<T>() : new RadiusNeighborhood<T>(radius, NeighborhoodMetric.Chebyshev);

	/// <summary>Manhattan-distance neighborhood excluding the center.</summary>
	public static Neighborhood<T> VonNeumann<T>(int radius) where T : IBinaryInteger<T>, ISignedNumber<T>
		=> radius == 1 ? VonNeumann<T>() : new RadiusNeighborhood<T>(radius, NeighborhoodMetric.Manhattan);

	/// <summary>Euclidean disk (2D) or ball (3D), excluding the center.</summary>
	public static Neighborhood<T> Euclidean<T>(int radius) where T : IBinaryInteger<T>, ISignedNumber<T>
		=> radius == 1 ? VonNeumann<T>() : new RadiusNeighborhood<T>(radius, NeighborhoodMetric.Euclidean);

	public static CrossDiagonalNeighborhood<T> CrossDiagonal<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> CrossDiagonalNeighborhood<T>.Default;

	public static FaceEdgeNeighborhood<T> FaceEdge<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> FaceEdgeNeighborhood<T>.Default;

	public static HexagonalNeighborhood<T> Hexagonal<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> HexagonalNeighborhood<T>.Default;
}
