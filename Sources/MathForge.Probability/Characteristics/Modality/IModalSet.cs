namespace MathForge.Characteristics.Modality;

/// <summary>Tests membership in a set of outcomes maximizing density or mass.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IModalSet<T>
{
	/// <summary>Tests whether the supplied outcome belongs to the modal set.</summary>
	public bool Contains(T value);
}