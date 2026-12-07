using System.Numerics;

namespace MathForge.Characteristics.Reliability;

public interface IDiscreteHazardFunction<TInteger, TReal> : ISurvivalFunction<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	public TReal HazardFunction(TInteger x);

	public TReal LogHazardFunction(TInteger x) => TReal.Log(HazardFunction(x));

	public TReal CumulativeHazardFunction(TInteger x) => -LogSurvivalFunction(x);
}