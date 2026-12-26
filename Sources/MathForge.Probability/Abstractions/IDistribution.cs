using MathForge.Random.Abstractions;

namespace MathForge.Abstractions;

/// <summary>Defines how to draw outcomes from a probability distribution.</summary>
/// <typeparam name="TValue">Type of an outcome.</typeparam>
public interface IDistribution<TValue>
{
	/// <summary>Draws an outcome from this distribution using the supplied random stream.</summary>
	/// <param name="random">Random stream from which to draw samples.</param>
	public TValue Sample(IRandom random);
}