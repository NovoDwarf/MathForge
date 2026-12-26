using MathForge.Fields;
using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain;

internal static class TerrainValidation
{
	public static void RequireFinite(Field<float> source, CancellationToken cancellationToken)
	{
		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();
            MathGuard.ThrowIfAnyNotFinite<float>(source.GetRowSpan(y), MathGuardExceptionKind.Argument, nameof(source), "Terrain must contain finite elevations.");
        }
	}
}