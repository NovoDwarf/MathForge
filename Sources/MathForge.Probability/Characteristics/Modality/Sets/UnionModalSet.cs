using MathForge.Numerics.Exceptions;

namespace MathForge.Characteristics.Modality.Sets;

/// <summary>Matches values belonging to at least one of the supplied modal sets.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public sealed class UnionModalSet<T> : IModalSet<T>
{
	private readonly IModalSet<T>[] _sets;

	/// <summary>Combines the modal sets using inclusive membership in any constituent set.</summary>
	public UnionModalSet(params IModalSet<T>[] sets)
	{
		MathGuard.ThrowIfNull(sets);

		_sets = (IModalSet<T>[])sets.Clone();

		foreach (var set in _sets) 
			MathGuard.ThrowIfNull(set);
	}

	/// <summary>Tests whether the supplied outcome belongs to the modal set.</summary>
	public bool Contains(T value)
	{
		foreach (var set in _sets)
		{
			if (set.Contains(value))
				return true;
		}

		return false;
	}
}