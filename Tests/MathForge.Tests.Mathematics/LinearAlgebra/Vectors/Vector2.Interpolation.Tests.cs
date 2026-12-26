using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Vectors;

public class Vector2_Interpolation_Tests
{
    [Fact]
    public void Lerp_ReturnsConstant_WhenExtrapolatingEqualExtremeCoordinates()
    {
        var value = new Vector2<double>(double.MaxValue, -double.MaxValue);

        var result = Vector2<double>.Lerp(value, value, 2d);

        Assert.Equal(value, result);
    }

    [Fact]
    public void Lerp_AvoidsIntermediateOverflow_WhenExtrapolationCancelsTerms()
    {
        var start = new Vector2<double>(double.MaxValue, -double.MaxValue);
        var end = new Vector2<double>(double.MaxValue / 2, -double.MaxValue / 2);

        var result = Vector2<double>.Lerp(start, end, 2d);

        Assert.Equal(Vector2<double>.Zero, result);
    }

    [Fact]
    public void Lerp_ReturnsFiniteMidpoint_WhenEndpointsAreOppositeExtremes()
    {
        var start = new Vector2<double>(double.MaxValue, -double.MaxValue);
        var end = new Vector2<double>(-double.MaxValue, double.MaxValue);

        var result = Vector2<double>.Lerp(start, end, 0.5d);

        Assert.Equal(Vector2<double>.Zero, result);
    }
}
