using MathForge.Numerics.Exceptions;
using System.Collections;

namespace MathForge.Characteristics.Modality.Sets;

/// <summary>Tests membership in an explicitly supplied finite set of modes.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public sealed class FiniteModalSet<T> : IModalSet<T>, IReadOnlyCollection<T>
{
	private readonly HashSet<T> _values;

	/// <summary>Builds a set of modal values using the supplied equality comparer.</summary>
	public FiniteModalSet(IEnumerable<T> values, IEqualityComparer<T>? comparer = null)
	{
		MathGuard.ThrowIfNull(values);

		_values = [with(comparer), .. values];
	}

	/// <summary>Gets the number of distinct modes.</summary>
	public int Count => _values.Count;

	/// <summary>Tests whether the supplied outcome belongs to the modal set.</summary>
	public bool Contains(T value) 
		=> _values.Contains(value);

	/// <summary>Enumerates the elements in their stored order.</summary>
	public IEnumerator<T> GetEnumerator()
		=> _values.GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator() 
		=> GetEnumerator();
}