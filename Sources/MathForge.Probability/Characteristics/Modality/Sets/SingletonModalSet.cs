namespace MathForge.Characteristics.Modality.Sets;

/// <summary>Represents exactly one modal value.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public sealed class SingletonModalSet<T> : IModalSet<T>
{
	private readonly IEqualityComparer<T> _comparer;

	/// <summary>Sets the sole modal value and the equality comparer used to recognize it.</summary>
	public SingletonModalSet(T value, IEqualityComparer<T>? comparer = null)
	{
		Value = value;
		_comparer = comparer ?? EqualityComparer<T>.Default;
	}

	/// <summary>Gets the sole mode.</summary>
	public T Value { get; }

	/// <summary>Tests whether the supplied outcome belongs to the modal set.</summary>
	public bool Contains(T value) 
		=> _comparer.Equals(Value, value);
}