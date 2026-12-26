using MathForge.Numerics.Exceptions;

namespace MathForge.Characteristics.Modality.Sets;

public sealed class UnionModalSet<T> : IModalSet<T>
{
	private readonly IModalSet<T>[] _sets;

	public UnionModalSet(params IModalSet<T>[] sets)
	{
		MathGuard.ThrowIfNull(sets);

		_sets = (IModalSet<T>[])sets.Clone();

		foreach (var set in _sets)
		{
			MathGuard.ThrowIfNull(set);
		}
	}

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