using MathForge.Numerical.Differentiation.Fields;

namespace MathForge.Tests.Numerical;

public sealed class FieldDifferentiation_Derivatives_Tests
{
    [Fact]
    public void FieldDifferentiation_ReturnsExpectedSlopeAndZeroCurvature_WhenSurfaceIsPlanar()
    {
        float[] upper = [0f, 1f, 2f];
        float[] center = [2f, 3f, 4f];
        float[] lower = [4f, 5f, 6f];

        var result = SurfaceDerivatives.Sample(upper, center, lower, 1);
        var slope = SurfaceSlope.Sample(upper, center, lower, 1, 0.5f);

        Assert.Equal(1f, result.Dx);
        Assert.Equal(2f, result.Dy);
        Assert.Equal(0f, result.Laplacian);
        Assert.Equal(MathF.Sqrt(5f), slope);
    }
}
