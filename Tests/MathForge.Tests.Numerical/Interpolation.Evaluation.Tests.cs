using MathForge.Numerical.Interpolation.Geometric;
using MathForge.Numerical.Interpolation.Spline;

namespace MathForge.Tests.Numerical;

public sealed class Interpolation_Evaluation_Tests
{
    [Theory]
    [InlineData(0, 2)]
    [InlineData(0.5, 6)]
    [InlineData(1, 10)]
    public void HermiteInterpolation_RespectsEndpointsAndTangents_WhenEvaluatingCurve(double t, double expected)
    {
        var result = HermiteInterpolation.Interpolate(2.0, 10.0, 8.0, 8.0, t);

        Assert.Equal(expected, result, 12);
    }

    [Theory]
    [InlineData(0, 0, 2)]
    [InlineData(1, 0, 6)]
    [InlineData(0, 1, 10)]
    [InlineData(0.25, 0.25, 5)]
    public void BarycentricInterpolation_WeightsVertices_WhenInterpolating(double secondWeight, double thirdWeight, double expected)
    {
        var result = BarycentricInterpolation.Interpolate(2.0, 6.0, 10.0, secondWeight, thirdWeight);

        Assert.Equal(expected, result, 12);
    }
}
