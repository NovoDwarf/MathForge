using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Numerics.Exceptions;

namespace MathForge.Topology;

internal static class NeighborhoodTranslation
{
	internal static int Copy<T>(ReadOnlySpan<Point2<T>> offsets, Point2<T> coordinate, Span<Point2<T>> destination) where T : IBinaryInteger<T>, ISignedNumber<T>
	{
		MathGuard.ThrowIfLessThan(destination.Length, offsets.Length, nameof(destination));
		
		for (var index = 0; index < offsets.Length; index++)
		{
			var offset = offsets[index];
			destination[index] = coordinate.OffsetChecked(offset.X, offset.Y);
		}
		
		return offsets.Length;
	}

	internal static int Copy<T>(ReadOnlySpan<Point3<T>> offsets, Point3<T> coordinate, Span<Point3<T>> destination) where T : IBinaryInteger<T>, ISignedNumber<T>
	{
		MathGuard.ThrowIfLessThan(destination.Length, offsets.Length, nameof(destination));
		
		for (var index = 0; index < offsets.Length; index++)
		{
			var offset = offsets[index];
			destination[index] = coordinate.OffsetChecked(offset.X, offset.Y, offset.Z);
		}
		
		return offsets.Length;
	}
}
