namespace MathForge.Characteristics.Support;

/// <summary>Defines a membership test for the support of a probability law.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface ISupport<T>
{
	/// <summary>Tests membership in the support of the distribution.</summary>
	public bool Contains(T value);
}