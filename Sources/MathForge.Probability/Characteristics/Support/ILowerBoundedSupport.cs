namespace MathForge.Characteristics.Support;

/// <summary>Exposes the lower bound of a distribution's support.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface ILowerBoundedSupport<T>
{
	/// <summary>Gets the lower bound of the represented set.</summary>
	public T Minimum { get; }
}