namespace MathForge.Characteristics.Modality.Sets;

/// <summary>Represents the absence of an attained mode.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public sealed class EmptyModalSet<T> : IModalSet<T>
{
	/// <summary>Gets the shared modal set containing no outcomes.</summary>
	public static EmptyModalSet<T> Instance { get; } = new();

	private EmptyModalSet() { }

	/// <summary>Tests whether the supplied outcome belongs to the modal set.</summary>
	public bool Contains(T value)
		=> false;
}