using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Graphics.Fractals.Geometric;

public class KochCurve
{
	private KochCurve() { }

	public static KochCurve Default { get; } = new();

	public float Angle { get; set; } = MathF.PI / 3f;

	public List<(Float2 A, Float2 B)> Generate(Float2 start, Float2 end, int depth)
	{
		var segments = new List<(Float2, Float2)> { (start, end) };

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
		}

		return segments;
	}

	public IEnumerable<(Float2 A, Float2 B)> GenerateAdaptive(Float2 start, Float2 end,
		Func<Float2, Float2> worldToScreen, float minPixelLength = 1.0f)
	{
		var stack = new Stack<(Float2 A, Float2 B)>();

		stack.Push((start, end));

		while (stack.Count > 0)
		{
			var (a, b) = stack.Pop();

			var sa = worldToScreen(a);
			var sb = worldToScreen(b);

			var screenLength = Float2.Distance(sa, sb);

			if (screenLength <= minPixelLength)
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

	public void DrawAdaptive(Float2 start, Float2 end,
		Func<Float2, Float2> worldToScreen, float minPixelLength, Action<Float2, Float2> drawLine)
	{
		const int MaxStackSize = 1 << 16;

		Span<(Float2 A, Float2 B)> stack = stackalloc (Float2, Float2)[MaxStackSize];

		var top = 0;
		stack[top++] = (start, end);

		while (top > 0)
		{
			var (a, b) = stack[--top];

			var sa = worldToScreen(a);
			var sb = worldToScreen(b);

			if (Float2.Distance(sa, sb) <= minPixelLength)
			{
				drawLine(a, b);
				continue;
			}

			var v = b - a;
			var p1 = a + v / 3f;
			var p3 = a + v * 2f / 3f;
			var p2 = p1 + Float2.Rotate(v / 3f, Angle);

			stack[top++] = (p3, b);
			stack[top++] = (p2, p3);
			stack[top++] = (p1, p2);
			stack[top++] = (a, p1);
		}
	}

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