using MathForge.Random.Abstractions;

namespace MathForge.Abstractions;

public interface IDistribution<TValue>
{
	public TValue Sample(IRandom random);
}