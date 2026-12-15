using System.Collections;
using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

public sealed class Polyline2<T> : IReadOnlyList<Point2<T>>
	where T : INumber<T>
{
	private readonly Point2<T>[] _points;

	public Polyline2(IEnumerable<Point2<T>> points)
	{
		ArgumentNullException.ThrowIfNull(points);

		_points = points.ToArray();

		foreach (var point in _points)
		{
			MathArgumentException.ThrowIfNotFinite(point.X);
			MathArgumentException.ThrowIfNotFinite(point.Y);
		}
	}
	
	private Polyline2(Point2<T>[] ownedPoints)
	{
		_points = ownedPoints;
	}

	public int Count => _points.Length;

	public int SegmentCount => Math.Max(0, Count - 1);

	public bool IsEmpty => Count == 0;

	public bool IsClosed => Count >= 2 && _points[0] == _points[^1];

	public Point2<T> this[int index] => _points[index];

	public Point2<T> Start => _points[0];

	public Point2<T> End => _points[^1];

	public ReadOnlySpan<Point2<T>> AsSpan() => _points;

	public Point2<T>[] ToArray() => _points.ToArray();

	public IEnumerator<Point2<T>> GetEnumerator()
		=> ((IEnumerable<Point2<T>>)_points).GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
		=> GetEnumerator();
	
	public Segment2<T> GetSegment(int index)
	{
		MathArgumentException.ThrowIfNegative(index);
		MathArgumentException.ThrowIfGreaterThanOrEqual(index, SegmentCount);

		return new Segment2<T>(_points[index], _points[index + 1]);
	}
	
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
	
	public Bounds2<T> GetBounds()
	{
		if (!TryGetBounds(out var bounds))
			throw new InvalidOperationException("An empty polyline has no bounds.");

		return bounds;
	}
	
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
	
	public Polyline2<T> Reverse()
	{
		if (Count <= 1)
			return this;

		var points = ToArray();

		Array.Reverse(points);

		return new Polyline2<T>(points);
	}
	
	public Polyline2<T> Close()
	{
		if (Count < 2 || IsClosed)
			return this;

		var points = new Point2<T>[checked(Count + 1)];

		_points.CopyTo(points, 0);

		points[^1] = _points[0];

		return new Polyline2<T>(points);
	}
	
	public Polyline2<T> Translate(T dx, T dy)
	{
		var points = new Point2<T>[Count];

		for (var i = 0; i < points.Length; i++)
		{
			var point = _points[i].OffsetChecked(dx, dy);

			MathArgumentException.ThrowIfNotFinite(point.X);
			MathArgumentException.ThrowIfNotFinite(point.Y);

			points[i] = point;
		}

		return new Polyline2<T>(points);
	}
	
	public Polyline2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
	{
		var points = new Point2<TResult>[Count];

		for (var i = 0; i < points.Length; i++)
		{
			var point = _points[i].ConvertChecked<TResult>();

			MathArgumentException.ThrowIfNotFinite(point.X);
			MathArgumentException.ThrowIfNotFinite(point.Y);

			points[i] = point;
		}

		return new Polyline2<TResult>(points);
	}
}