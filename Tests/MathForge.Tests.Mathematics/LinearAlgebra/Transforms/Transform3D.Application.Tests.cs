using MathForge.LinearAlgebra.Quaternions;
using MathForge.LinearAlgebra.Transforms;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Transforms;

public class Transform3D_Application_Tests
{
    [Fact]
    public void Transform_AppliesScaleRotationThenTranslation_WhenComposed()
    {
        var transform = new Transform3D
        {
            Position = new Float3(10, 20, 30),
            Scale = new Float3(-2, 3, 4),
            Rotation = Quaternion.FromAxisAngle(Float3.UnitZ, MathF.PI / 2)
        };
        var vector = new Float3(2, 1, 2);

        var point = transform.TransformPoint(vector);
        var direction = transform.TransformDirection(vector);
        var restored = transform.InverseTransformPoint(point);
        var homogeneous = transform.ToMatrix() * new Vector4<float>(2, 1, 2, 1);
        var homogeneousDirection = transform.ToMatrix() * new Vector4<float>(2, 1, 2, 0);

        Assert.True(point.NearlyEquals(new Float3(7, 16, 38), 1e-5f));
        Assert.True(direction.NearlyEquals(new Float3(-3, -4, 8), 1e-5f));
        Assert.True(restored.NearlyEquals(vector, 1e-5f));
        Assert.True(point.NearlyEquals(new Float3(homogeneous.X, homogeneous.Y, homogeneous.Z), 1e-5f));
        Assert.True(direction.NearlyEquals(new Float3(homogeneousDirection.X, homogeneousDirection.Y, homogeneousDirection.Z), 1e-5f));
        Assert.Equal(1f, homogeneous.W);
        Assert.Equal(0f, homogeneousDirection.W);
    }

    [Fact]
    public void Transform_PreservesIdentityAndRejectsInverse_WhenTestingIdentityAndZeroScale()
    {
        var vector = new Float3(5, 8, 13);
        var degenerate = new Transform3D { Rotation = Quaternion.Identity };

        var point = Transform3D.Identity.TransformPoint(vector);
        var error = Record.Exception(() => degenerate.InverseTransformDirection(vector));

        Assert.Equal(vector, point);
        Assert.IsType<InvalidOperationException>(error);
    }
}
