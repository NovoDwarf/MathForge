using System.Collections;
using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Characteristics.Modality.Sets;

public sealed class DiscreteIntervalModalSet<T> : IModalSet<T>, IEnumerable<T> where T : IBinaryInteger<T>
{
	public DiscreteIntervalModalSet(T minimum, T maximum)
	{
        MathArgumentException.ThrowIfLessThan(maximum, minimum);

        Minimum = minimum;
		Maximum = maximum;
	}

	public T Minimum { get; }

	public T Maximum { get; }

	public BigInteger Count => BigInteger.CreateChecked(Maximum) - BigInteger.CreateChecked(Minimum) + BigInteger.One;

	public bool Contains(T value)
	{
		return value >= Minimum && value <= Maximum;
	}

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