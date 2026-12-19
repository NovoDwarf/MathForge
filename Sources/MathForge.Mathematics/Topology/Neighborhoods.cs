using System.Numerics;

namespace MathForge.Topology;

public static class Neighborhoods
{
	public static VonNeumannNeighborhood<T> VonNeumann<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> VonNeumannNeighborhood<T>.Default;

	public static MooreNeighborhood<T> Moore<T>() where T : IBinaryInteger<T>, ISignedNumber<T>
		=> MooreNeighborhood<T>.Default;
}