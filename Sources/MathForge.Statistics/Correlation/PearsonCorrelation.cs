using MathForge.Numerics;
using MathForge.Statistics.Descriptive;

namespace MathForge.Statistics.Correlation;

/// <summary>Measures linear association between paired observations.</summary>
public static class PearsonCorrelation
{
	/// <summary>Measures linear association between paired observations.</summary>
	public static double Calculate(IList<double> samplesX, IList<double> samplesY)
	{
		var covariance = Covariance.Calculate(samplesX, samplesY);
		var stdDevX = samplesX.StandardDeviation();
		var stdDevY = samplesY.StandardDeviation();

		if (NumericUtils.AreEqual(stdDevX, 0) || NumericUtils.AreEqual(stdDevY, 0))
			return 0;

		return covariance / (stdDevX * stdDevY);
	}
}
