using NovoDwarf.Utilities.Extensions;
using MathForge.Numerics;

using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Descriptive;

/// <summary>Computes descriptive statistics for lists of double-precision observations.</summary>
public static class ListExtensions
{
	extension(IList<double> samples)
	{
		/// <summary>Returns the square root of the variance.</summary>
		public double StandardDeviation()
		{
			return Math.Sqrt(samples.Variance());
		}

		/// <summary>Returns the mean squared deviation from the sample mean, dividing by the observation count.</summary>
		public double Variance()
		{
			MathGuard.ThrowIfEmpty(samples);

			if (samples.Count == 1)
				return 0;

			var mean = samples.Average();

			return samples.Average(x => (x - mean) * (x - mean));
		}

		/// <summary>Returns the third standardized moment, or zero when the observations are constant.</summary>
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

		/// <summary>Returns the middle sorted observation or the mean of the two middle observations.</summary>
		public double Median()
		{
			MathGuard.ThrowIfEmpty(samples);

			var sorted = samples.Order().ToList();
			var count = sorted.Count;

			if (count % 2 == 0)
				return (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;

			return sorted[count / 2];
		}

		/// <summary>Returns the largest observation minus the smallest.</summary>
		public double Range()
		{
			MathGuard.ThrowIfEmpty(samples);

			return samples.Max() - samples.Min();
		}

		/// <summary>Returns the fourth standardized moment minus three, or zero for constant observations.</summary>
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