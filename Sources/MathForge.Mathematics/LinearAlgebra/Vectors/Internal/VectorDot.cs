using System;

namespace MathForge.LinearAlgebra.Internal;

internal static class VectorDot
{
    public static Int128 Sum(Int128 x, Int128 y)
    {
        var result = x;
        var overflow = 0;
       
        Add(ref result, ref overflow, y);
      
        return Finish(result, overflow);
    }

    public static Int128 Sum(Int128 x, Int128 y, Int128 z)
    {
        var result = x;
        var overflow = 0;
        
        Add(ref result, ref overflow, y);
        Add(ref result, ref overflow, z);
        
        return Finish(result, overflow);
    }

    public static Int128 Sum(Int128 x, Int128 y, Int128 z, Int128 w)
    {
        var result = x;
        var overflow = 0;
        
        Add(ref result, ref overflow, y);
        Add(ref result, ref overflow, z);
        Add(ref result, ref overflow, w);
       
        return Finish(result, overflow);
    }

    // The exact accumulated value is sum + overflow * 2^128.
    private static void Add(ref Int128 sum, ref int overflow, Int128 value)
    {
        var next = unchecked(sum + value);
        
        if (sum >= 0 && value >= 0 && next < 0)
            overflow++;
        else if (sum < 0 && value < 0 && next >= 0)
            overflow--;
        
        sum = next;
    }

    private static Int128 Finish(Int128 sum, int overflow)
    {
        return overflow != 0 
            ? throw new OverflowException("The dot product is outside the Int128 range.") 
            : sum;
    }
}
