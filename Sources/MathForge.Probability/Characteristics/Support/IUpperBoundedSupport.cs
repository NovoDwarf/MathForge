namespace MathForge.Characteristics.Support;

/// <summary>Exposes the upper bound of a distribution's support.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IUpperBoundedSupport<T>
{
	/// <summary>Gets the upper bound of the represented set.</summary>
	public T Maximum { get; }
}