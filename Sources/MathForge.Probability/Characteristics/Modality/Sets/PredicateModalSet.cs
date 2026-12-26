using MathForge.Numerics.Exceptions;

namespace MathForge.Characteristics.Modality.Sets;

/// <summary>Delegates mode membership to a supplied predicate.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public sealed class PredicateModalSet<T> : IModalSet<T>
{
	private readonly Func<T, bool> _predicate;

	/// <summary>Uses the supplied predicate to recognize modes.</summary>
	public PredicateModalSet(Func<T, bool> predicate)
	{
		MathGuard.ThrowIfNull(predicate);

		_predicate = predicate;
	}

	/// <summary>Tests whether the supplied outcome belongs to the modal set.</summary>
	public bool Contains(T value)
		=> _predicate(value);
}