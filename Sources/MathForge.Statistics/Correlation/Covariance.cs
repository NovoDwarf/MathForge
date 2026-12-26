using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Correlation;

/// <summary>Gets the covariance matrix of the location and precision.</summary>
public static class Covariance
{
	/// <summary>Gets the covariance matrix of the location and precision.</summary>
	public static double Calculate(IList<double> samplesX, IList<double> samplesY)
	{
		MathGuard.ThrowIfNull(samplesX);
		MathGuard.ThrowIfNull(samplesY);

		if (samplesX.Count != samplesY.Count)
			throw new ArgumentException("Sample lists cannot be null and must have same length");

		if (samplesX.Count < 2)
			return 0;

		var meanX = samplesX.Average();
		var meanY = samplesY.Average();

		return samplesX.Zip(samplesY, (x, y) => (x - meanX) * (y - meanY)).Average();
	}
}
