using System.Collections.Immutable;

namespace MathForge.Measurements.Dimensions;

public sealed class Dimension : IEquatable<Dimension>
{

	public Dimension(IReadOnlyDictionary<string, int> exponents)
	{
		Exponents = exponents
		            .Where(x => x.Value != 0)
		            .ToImmutableDictionary(
			            x => x.Key,
			            x => x.Value,
			            StringComparer.Ordinal);
	}

	public ImmutableDictionary<string, int> Exponents { get; }

	public Dimension Multiply(Dimension other)
	{
		return new Dimension(Exponents
			.Concat(other.Exponents)
			.GroupBy(e => e.Key)
			.ToDictionary(
				g => g.Key,
				g => g.Sum(x => x.Value)));
	}

	public Dimension Divide(Dimension other)
	{
		var exponents = Exponents.ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal);
        foreach (var (key, value) in other.Exponents)
        {
            exponents.TryGetValue(key, out var current);
            exponents[key] = checked(current - value);
        }

        return new Dimension(exponents);
	}

	public Dimension Invert()
	{
		return new Dimension(Exponents.ToDictionary(e => e.Key, e => checked(-e.Value)));
	}

	public static Dimension Dimensionless { get; } =
		new Dimension(new Dictionary<string, int>());

	public bool IsDimensionless => Exponents.Count == 0;

	public Dimension Pow(int exponent)
	{
		return new Dimension(Exponents.ToDictionary(
			x => x.Key,
			x => checked(x.Value * exponent)));
	}

	public static Dimension operator *(Dimension a, Dimension b)
		=> a.Multiply(b);

	public static Dimension operator /(Dimension a, Dimension b)
		=> a.Divide(b);

	public static bool operator ==(Dimension? left, Dimension? right) => Equals(left, right);

    public static bool operator !=(Dimension? left, Dimension? right) => !Equals(left, right);

    public bool Equals(Dimension? other)
	{
		if (ReferenceEquals(this, other))
			return true;

		if (other is null)
			return false;

		if (Exponents.Count != other.Exponents.Count)
			return false;

		foreach (var (key, value) in Exponents)
		{
			if (!other.Exponents.TryGetValue(key, out var otherValue))
				return false;

			if (!EqualityComparer<int>.Default.Equals(value, otherValue))
				return false;
		}

		return true;
	}

	public override bool Equals(object? obj)
	{
		return Equals(obj as Dimension);
	}

	public override int GetHashCode()
	{
		unchecked
		{
			var hash = 17;

			foreach (var kv in Exponents.OrderBy(e => e.Key, StringComparer.Ordinal))
			{
				hash = hash * 23 + kv.Key.GetHashCode();
				hash = hash * 23 + kv.Value.GetHashCode();
			}

			return hash;
		}
	}
}