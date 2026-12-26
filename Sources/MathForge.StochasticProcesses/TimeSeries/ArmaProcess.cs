using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses.TimeSeries;

/// <summary>
/// ARMA recursion with zero initial history. Empty coefficient sets give pure MA or AR models.
/// </summary>
public sealed class ArmaProcess
{
    private readonly double[] _ar;
    private readonly double[] _ma;
    private readonly double[] _values;
    private readonly double[] _errors;
    private readonly double _intercept;

    /// <summary>
    /// Coefficients are ordered from lag one. Both lag sums enter with positive signs.
    /// </summary>
    public ArmaProcess(ReadOnlySpan<double> autoregressive, ReadOnlySpan<double> movingAverage, double intercept = 0)
    {
        MathGuard.ThrowIfNotFinite(intercept);

        _ar = Copy(autoregressive);
        _ma = Copy(movingAverage);
        
        _intercept = intercept;
        
        _values = new double[_ar.Length];
        _errors = new double[_ma.Length];
    }

    /// <summary>
    /// Advances the recursion using a supplied innovation.
    /// </summary>
    public double Next(double innovation)
    {
        MathGuard.ThrowIfNotFinite(innovation);

        var value = _intercept + innovation;
        
        for (var i = 0; i < _ar.Length; i++)
            value = Math.FusedMultiplyAdd(_ar[i], _values[i], value);
        
        for (var i = 0; i < _ma.Length; i++)
            value = Math.FusedMultiplyAdd(_ma[i], _errors[i], value);

        MathGuard.ThrowIfNotFinite(value);

        Push(_values, value);
        Push(_errors, innovation);
       
        return value;
    }

    /// <summary>
    /// Advances with a centered Gaussian innovation.
    /// </summary>
    public double Next(IRandom random, double standardDeviation = 1)
    {
        MathGuard.ThrowIfNull(random);
        MathGuard.ThrowIfNotNonNegativeFinite(standardDeviation);

        return Next(NumericUtils.AreEqual(standardDeviation, 0) ? 0 : standardDeviation * NormalSampler<double>.Sample(random));
    }

    private static double[] Copy(ReadOnlySpan<double> coefficients)
    {
        MathGuard.ThrowIfAnyNotFinite(coefficients);
        return coefficients.ToArray();
    }

    private static void Push(Span<double> history, double value)
    {
        if (history.IsEmpty)
            return;

        history[..^1].CopyTo(history[1..]);
        history[0] = value;
    }
}
