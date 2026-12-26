namespace MathForge.Sampling;

/// <summary>Defines generation of a collection of sample positions.</summary>
/// <typeparam name="TPoint">Type of the generated point.</typeparam>
public interface ISampler<TPoint>
{
	/// <summary>Enumerates the sample positions produced by this sampler.</summary>
	public IEnumerable<TPoint> Generate();
}