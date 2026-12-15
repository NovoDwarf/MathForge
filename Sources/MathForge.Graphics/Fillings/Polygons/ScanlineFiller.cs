using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Drawings.Abstractions.Fillers;
using Float3 = MathForge.LinearAlgebra.Vectors.Float3;
using System.Runtime.InteropServices;
using MathForge.Graphics.Colors;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Drawings.Fillers;

/// <summary>
/// Rasterizes polygon interiors using an active edge table
/// and the even-odd filling rule.
/// </summary>
public sealed class ScanlineFiller<TInput, TCoordinate, TCoverage> :
	IPolygonFiller<TInput, TCoordinate, TCoverage>
	where TInput : IFloatingPointIeee754<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	private ScanlineFiller() { }

	public static ScanlineFiller<TInput, TCoordinate, TCoverage>
		Default { get; } = new();

	/// <inheritdoc />
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Fill(IReadOnlyList<Point2<TInput>> polygon, Size2<TCoordinate> size)
	{
		ArgumentNullException.ThrowIfNull(polygon);

		MathArgumentException.ThrowIfNegative(size.Width);
		MathArgumentException.ThrowIfNegative(size.Height);

		if (polygon.Count < 3)
			yield break;

		if (TCoordinate.IsZero(size.Width) || TCoordinate.IsZero(size.Height))
			yield break;
		
		var width = TInput.CreateChecked(size.Width);
		var height = TInput.CreateChecked(size.Height);

		MathArgumentException.ThrowIfNotFinite(width);
		MathArgumentException.ThrowIfNotFinite(height);

		var edgeTable = BuildEdgeTable(polygon, height);

		if (edgeTable.Count == 0)
			yield break;

		var activeEdges = new List<Edge>();
		var edgeIndex = 0;

		var half = Fractions<TInput>.Half;
		var one = TCoordinate.One;

		var y = edgeTable[0].YStart;

		while (y < size.Height)
		{
			activeEdges.RemoveAll(edge => edge.YEnd <= y);

			while (edgeIndex < edgeTable.Count && edgeTable[edgeIndex].YStart == y)
				activeEdges.Add(edgeTable[edgeIndex++]);
			
			if (activeEdges.Count == 0)
			{
				if (edgeIndex >= edgeTable.Count)
					yield break;

				y = edgeTable[edgeIndex].YStart;

				continue;
			}

			activeEdges.Sort(static (a, b) => a.X.CompareTo(b.X));

			for (var i = 0; i + 1 < activeEdges.Count; i += 2)
			{
				var left = activeEdges[i].X;
				var right = activeEdges[i + 1].X;

				var xStart = TInput.Clamp(TInput.Ceiling(left - half), TInput.Zero, width);
				var xEnd = TInput.Clamp(TInput.Ceiling(right - half), TInput.Zero, width);

				var start = TCoordinate.CreateChecked(xStart);
				var end = TCoordinate.CreateChecked(xEnd);

				for (var x = start; x < end; x += one)
					yield return new(x, y, TCoverage.One);
			}

			for (var i = 0; i < activeEdges.Count; i++)
			{
				var edge = activeEdges[i];

				edge.X += edge.InverseSlope;

				activeEdges[i] = edge;
			}

			y += one;
		}
	}

	private static List<Edge> BuildEdgeTable(IReadOnlyList<Point2<TInput>> polygon, TInput height)
	{
		var edges = new List<Edge>(polygon.Count);
		var half = Fractions<TInput>.Half;

		foreach (var point in polygon)
		{
			MathArgumentException.ThrowIfNotFinite(point.X);
			MathArgumentException.ThrowIfNotFinite(point.Y);
		}

		for (var i = 0; i < polygon.Count; i++)
		{
			var first = polygon[i];
			var second = polygon[(i + 1) % polygon.Count];

			if (first.Y == second.Y)
				continue;

			var top = first.Y < second.Y ? first : second;
			var bottom = first.Y < second.Y ? second : first;

			var yStart = TInput.Clamp(TInput.Ceiling(top.Y - half), TInput.Zero, height);
			var yEnd = TInput.Clamp(TInput.Ceiling(bottom.Y - half), TInput.Zero, height);

			if (yStart >= yEnd)
				continue;

			var inverseSlope = (bottom.X - top.X) / (bottom.Y - top.Y);
			var scanline = yStart + half;
			
			var x = TInput.FusedMultiplyAdd(scanline - top.Y, inverseSlope, top.X);

			edges.Add(new Edge(x, inverseSlope, TCoordinate.CreateChecked(yStart), TCoordinate.CreateChecked(yEnd)));
		}

		edges.Sort(static (a, b) => a.YStart.CompareTo(b.YStart));

		return edges;
	}

	[StructLayout(LayoutKind.Sequential)]
	private record struct Edge(TInput X, TInput InverseSlope, TCoordinate YStart, TCoordinate YEnd);
}