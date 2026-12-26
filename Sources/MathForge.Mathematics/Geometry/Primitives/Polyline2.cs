using System.Collections;
using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

/// <summary>Stores an ordered chain of planar vertices joined by straight segments.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public sealed class Polyline2<T> : IReadOnlyList<Point2<T>>
	where T : INumber<T>
{
	private readonly Point2<T>[] _points;

	/// <summary>Copies the vertices in traversal order.</summary>
	public Polyline2(IEnumerable<Point2<T>> points)
	{
		MathGuard.ThrowIfNull(points);

		_points = points.ToArray();

		foreach (var point in _points)
		{
			MathGuard.ThrowIfNotFinite(point.X);
			MathGuard.ThrowIfNotFinite(point.Y);
		}
	}
	
	private Polyline2(Point2<T>[] ownedPoints)
	{
		_points = ownedPoints;
	}

	/// <summary>Gets the number of vertices, including any repeated closing vertex.</summary>
	public int Count => _points.Length;

	/// <summary>Gets the number of consecutive vertex pairs.</summary>
	public int SegmentCount => Math.Max(0, Count - 1);

	/// <summary>Indicates whether the chain has no vertices.</summary>
	public bool IsEmpty => Count == 0;

	/// <summary>Indicates whether the chain closes at its starting point.</summary>
	public bool IsClosed => Count >= 2 && _points[0] == _points[^1];

	/// <summary>Gets the vertex at the given zero-based index.</summary>
	public Point2<T> this[int index] => _points[index];

	/// <summary>Gets the first point in traversal order.</summary>
	public Point2<T> Start => _points[0];

	/// <summary>Gets the last point in traversal order.</summary>
	public Point2<T> End => _points[^1];

	/// <summary>Returns a read-only view of the ordered vertices.</summary>
	public ReadOnlySpan<Point2<T>> AsSpan() => _points;

	/// <summary>Copies the elements into an independent array.</summary>
	public Point2<T>[] ToArray() => _points.ToArray();

	/// <summary>Enumerates the vertices in traversal order.</summary>
	public IEnumerator<Point2<T>> GetEnumerator()
		=> ((IEnumerable<Point2<T>>)_points).GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
		=> GetEnumerator();
	
	/// <summary>Returns the segment joining a vertex to its successor.</summary>
	public Segment2<T> GetSegment(int index)
	{
		MathGuard.ThrowIfNegative(index);
		MathGuard.ThrowIfGreaterThanOrEqual(index, SegmentCount);

		return new Segment2<T>(_points[index], _points[index + 1]);
	}
	
	/// <summary>Returns whether the given index identifies a complete segment and writes it on success.</summary>
	public bool TryGetSegment(int index, out Segment2<T> segment)
	{
		if ((uint)index >= (uint)SegmentCount)
		{
			segment = default;
			return false;
		}

		segment = new Segment2<T>(_points[index], _points[index + 1]);
		return true;
	}
	
	/// <summary>Computes the axis-aligned bounds of the vertices.</summary>
	public Bounds2<T> GetBounds()
	{
		if (!TryGetBounds(out var bounds))
			throw new InvalidOperationException("An empty polyline has no bounds.");

		return bounds;
	}
	
	/// <summary>Attempts to compute bounds, returning false for an empty chain.</summary>
	public bool TryGetBounds(out Bounds2<T> bounds)
	{
		if (IsEmpty)
		{
			bounds = default;
			return false;
		}

		var minX = _points[0].X;
		var minY = _points[0].Y;

		var maxX = minX;
		var maxY = minY;

		for (var i = 1; i < _points.Length; i++)
		{
			var point = _points[i];

			minX = T.Min(minX, point.X);
			minY = T.Min(minY, point.Y);

			maxX = T.Max(maxX, point.X);
			maxY = T.Max(maxY, point.Y);
		}

		bounds = new Bounds2<T>(new Point2<T>(minX, minY), new Point2<T>(maxX, maxY));
		return true;
	}
	
	/// <summary>Returns the same geometry with the traversal direction reversed.</summary>
	public Polyline2<T> Reverse()
	{
		if (Count <= 1)
			return this;

		var points = ToArray();

		Array.Reverse(points);

		return new Polyline2<T>(points);
	}
	
	/// <summary>Returns a chain ending at its first vertex, avoiding a duplicate closing segment.</summary>
	public Polyline2<T> Close()
	{
		if (Count < 2 || IsClosed)
			return this;

		var points = new Point2<T>[checked(Count + 1)];

		_points.CopyTo(points, 0);

		points[^1] = _points[0];

		return new Polyline2<T>(points);
	}
	
	/// <summary>Returns a translated copy without changing its shape.</summary>
	public Polyline2<T> Translate(T dx, T dy)
	{
		var points = new Point2<T>[Count];

		for (var i = 0; i < points.Length; i++)
		{
			var point = _points[i].OffsetChecked(dx, dy);

			MathGuard.ThrowIfNotFinite(point.X);
			MathGuard.ThrowIfNotFinite(point.Y);

			points[i] = point;
		}

		return new Polyline2<T>(points);
	}
	
	/// <summary>Converts each component using checked numeric conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Polyline2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
	{
		var points = new Point2<TResult>[Count];

		for (var i = 0; i < points.Length; i++)
		{
			var point = _points[i].ConvertChecked<TResult>();

			MathGuard.ThrowIfNotFinite(point.X);
			MathGuard.ThrowIfNotFinite(point.Y);

			points[i] = point;
		}

		return new Polyline2<TResult>(points);
	}
}