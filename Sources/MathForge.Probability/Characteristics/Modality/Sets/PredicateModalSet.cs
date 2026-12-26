using MathForge.Numerics.Exceptions;

namespace MathForge.Characteristics.Modality.Sets;

public sealed class PredicateModalSet<T> : IModalSet<T>
{
	private readonly Func<T, bool> _predicate;

	public PredicateModalSet(Func<T, bool> predicate)
	{
		MathGuard.ThrowIfNull(predicate);

		_predicate = predicate;
	}

	public bool Contains(T value)
	{
		return _predicate(value);
	}
}