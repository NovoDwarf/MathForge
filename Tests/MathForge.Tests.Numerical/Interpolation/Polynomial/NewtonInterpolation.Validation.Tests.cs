using MathForge.Geometry.Primitives;
using MathForge.Numerical.Interpolation.Polynomial;
using Xunit;

namespace MathForge.Tests.Numerical.Interpolation.Polynomial;

public sealed class NewtonInterpolation_Validation_Tests
{
    [Fact]
    public void Interpolate_ReportsPublicParameterName_WhenPointsAreEmpty()
    {
        Point2<int>[] values = [];

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => _ = NewtonInterpolation.Interpolate<int>(values, 0));

        Assert.Equal(nameof(values), exception.ParamName);
        Assert.Equal(0, exception.ActualValue);
    }
}
