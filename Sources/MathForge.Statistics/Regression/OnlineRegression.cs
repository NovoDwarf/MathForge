using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Regression;

/// <summary>Immutable centered moments for online simple least-squares regression with an intercept.</summary>
/// <param name="Count">Number of observations.</param>
/// <param name="MeanX">Predictor mean.</param>
/// <param name="MeanY">Response mean.</param>
/// <param name="SumXX">Centered predictor sum of squares.</param>
/// <param name="SumXY">Centered cross-product sum.</param>
/// <param name="SumYY">Centered response sum of squares.</param>
/// <remarks>The default value is an empty accumulator. Persisting the six moments preserves the accumulated state.</remarks>
public readonly record struct OnlineRegression(long Count, double MeanX, double MeanY, double SumXX, double SumXY, double SumYY)
{
    /// <summary>Returns a new accumulator including the finite paired observation.</summary>
    /// <param name="x">Predictor.</param>
    /// <param name="y">Response.</param>
    /// <exception cref="ArithmeticException">Updated moments exceed the representable range.</exception>
    public OnlineRegression Add(double x, double y)
    {
        MathGuard.ThrowIfNotFinite(x);
        MathGuard.ThrowIfNotFinite(y);
        MathGuard.ThrowIfNegative(Count, MathGuardExceptionKind.InvalidOperation, null, "Observation count must be nonnegative.");

        if (Count == 0)
            return new OnlineRegression(1, x, y, 0, 0, 0);

        var count = checked(Count + 1);
       
        var deltaX = x - MeanX;
        var deltaY = y - MeanY;
       
        var meanX = MeanX + deltaX / count;
        var meanY = MeanY + deltaY / count;
       
        var sumXX = Math.FusedMultiplyAdd(deltaX, x - meanX, SumXX);
        var sumXY = Math.FusedMultiplyAdd(deltaX, y - meanY, SumXY);
        var sumYY = Math.FusedMultiplyAdd(deltaY, y - meanY, SumYY);

        MathGuard.ThrowIfNotFinite(meanX, MathGuardExceptionKind.Arithmetic, null, "Predictor mean exceeded the numeric range.");
        MathGuard.ThrowIfNotFinite(meanY, MathGuardExceptionKind.Arithmetic, null, "Response mean exceeded the numeric range.");
        MathGuard.ThrowIfNotFinite(sumXX, MathGuardExceptionKind.Arithmetic, null, "Predictor moment exceeded the numeric range.");
        MathGuard.ThrowIfNotFinite(sumXY, MathGuardExceptionKind.Arithmetic, null, "Cross moment exceeded the numeric range.");
        MathGuard.ThrowIfNotFinite(sumYY, MathGuardExceptionKind.Arithmetic, null, "Response moment exceeded the numeric range.");

        return new OnlineRegression(count, meanX, meanY, sumXX, sumXY, sumYY);
    }

    /// <summary>Least-squares slope, or null when the predictor does not vary.</summary>
    public double? Slope => SumXX > 0 ? SumXY / SumXX : null;

    /// <summary>Coefficient of determination, or zero when either variable does not vary.</summary>
    public double RSquared
    {
        get
        {
            if (SumXX <= 0 || SumYY <= 0)
                return 0;

            var correlation = SumXY / Math.Sqrt(SumXX) / Math.Sqrt(SumYY);
            return Math.Clamp(correlation * correlation, 0, 1);
        }
    }
}
