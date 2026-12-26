using MathForge.Abstractions;
using MathForge.Core;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions;

/// <summary>Defines the sampling contract shared by probability distributions.</summary>
/// <typeparam name="TValue">Type of an outcome.</typeparam>
public abstract class Distribution<TValue> : MathEntity, IDistribution<TValue>
{
	/// <summary>Draws an outcome from this distribution using the supplied random stream.</summary>
	/// <param name="random">Random stream from which to draw samples.</param>
	public abstract TValue Sample(IRandom random);
}