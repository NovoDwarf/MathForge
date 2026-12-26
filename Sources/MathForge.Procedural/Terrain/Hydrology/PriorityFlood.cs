using MathForge.Fields;
using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Hydrology;

internal static class PriorityFlood
{
	public static void BuildDrainage(Field<float> source, Span<int> downstream, Span<int> order, CancellationToken cancellationToken = default)
	{
		MathGuard.ThrowIfNull(source);

		var width = source.Width;
		var height = source.Height;
		var length = checked(width * height);

        MathGuard.ThrowIfNotEquals(downstream.Length, length, MathGuardExceptionKind.Argument, nameof(downstream), "Invalid downstream buffer length.");
        MathGuard.ThrowIfNotEquals(order.Length, length, MathGuardExceptionKind.Argument, nameof(order), "Invalid order buffer length.");

        MathGuard.ThrowIfOverlapping(downstream, order, nameof(downstream), "Buffers must not overlap.");

        cancellationToken.ThrowIfCancellationRequested();

		const int unvisited = -2;
		const int outlet = -1;

		downstream.Fill(unvisited);

		var queue = new PriorityQueue<int, (float Height, int Index)>();

		for (var y = 0; y < height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var row = source.GetRowSpan(y);

			for (var x = 0; x < width; x++)
			{
                MathGuard.ThrowIfNotFinite(row[x], MathGuardExceptionKind.Argument, nameof(source), "Terrain must contain finite elevations.");

                if (x != 0 && x != width - 1 && y != 0 && y != height - 1)
					continue;

				var index = y * width + x;

				downstream[index] = outlet;
				queue.Enqueue(index, (row[x], index));
			}
		}

		var count = 0;

		while (queue.TryDequeue(out var index, out var priority))
		{
			cancellationToken.ThrowIfCancellationRequested();

			order[count++] = index;

			var x = index % width;
			var y = index / width;

			for (var dy = -1; dy <= 1; dy++)
			for (var dx = -1; dx <= 1; dx++)
			{
				if (dx == 0 && dy == 0)
					continue;

				var nx = x + dx;
				var ny = y + dy;

				if ((uint)nx >= (uint)width || (uint)ny >= (uint)height)
					continue;

				var next = ny * width + nx;

				if (downstream[next] != unvisited)
					continue;

				downstream[next] = index;

				var filledHeight = MathF.Max(source[next], priority.Height);

				queue.Enqueue(next, (filledHeight, next));
			}
		}

		if (count != length)
			throw new InvalidOperationException("Drainage traversal did not cover the entire field.");
	}
}