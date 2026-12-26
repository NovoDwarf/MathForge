using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Numerics.Exceptions;

namespace MathForge.Topology;

internal enum NeighborhoodMetric
{
	Chebyshev,
	Manhattan,
	Euclidean
}

internal sealed class RadiusNeighborhood<T> : Neighborhood<T> where T : IBinaryInteger<T>, ISignedNumber<T>
{
	private readonly Lazy<Point2<T>[]> _offsets2D;
	private readonly Lazy<Point3<T>[]> _offsets3D;

	internal RadiusNeighborhood(int radius, NeighborhoodMetric metric)
	{
		MathGuard.ThrowIfNegative(radius);
		
		var side = 2L * radius + 1;

		MathGuard.ThrowIfGreaterThan(side, Array.MaxLength);
		MathGuard.ThrowIfGreaterThan(side * side, Array.MaxLength / side);
		
		_ = T.CreateChecked(radius);
		
		_offsets2D = new Lazy<Point2<T>[]>(() => Create2D(radius, metric));
		_offsets3D = new Lazy<Point3<T>[]>(() => Create3D(radius, metric));
	}

	public override ReadOnlySpan<Point2<T>> Offsets2D => _offsets2D.Value;

	public override ReadOnlySpan<Point3<T>> Offsets3D => _offsets3D.Value;

	private static Point2<T>[] Create2D(int radius, NeighborhoodMetric metric)
	{
		var count = 0;
		for (var y = -radius; y <= radius; y++)
		{
			var limit = XLimit(radius, y, 0, metric);
			if (limit >= 0)
				count += 2 * limit + 1;
		}
		var offsets = new Point2<T>[count - 1];
		var index = 0;

		for (var y = -radius; y <= radius; y++)
		{
			var limit = XLimit(radius, y, 0, metric);
			
			for (var x = -limit; x <= limit; x++)
			{
				if (x != 0 || y != 0)
					offsets[index++] = new Point2<T>(T.CreateChecked(x), T.CreateChecked(y));
			}
		}

		return offsets;
	}

	private static Point3<T>[] Create3D(int radius, NeighborhoodMetric metric)
	{
		var count = 0;
		
		for (var z = -radius; z <= radius; z++)
		for (var y = -radius; y <= radius; y++)
		{
			var limit = XLimit(radius, y, z, metric);
			if (limit >= 0)
				count += 2 * limit + 1;
		}
		
		var offsets = new Point3<T>[count - 1];
		var index = 0;

		for (var z = -radius; z <= radius; z++)
		for (var y = -radius; y <= radius; y++)
		{
			var limit = XLimit(radius, y, z, metric);
			
			for (var x = -limit; x <= limit; x++)
			{
				if (x != 0 || y != 0 || z != 0)
					offsets[index++] = new Point3<T>(T.CreateChecked(x), T.CreateChecked(y), T.CreateChecked(z));
			}
		}

		return offsets;
	}

	private static int XLimit(int radius, int y, int z, NeighborhoodMetric metric)
	{
		switch (metric)
		{
			case NeighborhoodMetric.Chebyshev: return radius;
			case NeighborhoodMetric.Manhattan: return radius - Math.Abs(y) - Math.Abs(z);
			default:
			{
				var remaining = radius * radius - y * y - z * z;
				return remaining < 0 ? -1 : (int)Math.Sqrt(remaining);
			}
		}
	}
}
