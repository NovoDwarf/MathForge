using System.Numerics;
using MathForge.Geometry.Intersections;
using MathForge.Geometry.Polygons;
using MathForge.Geometry.Predicates;
using MathForge.Geometry.Primitives;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Clipping.Polygons;

/// <summary>
/// Clips simple polygon contours using the Weiler–Atherton algorithm.
/// </summary>
/// <remarks>
/// Supports disconnected intersection contours.
/// Degenerate intersections require additional handling.
/// </remarks>
public sealed class WeilerAthertonClipper<T> : IPolygonClipper<T> where T : IFloatingPointIeee754<T>
{
	private WeilerAthertonClipper() { }

	/// <summary>Gets the shared default implementation.</summary>
	public static WeilerAthertonClipper<T> Default { get; } = new();

	/// <inheritdoc />
	public IEnumerable<IReadOnlyList<Point2<T>>> Clip(IReadOnlyList<Point2<T>> polygon, Rect2<T> clipRegion)
	{
		ClippingMath.ValidateRectangle(clipRegion);

		if (NumericUtils.AreEqual(clipRegion.MinX, clipRegion.MaxX) || NumericUtils.AreEqual(clipRegion.MinY, clipRegion.MaxY))
			return [];
		
		Point2<T>[] clipPolygon =
		[
			new(clipRegion.MinX, clipRegion.MinY),
			new(clipRegion.MaxX, clipRegion.MinY),
			new(clipRegion.MaxX, clipRegion.MaxY),
			new(clipRegion.MinX, clipRegion.MaxY)
		];

		return Clip(polygon, clipPolygon);
	}

	/// <summary>
	/// Clips a simple polygon against another simple polygon.
	/// </summary>
	public IEnumerable<IReadOnlyList<Point2<T>>> Clip(IReadOnlyList<Point2<T>> polygon, IReadOnlyList<Point2<T>> clipPolygon)
	{
		MathGuard.ThrowIfNull(polygon);
		MathGuard.ThrowIfNull(clipPolygon);

		var subject = Normalize(polygon);
		var clip = Normalize(clipPolygon);

		if (subject.Count < 3 || clip.Count < 3)
			return [];

		var subjectVertices = CreateVertexList(subject);
		var clipVertices = CreateVertexList(clip);
		var intersectionCount = InsertIntersections(subjectVertices, clipVertices);

		if (intersectionCount == 0)
			return ResolveContainment(subject, clip);

		MarkEntryExit(subjectVertices, clip);
		MarkEntryExit(clipVertices, subject);

		return GenerateContours(subjectVertices, subject.Count + clip.Count + 2L * intersectionCount);
	}

	#region Normalization

	private static List<Point2<T>> Normalize(IReadOnlyList<Point2<T>> polygon)
	{
		var result = new List<Point2<T>>(polygon.Count);

		foreach (var point in polygon)
		{
			MathGuard.ThrowIfNotFinite(point.X, MathGuardExceptionKind.Argument, nameof(polygon), "Polygon coordinates must be finite.");
			MathGuard.ThrowIfNotFinite(point.Y, MathGuardExceptionKind.Argument, nameof(polygon), "Polygon coordinates must be finite.");
			
			if (result.Count == 0 || !result[^1].Equals(point)) 
				result.Add(point);
		}

		if (result.Count > 1 && result[0].Equals(result[^1]))
			result.RemoveAt(result.Count - 1);
		
		if (result.Count < 3)
			return [];

		var orientation = PolygonMath.GetOrientation(result);

		switch (orientation)
		{
			case Orientation.Collinear: return [];
			case Orientation.Clockwise: result.Reverse(); break;
		}

		return result;
	}

	#endregion

	#region Vertex Lists

	private static Vertex[] CreateVertexList(IReadOnlyList<Point2<T>> polygon)
	{
		var vertices = new Vertex[polygon.Count];

		for (var i = 0; i < vertices.Length; i++)
			vertices[i] = new Vertex(polygon[i]);

		for (var i = 0; i < vertices.Length; i++)
			vertices[i].Next = vertices[(i + 1) % vertices.Length];
		
		return vertices;
	}

	private static IEnumerable<Vertex> EnumerateVertices(Vertex[] vertices)
	{
		if (vertices.Length == 0)
			yield break;

		var first = vertices[0];
		var current = first;

		do
		{
			yield return current;

			current = current.Next;
		}
		while (!ReferenceEquals(current, first));
	}

	#endregion

	#region Intersections

