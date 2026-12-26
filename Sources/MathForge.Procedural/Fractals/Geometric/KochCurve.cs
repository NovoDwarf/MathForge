using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Fractals.Geometric;

/// <summary>Subdivides a line segment into a Koch curve with a configurable turning angle.</summary>
[UsedImplicitly]
public class KochCurve
{
	private KochCurve() { }

	/// <summary>Gets the shared default implementation.</summary>
	public static KochCurve Default { get; } = new();

	/// <summary>Gets or sets the turn angle in radians between subdivision segments.</summary>
	public float Angle { get; set; } = MathF.PI / 3f;

	/// <summary>Returns the ordered segments after the requested subdivision depth.</summary>
	/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
	/// <param name="start">First endpoint in world coordinates.</param>
	/// <param name="end">Second endpoint in world coordinates.</param>
	/// <param name="depth">Number of recursive subdivisions.</param>
	public List<(Point2<T> A, Point2<T> B)> Generate<T>(Point2<T> start, Point2<T> end, int depth) where T : INumber<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(depth);
		var segments = new List<(Point2<T>, Point2<T>)> { (start, end) };
		var (sin, cos) = Math.SinCos(Angle);

		for (var level = 0; level < depth; level++)
		{
			var next = new List<(Point2<T>, Point2<T>)>(checked(segments.Count * 4));

			foreach (var (a, b) in segments)
			{
				// Keep fractional offsets through rotation, even for integral coordinates.
				var dx = (double.CreateChecked(b.X) - double.CreateChecked(a.X)) / 3;
				var dy = (double.CreateChecked(b.Y) - double.CreateChecked(a.Y)) / 3;
				var p1 = a.Offset(T.CreateChecked(dx), T.CreateChecked(dy));
				var p2 = a.Offset(T.CreateChecked(dx + dx * cos - dy * sin),
					T.CreateChecked(dy + dx * sin + dy * cos));
				var p3 = a.Offset(T.CreateChecked(2 * dx), T.CreateChecked(2 * dy));

				next.Add((a, p1));
				next.Add((p1, p2));
				next.Add((p2, p3));
				next.Add((p3, b));
			}

			segments = next;
		}

		return segments;
	}

	/// <summary>Subdivides until the projected segments reach the requested pixel length.</summary>
	/// <param name="start">First endpoint in world coordinates.</param>
	/// <param name="end">Second endpoint in world coordinates.</param>
	/// <param name="worldToScreen">Projects a world point to screen coordinates.</param>
	/// <param name="minPixelLength">Projected length at which subdivision stops.</param>
	public IEnumerable<(Float2 A, Float2 B)> GenerateAdaptive(Float2 start, Float2 end, Func<Float2, Float2> worldToScreen, float minPixelLength = 1.0f)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minPixelLength);
		MathGuard.ThrowIfNotFinite(minPixelLength, MathGuardExceptionKind.OutOfRangeDefault, nameof(minPixelLength), null);

		var stack = new Stack<(Float2 A, Float2 B)>();

		stack.Push((start, end));

		while (stack.Count > 0)
		{
			var (a, b) = stack.Pop();

			var sa = worldToScreen(a);
			var sb = worldToScreen(b);

			var screenLength = Float2.Distance(sa, sb);

			if (NumericUtils.LessThanOrEqual(screenLength, minPixelLength))
			{
				yield return (a, b);
				continue;
			}

			var v = b - a;

			var p1 = a + v / 3f;
			var p3 = a + v * 2f / 3f;
			var p2 = p1 + Float2.Rotate(v / 3f, Angle);

			stack.Push((p3, b));
			stack.Push((p2, p3));
			stack.Push((p1, p2));
			stack.Push((a, p1));
		}
	}

	/// <summary>Draws segments selected at the requested screen-space resolution.</summary>
	/// <param name="start">First endpoint in world coordinates.</param>
	/// <param name="end">Second endpoint in world coordinates.</param>
	/// <param name="worldToScreen">Projects a world point to screen coordinates.</param>
	/// <param name="minPixelLength">Projected length at which subdivision stops.</param>
	/// <param name="drawLine">Callback invoked for each visible subdivision segment.</param>
	public void DrawAdaptive(Float2 start, Float2 end,
		Func<Float2, Float2> worldToScreen, float minPixelLength, Action<Float2, Float2> drawLine)
	{
		foreach (var (a, b) in GenerateAdaptive(start, end, worldToScreen, minPixelLength))
			drawLine(a, b);
	}

	/// <summary>Enumerates the segments at successive subdivision depths.</summary>
	/// <param name="start">First endpoint in world coordinates.</param>
	/// <param name="end">Second endpoint in world coordinates.</param>
	/// <param name="depth">Number of recursive subdivisions.</param>
	public IEnumerable<IReadOnlyList<(Float2 A, Float2 B)>> GenerateSteps(Float2 start, Float2 end, int depth)
	{
		var segments = new List<(Float2, Float2)> { (start, end) };

		yield return segments;

		for (var level = 0; level < depth; level++)
		{
			var next = new List<(Float2, Float2)>(segments.Count * 4);

			foreach (var (a, b) in segments)
			{
				var v = b - a;

				var p1 = a + v / 3f;
				var p3 = a + v * 2f / 3f;
				var p2 = p1 + Float2.Rotate(v / 3f, Angle);

				next.Add((a, p1));
				next.Add((p1, p2));
				next.Add((p2, p3));
				next.Add((p3, b));
			}

			segments = next;
			yield return segments;
		}
	}


}