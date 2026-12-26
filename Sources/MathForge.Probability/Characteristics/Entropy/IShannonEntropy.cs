namespace MathForge.Characteristics.Entropy;

/// <summary>Provides the expected information content of a discrete outcome.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IShannonEntropy<T>
{
	/// <summary>Gets the expected information content of a discrete outcome.</summary>
	public T Entropy { get; }
}