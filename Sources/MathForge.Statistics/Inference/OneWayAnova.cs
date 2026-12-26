using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Numerics.Exceptions;
using MathForge.Statistics.Streaming;

namespace MathForge.Statistics.Inference;

/// <summary>
/// One-way F test for independent groups with equal population variances.
/// </summary>
public static class OneWayAnova
{
    /// <summary>
    /// Returns the F statistic, numerator and denominator degrees of freedom and upper tail.
    /// </summary>
    public static (double F, int BetweenDf, long WithinDf, double PValue) Test(params double[][] groups)
    {
        ArgumentNullException.ThrowIfNull(groups);
        MathGuard.ThrowIfLessThan(groups.Length, 2, nameof(groups));
       
        var all = new RunningStatistics<double>();
       
        var within = 0.0;
        var between = 0.0;
       
        foreach (var group in groups)
        {
            if (group is null)
                throw new ArgumentException("Groups must be nonempty.", nameof(groups));
          
            MathGuard.ThrowIfZero(group.Length, nameof(group));

            var part = new RunningStatistics<double>();
           
            foreach (var observation in group)
                part.Add(observation);

            if (all.Count > 0)
            {
                var delta = part.Mean - all.Mean;
                between += delta * delta * all.Count * part.Count / (all.Count + part.Count);
            }

            within += part.PopulationVariance * part.Count;
            all.Merge(part);
        }

        var df1 = groups.Length - 1;
        var df2 = all.Count - groups.Length;

        MathGuard.ThrowIfZero(df2);
        MathGuard.ThrowIfZero(within);

        var f = (between / df1) / (within / df2);
        var tail = new BetaFunctions<double>(df2 / 2.0, df1 / 2.0);
        
        return (f, df1, df2, tail.CumulativeDistribution(1 / (1 + between / within)));
    }
}
