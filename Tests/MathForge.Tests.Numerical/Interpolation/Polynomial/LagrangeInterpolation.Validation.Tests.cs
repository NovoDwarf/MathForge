using MathForge.Geometry.Primitives;
using MathForge.Numerical.Interpolation.Polynomial;
using Xunit;

namespace MathForge.Tests.Numerical.Interpolation.Polynomial;

public sealed class LagrangeInterpolation_Validation_Tests
{
    [Fact]
    public void Interpolate_ReportsPublicParameterName_WhenPointsAreEmpty()
    {
        Point2<int>[] points = [];

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => _ = LagrangeInterpolation.Interpolate<int>(points, 0));

        Assert.Equal(nameof(points), exception.ParamName);
        Assert.Equal(0, exception.ActualValue);
    }
}
