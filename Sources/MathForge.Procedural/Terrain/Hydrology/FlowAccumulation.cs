using MathForge.Fields;
using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Hydrology;

/// <summary>Accumulated upstream cell counts on the depression-resolved drainage grid.</summary>
public static class FlowAccumulation
{
	/// <summary>Computes accumulated flow at each grid cell from the supplied elevation field.</summary>
	public static void Compute(Field<float> source, Field<float> destination, CancellationToken cancellationToken = default)
	{
		MathGuard.ThrowIfNull(source);
		MathGuard.ThrowIfNull(destination);

        MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (source.Width, source.Height), nameof(destination), "Field dimensions must match.");

        MathGuard.ThrowIfSameReference(source, destination, nameof(destination), "Source and destination must be different fields.");

        var length = checked(source.Width * source.Height);

		var downstream = new int[length];
		var order = new int[length];

		PriorityFlood.BuildDrainage(
			source,
			downstream,
			order,
			cancellationToken);

		destination.Fill(1f);

		var accumulation = destination.AsSpan();

		for (var i = length - 1; i >= 0; i--)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var index = order[i];
			var next = downstream[index];

			if (next < 0)
				continue;

			accumulation[next] += accumulation[index];
		}
	}
}