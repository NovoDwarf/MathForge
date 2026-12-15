using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Topology;

public sealed class VonNeumannNeighborhood<T> : Neighborhood<T> where T : IBinaryInteger<T>, ISignedNumber<T>
{
	private static readonly T Zero = T.Zero;
	private static readonly T One = T.One;
	private static readonly T NegativeOne = -T.One;

	private static readonly Point2<T>[] OffsetsInternal2D =
	[
		new(Zero, NegativeOne),
		new(NegativeOne, Zero),
		new(One, Zero),
		new(Zero, One)
	];

	private static readonly Point3<T>[] OffsetsInternal3D =
	[
		new(Zero, Zero, NegativeOne),
		new(Zero, Zero, One),
		new(Zero, NegativeOne, Zero),
		new(Zero, One, Zero),
		new(NegativeOne, Zero, Zero),
		new(One, Zero, Zero)
	];

	internal static VonNeumannNeighborhood<T> Default { get; } = new();

	private VonNeumannNeighborhood() { }

	public override ReadOnlySpan<Point2<T>> Offsets2D => OffsetsInternal2D;

	public override ReadOnlySpan<Point3<T>> Offsets3D => OffsetsInternal3D;
}