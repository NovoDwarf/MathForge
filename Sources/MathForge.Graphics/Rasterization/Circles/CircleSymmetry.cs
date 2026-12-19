using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Graphics.Rasterization.Circles;

/// <summary>
/// Provides eightfold symmetry transformations
/// on a two-dimensional integer lattice.
/// </summary>
public static class CircleSymmetry
{
	/// <summary>
	/// Enumerates the distinct symmetric points around a center.
	/// </summary>
	public static IEnumerable<Point2<T>> Enumerate<T>(Point2<T> center, T x, T y) where T : IBinaryInteger<T>, ISignedNumber<T>
	{
		yield return new Point2<T>(checked(center.X + x), checked(center.Y + y));

		if (!T.IsZero(x))
			yield return new Point2<T>(checked(center.X - x), checked(center.Y + y));

		if (!T.IsZero(y))
		{
			yield return new Point2<T>(checked(center.X + x), checked(center.Y - y));

			if (!T.IsZero(x))
				yield return new Point2<T>(checked(center.X - x), checked(center.Y - y));
		}

		if (x == y)
			yield break;

		yield return new Point2<T>(checked(center.X + y), checked(center.Y + x));

		if (!T.IsZero(y))
			yield return new Point2<T>(checked(center.X - y), checked(center.Y + x));

		if (!T.IsZero(x))
		{
			yield return new Point2<T>(checked(center.X + y), checked(center.Y - x));

			if (!T.IsZero(y))
				yield return new Point2<T>(checked(center.X - y), checked(center.Y - x));
		}
	}
}
