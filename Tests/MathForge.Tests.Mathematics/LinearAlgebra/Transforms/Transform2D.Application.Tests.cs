using MathForge.LinearAlgebra.Transforms;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Transforms;

public class Transform2D_Application_Tests
{
    [Fact]
    public void Transform_AppliesScaleRotationThenTranslation_WhenComposed()
    {
        var transform = new Transform2D
        {
            Position = new Float2(10, 20),
            Scale = new Float2(-2, 3),
            Rotation = MathF.PI / 2
        };
        var vector = new Float2(2, 1);

        var point = transform.TransformPoint(vector);
        var direction = transform.TransformDirection(vector);
        var restored = transform.InverseTransformPoint(point);
        var homogeneous = transform.ToMatrix() * new Vector3<float>(2, 1, 1);

        Assert.True(point.NearlyEquals(new Float2(7, 16), 1e-5f));
        Assert.True(direction.NearlyEquals(new Float2(-3, -4), 1e-5f));
        Assert.True(restored.NearlyEquals(vector, 1e-5f));
        Assert.True(point.NearlyEquals(new Float2(homogeneous.X, homogeneous.Y), 1e-5f));
        Assert.Equal(1f, homogeneous.Z);
    }

    [Fact]
    public void Transform_PreservesIdentityAndRejectsInverse_WhenTestingIdentityAndZeroScale()
    {
        var vector = new Float2(5, 8);
        var degenerate = default(Transform2D);

        var point = Transform2D.Identity.TransformPoint(vector);
        var error = Record.Exception(() => degenerate.InverseTransformDirection(vector));

        Assert.Equal(vector, point);
        Assert.IsType<InvalidOperationException>(error);
    }
}
