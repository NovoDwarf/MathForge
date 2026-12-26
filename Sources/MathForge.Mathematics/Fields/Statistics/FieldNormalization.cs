using MathForge.Fields;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Fields.Statistics;

/// <summary>Rescales field values using the range of the source samples.</summary>
public static class FieldNormalization
{
	/// <summary>Scales the source field relative to its minimum and maximum values.</summary>
	public static void Normalize(Field<float> source, Field<float> destination, CancellationToken cancellationToken = default)
	{
		MathGuard.ThrowIfNull(source);
		MathGuard.ThrowIfNull(destination);

		MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (source.Width, source.Height), nameof(destination), "Field dimensions must match.");

		cancellationToken.ThrowIfCancellationRequested();

		var (min, max) = GetRange(
			source, cancellationToken);

		if (NumericUtils.AreEqual(min, max))
		{
			destination.Clear();
			return;
		}

		var inverseRange = 1.0 / ((double)max - min);

		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var input = source.GetRowSpan(y);
			var output = destination.GetRowSpan(y);

			for (var x = 0; x < input.Length; x++) 
				output[x] = (float)(((double)input[x] - min) * inverseRange);
		}
	}

	private static (float Min, float Max) GetRange(Field<float> source, CancellationToken cancellationToken)
	{
		var min = float.PositiveInfinity;
		var max = float.NegativeInfinity;

		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var row = source.GetRowSpan(y);

			foreach (var value in row)
			{
				MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Argument, nameof(source), "Field must contain only finite values.");

				min = MathF.Min(min, value);
				max = MathF.Max(max, value);
			}
		}

		return (min, max);
	}
}