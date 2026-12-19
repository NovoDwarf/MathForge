using MathForge.Abstractions;
using MathForge.Core;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions;

public abstract class Distribution<TValue> : MathEntity, IDistribution<TValue>
{
	public abstract TValue Sample(IRandom random);
}