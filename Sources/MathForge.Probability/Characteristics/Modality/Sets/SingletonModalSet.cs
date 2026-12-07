namespace MathForge.Characteristics.Modality.Sets;

public sealed class SingletonModalSet<T> : IModalSet<T>
{
	private readonly IEqualityComparer<T> _comparer;

	public SingletonModalSet(T value, IEqualityComparer<T>? comparer = null)
	{
		Value = value;
		_comparer = comparer ?? EqualityComparer<T>.Default;
	}

	public T Value { get; }

	public bool Contains(T value)
	{
		return _comparer.Equals(Value, value);
	}
}