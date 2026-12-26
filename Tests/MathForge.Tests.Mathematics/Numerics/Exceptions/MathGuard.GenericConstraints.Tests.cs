using System.Numerics;
using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Exceptions;

public sealed class MathGuard_GenericConstraints_Tests
{
    [Fact]
    public void MathGuard_SupportsUnorderedNumbers_WhenValuesAreComplex()
    {
        var finite = new Complex(2d, 0d);
        var nonfinite = new Complex(double.NaN, 2d);
        var invalid = new[] { finite, nonfinite };

        var valid = Record.Exception(() =>
        {
            MathGuard.ThrowIfNotFinite(finite);
            MathGuard.ThrowIfZero(finite);
            MathGuard.ThrowIfNotZero(Complex.Zero);
            MathGuard.ThrowIfNotInteger(finite);
        });
        
        var nan = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfIsNaN(nonfinite));
        var collection = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotFinite(invalid));

        Assert.Null(valid);
        Assert.Equal(nameof(nonfinite), nan.ParamName);
        Assert.Null(nan.ActualValue);
        Assert.Equal(nameof(invalid), collection.ParamName);
        Assert.IsType<Complex>(collection.ActualValue);
    }
}
