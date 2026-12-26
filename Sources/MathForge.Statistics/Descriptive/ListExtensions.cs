using NovoDwarf.Utilities.Extensions;
using MathForge.Numerics;

using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Descriptive;

public static class ListExtensions
{
	extension(IList<double> samples)
	{
		public double StandardDeviation()
		{
			return Math.Sqrt(samples.Variance());
		}

		public double Variance()
		{
			MathGuard.ThrowIfEmpty(samples);

			if (samples.Count == 1)
				return 0;

			var mean = samples.Average();

			return samples.Average(x => (x - mean) * (x - mean));
		}

		public double Skewness()
		{
			ArgumentOutOfRangeException.ThrowIfEmptyOrLess(samples, 3);

			var mean = samples.Average();
			var stdDev = samples.StandardDeviation();

			if (NumericUtils.AreEqual(stdDev, 0))
				return 0;

			var thirdMoment = samples.Average(x => Math.Pow((x - mean) / stdDev, 3));
			return thirdMoment;
		}

		public double Median()
		{
			MathGuard.ThrowIfEmpty(samples);

			var sorted = samples.Order().ToList();
			var count = sorted.Count;

			if (count % 2 == 0)
				return (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;

			return sorted[count / 2];
		}

		public double Range()
		{
			MathGuard.ThrowIfEmpty(samples);

			return samples.Max() - samples.Min();
		}

		public double Kurtosis()
		{
			ArgumentOutOfRangeException.ThrowIfEmptyOrLess(samples, 4);

			var mean = samples.Average();
			var stdDev = samples.StandardDeviation();

			if (NumericUtils.AreEqual(stdDev, 0))
				return 0;

			var fourthMoment = samples.Average(x => Math.Pow((x - mean) / stdDev, 4));
			return fourthMoment - 3;
		}
	}
}