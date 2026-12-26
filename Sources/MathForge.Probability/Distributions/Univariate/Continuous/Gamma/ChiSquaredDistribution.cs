using MathForge.Core.Attributes;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>Reserved for the chi squared distribution. This declaration does not yet expose a working probability law.</summary>
[Categories("Distributions", "Univariate", "Continious", "Semibounded")]
[UsedImplicitly]
public sealed class ChiSquaredDistribution
{
	/// <summary>Always throws because construction of this distribution is not implemented.</summary>
	/// <exception cref="System.NotImplementedException">Always thrown by this constructor.</exception>
	public ChiSquaredDistribution()
	{
		throw new NotImplementedException();
	}
}