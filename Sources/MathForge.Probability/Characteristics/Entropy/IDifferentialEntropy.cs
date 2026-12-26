namespace MathForge.Characteristics.Entropy;

/// <summary>Provides the expected negative logarithm of the probability density.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IDifferentialEntropy<T>
{
	/// <summary>Gets the negative expected logarithm of the probability density.</summary>
	public T DifferentialEntropy { get; }
}