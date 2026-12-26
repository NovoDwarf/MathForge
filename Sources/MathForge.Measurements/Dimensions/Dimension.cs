using System.Collections.Immutable;

namespace MathForge.Measurements.Dimensions;

/// <summary>Represents a physical dimension by its integer powers of base dimensions.</summary>
public sealed class Dimension : IEquatable<Dimension>
{

	/// <summary>Builds the dimension from the exponents of its base quantities.</summary>
	public Dimension(IReadOnlyDictionary<string, int> exponents)
	{
		Exponents = exponents
		            .Where(x => x.Value != 0)
		            .ToImmutableDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
	}

	/// <summary>Gets the power associated with each base dimension.</summary>
	public ImmutableDictionary<string, int> Exponents { get; }

	/// <summary>Gets the dimension with no nonzero exponents.</summary>
	public static Dimension Dimensionless { get; } = new(new Dictionary<string, int>());

	/// <summary>Indicates whether all base dimensions cancel.</summary>
	public bool IsDimensionless => Exponents.Count == 0;
	
	/// <summary>Multiplies the two channel values.</summary>
	public Dimension Multiply(Dimension other)
	{
		return new Dimension(Exponents
			.Concat(other.Exponents)
			.GroupBy(e => e.Key)
			.ToDictionary(
				g => g.Key,
				g => g.Sum(x => x.Value)));
	}

	/// <summary>Divides the first channel by the second and returns one for a zero divisor.</summary>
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

	/// <summary>Negates every exponent to obtain the reciprocal dimension.</summary>
	public Dimension Invert() 
		=> new(Exponents.ToDictionary(e => e.Key, e => checked(-e.Value)));
	
	/// <summary>Scales each dimension exponent by the supplied integer power.</summary>
	public Dimension Pow(int exponent) 
		=> new(Exponents.ToDictionary(
			x => x.Key,
			x => checked(x.Value * exponent)));

	/// <summary>Multiplies the two channel values.</summary>
	public static Dimension operator *(Dimension a, Dimension b)
		=> a.Multiply(b);

	/// <summary>Divides the first channel by the second and returns one for a zero divisor.</summary>
	public static Dimension operator /(Dimension a, Dimension b)
		=> a.Divide(b);

	/// <summary>Tests the operands for equality.</summary>
	public static bool operator ==(Dimension? left, Dimension? right) => Equals(left, right);

    /// <summary>Tests the operands for inequality.</summary>
    public static bool operator !=(Dimension? left, Dimension? right) => !Equals(left, right);

    /// <summary>Tests whether the supplied value is equal to this instance.</summary>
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

	/// <summary>Tests whether the supplied value is equal to this instance.</summary>
	public override bool Equals(object? obj) 
		=> Equals(obj as Dimension);

	/// <summary>Computes a hash code consistent with value equality.</summary>
	public override int GetHashCode()
	{
		unchecked
		{
			var hash = 17;

			foreach (var kv in Exponents.OrderBy(e => e.Key, StringComparer.Ordinal))
			{
				hash = hash * 23 + StringComparer.Ordinal.GetHashCode(kv.Key);
				hash = hash * 23 + kv.Value.GetHashCode();
			}

			return hash;
		}
	}
}