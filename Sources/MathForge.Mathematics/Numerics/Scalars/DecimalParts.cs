using System.Numerics;

namespace MathForge.Numerics.Scalars;

/// <summary>Exposes the exact base-ten representation of a decimal value.</summary>
public static class DecimalParts
{
    /// <summary>Returns the signed integer coefficient and the stored decimal scale, including trailing zeros.</summary>
    /// <param name="value">Decimal value to decompose.</param>
    /// <returns>The pair representing coefficient × 10^(-scale).</returns>
    public static (BigInteger Coefficient, int Scale) Decompose(decimal value)
    {
        Span<int> bits = stackalloc int[4];
        
        decimal.GetBits(value, bits);

        var coefficient = new BigInteger((uint)bits[0]) + (new BigInteger((uint)bits[1]) << 32) + (new BigInteger((uint)bits[2]) << 64);

        if (bits[3] < 0)
            coefficient = -coefficient;

        return (coefficient, (bits[3] >> 16) & 0xff);
    }
}
