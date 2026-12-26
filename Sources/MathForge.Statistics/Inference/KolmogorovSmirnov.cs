using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Inference;

/// <summary>
/// Two-sided two-sample test under a continuous common null distribution.
/// </summary>
public static class KolmogorovSmirnov
{
    /// <summary>
    /// Computes the exact untied tail by lattice paths in O(nm) time. Inputs must be finite and distinct.
    /// </summary>
    public static (double D, double PValue) TwoSample(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        MathGuard.ThrowIfEmpty(x, message: "X samples must be non-empty.");
        MathGuard.ThrowIfEmpty(y, message: "Y samples must be non-empty.");

        var a = x.ToArray();
        var b = y.ToArray();
       
        Array.Sort(a);
        Array.Sort(b);
      
        var n = a.Length;
        var m = b.Length;
       
        var i = 0;
        var j = 0;
       
        var previous = double.NegativeInfinity;
       
        long distance = 0;
      
        while (i < n || j < m)
        {
            var value = j == m || (i < n && NumericUtils.LessThan(a[i], b[j])) ? a[i++] : b[j++];

            MathGuard.ThrowIfNotFinite(value, nameof(x), "Exact continuous-null test requires finite untied data.");
            MathGuard.ThrowIfEquals(previous, value, MathGuardExceptionKind.Argument, nameof(x), "Exact continuous-null test requires finite untied data.");

            previous = value;
            distance = Math.Max(distance, Math.Abs((long)i * m - (long)j * n));
        }

        var tail = new double[m + 1];
       
        for (i = 0; i <= n; i++)
        for (j = 0; j <= m; j++)
        {
            if (Math.Abs((long)i * m - (long)j * n) >= distance)
                tail[j] = 1;
            else if (j > 0)
                tail[j] = (i * tail[j] + j * tail[j - 1]) / ((double)i + j);
        }

        return (distance / ((double)n * m), tail[m]);
    }
}
