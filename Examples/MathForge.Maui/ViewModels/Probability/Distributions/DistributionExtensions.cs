using MathForge.Abstractions;
using MathForge.Core;
using MathForge.Random.Abstractions;

namespace MathForge.Maui.ViewModels.Probability.Distributions;

internal static class DistributionExtensions
{
    internal static double Characteristic(this MathEntity distribution, string name)
    {
        var property = distribution.GetType().GetProperty(name);
        return property?.GetValue(distribution) is IConvertible value
            ? value.ToDouble(null)
            : double.NaN;
    }

    internal static double ProbabilityDensity(this MathEntity distribution, double x) => distribution switch
    {
        IContinuousDistribution<double> continuous => continuous.ProbabilityDensity(x),
        IMixedDistribution<double> mixed => mixed.ContinuousDensity(x),
        IDiscreteDistribution<int, double> discrete => double.IsInteger(x) && x is >= int.MinValue and <= int.MaxValue
            ? discrete.ProbabilityMass((int)x) : 0,
        _ => throw new NotSupportedException(distribution.GetType().Name)
    };

    internal static double CumulativeDistribution(this MathEntity distribution, double x) => distribution switch
    {
        IUnivariateDistribution<double, double> real => real.CumulativeDistribution(x),
        IUnivariateDistribution<int, double> discrete => x < int.MinValue ? 0
            : x >= int.MaxValue ? 1 : discrete.CumulativeDistribution((int)Math.Floor(x)),
        _ => throw new NotSupportedException(distribution.GetType().Name)
    };

    internal static double Quantile(this MathEntity distribution, double p) => distribution switch
    {
        IUnivariateDistribution<double, double> real => real.Quantile(p),
        IUnivariateDistribution<int, double> discrete => discrete.Quantile(p),
        _ => throw new NotSupportedException(distribution.GetType().Name)
    };

    internal static double Sample(this MathEntity distribution, IRandom random) => distribution switch
    {
        IDistribution<double> real => real.Sample(random),
        IDistribution<int> discrete => discrete.Sample(random),
        _ => throw new NotSupportedException(distribution.GetType().Name)
    };
}
