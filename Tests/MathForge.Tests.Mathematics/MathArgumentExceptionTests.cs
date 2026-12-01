using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics.Exceptions;

namespace MathForge.Tests.Mathematics;

public sealed class MathArgumentExceptionTests
{
    [Fact]
    public void ExistingGuards_CaptureArgumentNames()
    {
        const double notFinite = double.PositiveInfinity;
        const double notANumber = double.NaN;
        const double outside = 2.0;
        
        var range = new Range<double>(0, 1);

        Assert.Equal(nameof(notFinite), Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfNotFinite(notFinite)).ParamName);
        Assert.Equal(nameof(notANumber), Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfIsNaN(notANumber)).ParamName);
        Assert.Equal(nameof(outside), Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfNotInRange(outside, range)).ParamName);
    }

    [Fact]
    public void NewGuards_RejectInvalidValuesAndCaptureArgumentName()
    {
        const double value = -1d;
      
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfNegative(value));
      
        Assert.Equal(nameof(value), exception.ParamName);
        Assert.Equal(value, exception.ActualValue);
        Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfZero(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfNegativeOrZero(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfPositive(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfPositiveOrZero(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfIsInfinity(double.NegativeInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfLessThan(1, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfLessThanOrEqual(2, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfGreaterThan(3, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfGreaterThanOrEqual(2, 2));
    }

    [Fact]
    public void Guards_PreserveComparisonSemanticsAndExceptionDetails()
    {
        MathArgumentException.ThrowIfNegative(-0d);
        MathArgumentException.ThrowIfNegative(double.NaN);
        MathArgumentException.ThrowIfPositive(double.NaN);
        MathArgumentException.ThrowIfLessThan(double.NaN, 0);
        MathArgumentException.ThrowIfIsInfinity(double.NaN);
        MathArgumentException.ThrowIfZero(1m);
        
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfNotFinite(double.NaN, "input", "Custom"));
       
        Assert.Equal("input", exception.ParamName);
        Assert.Equal(double.NaN, exception.ActualValue);
        Assert.StartsWith("Custom", exception.Message);
       
        var nan = Assert.Throws<ArgumentOutOfRangeException>(() => MathArgumentException.ThrowIfIsNaN(double.NaN));
       
        Assert.Equal("double.NaN", nan.ParamName);
        Assert.Null(nan.ActualValue);
    }
}
