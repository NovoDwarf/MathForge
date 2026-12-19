using MathForge.Fields;

namespace MathForge.Fields.Statistics;

public static class FieldNormalization
{
	public static void Normalize(Field<float> source, Field<float> destination, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(source);
		ArgumentNullException.ThrowIfNull(destination);

		if (!source.HasSameDimensions(destination))
			throw new ArgumentException("Field dimensions must match.", nameof(destination));

		cancellationToken.ThrowIfCancellationRequested();

		var (min, max) = GetRange(
			source, cancellationToken);

		if (min == max)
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
			{
				output[x] = (float)(((double)input[x] - min) * inverseRange);
			}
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
				if (!float.IsFinite(value))
					throw new ArgumentException("Field must contain only finite values.", nameof(source));

				min = MathF.Min(min, value);
				max = MathF.Max(max, value);
			}
		}

		return (min, max);
	}
}