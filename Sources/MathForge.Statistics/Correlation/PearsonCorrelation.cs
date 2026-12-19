using MathForge.Statistics.Descriptive;

namespace MathForge.Statistics.Correlation;

public static class PearsonCorrelation
{
	public static double Calculate(IList<double> samplesX, IList<double> samplesY)
	{
		var covariance = Covariance.Calculate(samplesX, samplesY);
		var stdDevX = samplesX.StandardDeviation();
		var stdDevY = samplesY.StandardDeviation();

		if (stdDevX == 0 || stdDevY == 0)
			return 0;

		return covariance / (stdDevX * stdDevY);
	}
}
