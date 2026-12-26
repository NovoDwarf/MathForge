using MathForge.Numerics.Exceptions;
using System.Collections;

namespace MathForge.Characteristics.Modality.Sets;

public sealed class FiniteModalSet<T> : IModalSet<T>, IReadOnlyCollection<T>
{
	private readonly HashSet<T> _values;

	public FiniteModalSet(IEnumerable<T> values, IEqualityComparer<T>? comparer = null)
	{
		MathGuard.ThrowIfNull(values);

		_values = new HashSet<T>(values, comparer);
	}

	public int Count => _values.Count;

	public bool Contains(T value)
	{
		return _values.Contains(value);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}