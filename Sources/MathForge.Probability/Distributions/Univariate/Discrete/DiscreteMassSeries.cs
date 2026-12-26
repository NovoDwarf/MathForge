using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerical.RootFinding;

namespace MathForge.Distributions.Univariate.Discrete;

/// <summary>Bounded summation and numerical inversion for integer-valued probability laws.</summary>
internal static class DiscreteMassSeries<TInteger, TReal>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    internal const int MaximumTerms = 1_000_000;

    public static TReal LogCumulative(Func<TInteger, TReal> logMass, TInteger minimum, TInteger maximum)
    {
        if (maximum < minimum) return TReal.NegativeInfinity;

        var count = BigInteger.CreateChecked(maximum) - BigInteger.CreateChecked(minimum) + 1;
      
        MathGuard.ThrowIfGreaterThan(count, new BigInteger(MaximumTerms), MathGuardExceptionKind.Arithmetic, null, "The cumulative probability exceeds the direct summation budget.");

        var sum = TReal.NegativeInfinity;
        var value = minimum;
       
        while (true)
        {
            sum = LogMath.LogAddExp(sum, logMass(value));
            
            if (value == maximum) 
                return TReal.Min(TReal.Zero, sum);
            
            value = checked(value + TInteger.One);
        }
    }

    public static TInteger Quantile(Func<TInteger, TReal> logMass, TInteger minimum, TReal probability)
    {
        MathGuard.ThrowIfNotProbability(probability);
       
        if (TReal.IsZero(probability))
            return minimum;
       
        MathGuard.ThrowIfEquals(probability, TReal.One, MathGuardExceptionKind.Overflow, nameof(probability), "The quantile at probability 1 is infinite.");

        var target = TReal.Log(probability);
        var sum = TReal.NegativeInfinity;
        var value = minimum;
        
        for (var index = 0; index < MaximumTerms; index++)
        {
            sum = LogMath.LogAddExp(sum, logMass(value));
           
            if (sum >= target) 
                return value;
           
            if (index + 1 < MaximumTerms)
                value = checked(value + TInteger.One);
        }
        throw new ArithmeticException("The quantile exceeds the direct summation budget.");
    }

    /// <summary>Inverts a monotone predicate by searching within the nonnegative Int32 range and the supplied upper bound.</summary>
    public static TInteger QuantileBySearch(Func<TInteger, bool> reached, TInteger minimum, int maximum = int.MaxValue)
    {
        var lower = int.CreateChecked(minimum);
        var limit = int.CreateChecked(TInteger.CreateSaturating(maximum));
        
        if (lower > limit)
            throw new OverflowException("The minimum exceeds the supported search range.");
        
        if (reached(minimum))
            return minimum;

        var upper = (int)Math.Min(limit, (long)lower + 1);

        while (!Reached(upper))
        {
            if (upper == limit)
            {
                if (limit < maximum || maximum == int.MaxValue)
                    throw new OverflowException("The quantile exceeds the supported search range.");
               
                throw new ArithmeticException("The quantile exceeds the numerical work budget.");
            }
           
            lower = upper;
            upper = (int)Math.Min(limit, 2L * upper + 1);
        }
        
        return TInteger.CreateChecked(Bisection.LowerBound(Reached, lower, upper));

        bool Reached(int value) => reached(TInteger.CreateChecked(value));
    }
}
