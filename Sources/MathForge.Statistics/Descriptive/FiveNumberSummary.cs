using NovoDwarf.Utilities.Extensions;

namespace MathForge.Statistics.Descriptive;

public static class FiveNumberSummary
{
	public static (double min, double max, double median, double q1, double q3) Calculate(IList<double> samples)
	{
		ArgumentException.ThrowIfNullOrEmpty(samples);

		var sorted = samples.Order().ToList();
		var min = sorted[0];
		var max = sorted[^1];
		var median = sorted.Median();

		var lowerHalf = sorted.Take(sorted.Count / 2).ToList();
		var upperHalf = sorted.Skip((sorted.Count + 1) / 2).ToList();

		var q1 = lowerHalf.Median();
		var q3 = upperHalf.Median();

		return (min, max, median, q1, q3);
	}
}
