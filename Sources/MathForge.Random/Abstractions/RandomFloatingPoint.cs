using System.Numerics;

namespace MathForge.Random.Abstractions;

internal static class RandomFloatingPoint
{
    public static T Next<T>(IRandom random) where T : IFloatingPointIeee754<T>
    {
        if (typeof(T) == typeof(double))
            return T.CreateChecked(random.NextDouble());

        if (typeof(T) == typeof(float))
            return T.CreateChecked(random.NextSingle());

        if (typeof(T) == typeof(Half))
            return T.CreateChecked((random.NextUInt32() >> 21) * (1.0f / 2048));

        var remaining = T.One.GetSignificandBitLength();
        var two = T.One + T.One;
        var value = T.Zero;
        
        var randomBits = (ulong)0;
       
        var available = 0;
     
        while (remaining-- > 0)
        {
            if (available == 0)
            {
                randomBits = random.NextUInt64();
                available = 64;
            }

            var digit = (randomBits & (1UL << 63)) == 0 ? T.Zero : T.One;
            randomBits <<= 1;
            available--;
            value = (value + digit) / two;
        }

        return value;
    }
}