	private static int InsertIntersections(Vertex[] subject, Vertex[] clip)
	{
		var subjectBuckets = new List<Vertex>?[subject.Length];
		var clipBuckets = new List<Vertex>?[clip.Length];

		var count = 0;

		for (var i = 0; i < subject.Length; i++)
		{
			var subjectSegment = new Segment2<T>(subject[i].Position, subject[(i + 1) % subject.Length].Position);

			for (var j = 0; j < clip.Length; j++)
			{
				var clipSegment = new Segment2<T>(clip[j].Position, clip[(j + 1) % clip.Length].Position);

				if (!SegmentIntersections.TryCross(subjectSegment, clipSegment, out var crossing))
					continue;
				
				var first = new Vertex(crossing.Position) { Parameter = crossing.FirstParameter };
				var second = new Vertex(crossing.Position) { Parameter = crossing.SecondParameter };

				first.Corresponding = second;
				second.Corresponding = first;

				(subjectBuckets[i] ??= []).Add(first);
				(clipBuckets[j] ??= []).Add(second);

				count = checked(count + 1);
			}
		}

		InsertSorted(subject, subjectBuckets);
		InsertSorted(clip, clipBuckets);

		return count;
	}

	private static void InsertSorted(Vertex[] vertices, List<Vertex>?[] buckets)
	{
		for (var i = 0; i < vertices.Length; i++)
		{
			var intersections = buckets[i];

			if (intersections is null)
				continue;

			intersections.Sort(static (a, b) =>
				a.Parameter.CompareTo(b.Parameter));

			var current = vertices[i];
			var end = vertices[(i + 1) % vertices.Length];

			foreach (var intersection in intersections)
			{
				current.Next = intersection;
				current = intersection;
			}

			current.Next = end;
		}
	}

	#endregion

	#region Entry and Exit Classification

	private static void MarkEntryExit(Vertex[] vertices, IReadOnlyList<Point2<T>> otherPolygon)
	{
		var location = PointInPolygon.Classify(vertices[0].Position, otherPolygon);

		if (location == PointLocation.Boundary)
			throw new NotSupportedException("Boundary contacts require degenerate intersection handling.");

		var inside = location == PointLocation.Inside;

		foreach (var vertex in EnumerateVertices(vertices))
		{
			if (!vertex.IsIntersection)
				continue;

			vertex.IsEntry = !inside;

			inside = !inside;
		}
	}

	#endregion

	#region Containment

	private static IEnumerable<IReadOnlyList<Point2<T>>> ResolveContainment(IReadOnlyList<Point2<T>> subject, IReadOnlyList<Point2<T>> clip)
	{
		if (IsContained(subject, clip))
			return [subject];

		if (IsContained(clip, subject))
			return [clip];

		return [];
	}

	private static bool IsContained(IReadOnlyList<Point2<T>> polygon, IReadOnlyList<Point2<T>> container)
	{
		foreach (var point in polygon)
		{
			if (PointInPolygon.Classify(point, container) == PointLocation.Outside)
				return false;
		}

		return true;
	}

	#endregion

	#region Contour Generation

	private static IEnumerable<IReadOnlyList<Point2<T>>> GenerateContours(Vertex[] subject, long vertexCount)
	{
		foreach (var start in EnumerateVertices(subject))
		{
			if (!start.IsIntersection || !start.IsEntry || start.Visited)
				continue;
			
			var contour = TraceContour(start, vertexCount);

			if (contour.Count >= 3 && PolygonMath.GetOrientation(contour) != Orientation.Collinear)
				yield return contour;
		}
	}

	private static List<Point2<T>> TraceContour(Vertex start, long vertexCount)
	{
		var contour = new List<Point2<T>>();
		var current = start;

		for (long step = 0; step < vertexCount; step++)
		{
			if (current.Visited)
				throw new InvalidOperationException("An invalid polygon traversal cycle was detected.");
			
			AddDistinct(contour, current.Position);

			current.Visited = true;

			if (current.IsIntersection)
			{
				var corresponding = current.Corresponding!;

				corresponding.Visited = true;
				
				if (!current.IsEntry)
					current = corresponding;
			}

			current = current.Next;

			if (!ReferenceEquals(current, start) && !ReferenceEquals(current, start.Corresponding))
				continue;
			
			if (contour.Count > 1 && contour[0].Equals(contour[^1]))
				contour.RemoveAt(contour.Count - 1);
			
			return contour;
		}

		throw new InvalidOperationException("The polygon traversal did not close.");
	}

	private static void AddDistinct(List<Point2<T>> contour, Point2<T> point)
	{
		if (contour.Count == 0 || !contour[^1].Equals(point))
			contour.Add(point);
	}

	#endregion

	#region Internal Types

	private sealed class Vertex(Point2<T> position)
	{
		public Point2<T> Position { get; } = position;

		public T Parameter { get; init; } = T.Zero;

		public Vertex Next { get; set; } = null!;

		public Vertex? Corresponding { get; set; }

		public bool IsIntersection => Corresponding is not null;

		public bool IsEntry { get; set; }

		public bool Visited { get; set; }
	}

	#endregion
}