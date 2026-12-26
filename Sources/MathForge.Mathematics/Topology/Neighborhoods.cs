using System.Numerics;

namespace MathForge.Topology;

/// <summary>Provides standard grid neighborhoods for the selected coordinate type.</summary>
public static class Neighborhoods
{
	/// <summary>Selects neighbors one step away along a single axis.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static VonNeumannNeighborhood<T> VonNeumann<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> VonNeumannNeighborhood<T>.Default;

	/// <summary>Selects every adjacent cell, including diagonals.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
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

	/// <summary>Selects diagonal neighbors relative to the central cell.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static CrossDiagonalNeighborhood<T> CrossDiagonal<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> CrossDiagonalNeighborhood<T>.Default;

	/// <summary>Selects cells sharing a face or edge with the central cell.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static FaceEdgeNeighborhood<T> FaceEdge<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> FaceEdgeNeighborhood<T>.Default;

	/// <summary>Selects the six neighbors of a hexagonal grid cell.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static HexagonalNeighborhood<T> Hexagonal<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> HexagonalNeighborhood<T>.Default;
}
