using System.Collections;
using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Characteristics.Modality.Sets;

/// <summary>Represents all integer modes between two inclusive endpoints.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public sealed class DiscreteIntervalModalSet<T> : IModalSet<T>, IEnumerable<T> where T : IBinaryInteger<T>
{
	/// <summary>Includes every integer from the minimum through the maximum.</summary>
	/// <param name="minimum">Lower bound of the modal interval.</param>
	/// <param name="maximum">Upper bound of the modal interval.</param>
	public DiscreteIntervalModalSet(T minimum, T maximum)
	{
        MathGuard.ThrowIfLessThan(maximum, minimum);

        Minimum = minimum;
		Maximum = maximum;
	}

	/// <summary>Gets the lower bound of the represented set.</summary>
	public T Minimum { get; }

	/// <summary>Gets the upper bound of the represented set.</summary>
	public T Maximum { get; }

	/// <summary>Gets the number of distinct modes.</summary>
	public BigInteger Count => BigInteger.CreateChecked(Maximum) - BigInteger.CreateChecked(Minimum) + BigInteger.One;

	/// <summary>Tests whether the supplied outcome belongs to the modal set.</summary>
	public bool Contains(T value) 
		=> value >= Minimum && value <= Maximum;

	/// <summary>Enumerates the elements in their stored order.</summary>
	public IEnumerator<T> GetEnumerator()
	{
		var current = Minimum;

		while (true)
		{
			yield return current;

			if (current == Maximum)
				yield break;

			current += T.One;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}