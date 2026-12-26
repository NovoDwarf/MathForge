using MathForge.Fields;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Fields.Statistics;

/// <summary>Remaps field intensities using their cumulative histogram.</summary>
public static class HistogramEqualization
{
	private const int BinCount = 256;
	private const int LastBin = BinCount - 1;

	/// <summary>Writes the histogram-adjusted field to the destination with the requested strength.</summary>
	public static void Apply(Field<float> source, Field<float> destination, EqualizerProfile profile, float strength = 1f, CancellationToken cancellationToken = default)
	{
		MathGuard.ThrowIfNull(source);
		MathGuard.ThrowIfNull(destination);

		MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (source.Width, source.Height), nameof(destination), "Field dimensions must match.");
		MathGuard.ThrowIfNotProbability(strength);
		MathGuard.ThrowIfNotDefined(profile, MathGuardExceptionKind.OutOfRangeDefault, nameof(profile), null);

		cancellationToken.ThrowIfCancellationRequested();

		if (NumericUtils.AreEqual(strength, 0f))
		{
			Copy(source, destination, cancellationToken);
			return;
		}

		Span<int> histogram = stackalloc int[BinCount];
		Span<float> lookup = stackalloc float[BinCount];

		histogram.Clear();

		BuildHistogram(source, histogram, cancellationToken);

		var total = checked(source.Width * source.Height);

		if (!BuildLookup(histogram, lookup, total, profile))
		{
			Copy(source, destination, cancellationToken);
			return;
		}

		ApplyLookup(source, destination, lookup, strength, cancellationToken);
	}

	private static void BuildHistogram(Field<float> source, Span<int> histogram, CancellationToken cancellationToken)
	{
		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var row = source.GetRowSpan(y);

			foreach (var value in row)
			{
				MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Argument, nameof(source), "Field must contain only finite values.");

				var normalized = Math.Clamp(value, 0f, 1f);
				var bin = (int)MathF.Round(normalized * LastBin);

				histogram[bin]++;
			}
		}
	}

	private static bool BuildLookup(ReadOnlySpan<int> histogram, Span<float> lookup, int total, EqualizerProfile profile)
	{
		var first = 0;

		while (first < histogram.Length && histogram[first] == 0)
			first++;

		if (first == histogram.Length)
			return false;

		var cdfMin = histogram[first];
		var range = total - cdfMin;

		if (range == 0)
			return false;

		var inverseRange = 1.0 / range;
		var cumulative = 0;

		for (var i = 0; i < histogram.Length; i++)
		{
			cumulative += histogram[i];

			var normalized = Math.Clamp((float)((cumulative - cdfMin) * inverseRange), 0f, 1f);

			lookup[i] = EqualizerProfileFunctions.Evaluate(normalized, profile);
		}

		return true;
	}

	private static void ApplyLookup(Field<float> source, Field<float> destination, ReadOnlySpan<float> lookup, float strength, CancellationToken cancellationToken)
	{
		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var input = source.GetRowSpan(y);
			var output = destination.GetRowSpan(y);

			for (var x = 0; x < input.Length; x++)
			{
				var original = Math.Clamp(input[x], 0f, 1f);
				var equalized = SampleLookup(lookup, original);

				output[x] = Math.Clamp(float.Lerp(original, equalized, strength), 0f, 1f);
			}
		}
	}

	private static float SampleLookup(ReadOnlySpan<float> lookup, float value)
	{
		var scaled = value * LastBin;

		var low = (int)scaled;
		var high = Math.Min(low + 1, LastBin);

		return float.Lerp(lookup[low], lookup[high], scaled - low);
	}

	private static void Copy(Field<float> source, Field<float> destination, CancellationToken cancellationToken)
	{
		if (ReferenceEquals(source, destination))
			return;

		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();
			source.GetRowSpan(y).CopyTo(destination.GetRowSpan(y));
		}
	}
}