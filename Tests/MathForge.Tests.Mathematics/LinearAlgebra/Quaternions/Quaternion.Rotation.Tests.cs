using MathForge.LinearAlgebra.Quaternions;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Quaternions;

public class Quaternion_Rotation_Tests
{
    [Theory]
    [InlineData(float.MaxValue)]
    [InlineData(float.Epsilon)]
    public void Normalize_ReturnsUnitQuaternion_WhenFiniteComponentsAreExtreme(float component)
    {
        var quaternion = new Quaternion(component, component, 0, 0);

        var normalized = quaternion.Normalized;

        Assert.Equal(MathF.Sqrt(0.5f), normalized.X, 6);
        Assert.Equal(MathF.Sqrt(0.5f), normalized.Y, 6);
        Assert.Equal(1, normalized.Length, 6);
    }

    [Fact]
    public void Quaternion_RejectsOperations_WhenInputsAreUndefined()
    {
        var zero = default(Quaternion);
        var invalid = new Quaternion(float.NaN, 0, 0, 1);

        var normalizeError = Record.Exception(() => zero.Normalized);
        var inverseError = Record.Exception(() => zero.Inverse());
        var rotateError = Record.Exception(() => invalid.Rotate(Float3.UnitX));
        var axisError = Record.Exception(() => Quaternion.FromAxisAngle(Float3.Zero, 1));

        Assert.IsType<InvalidOperationException>(normalizeError);
        Assert.IsType<InvalidOperationException>(inverseError);
        Assert.IsType<InvalidOperationException>(rotateError);
        Assert.IsType<ArgumentException>(axisError);
    }

    [Fact]
    public void Quaternion_UsesRightHandedConvention_WhenCombiningAxisAngleRotations()
    {
        var aboutX = Quaternion.FromAxisAngle(Float3.UnitX, MathF.PI / 2);
        var aboutZ = Quaternion.FromAxisAngle(new Float3(0, 0, 10), MathF.PI / 2);

        var aboutZResult = aboutZ.Rotate(Float3.UnitX);
        var composed = (aboutZ * aboutX).Rotate(Float3.UnitY);

        Assert.True(aboutZResult.NearlyEquals(Float3.UnitY, 1e-6f));
        Assert.True(composed.NearlyEquals(Float3.UnitZ, 1e-6f));
    }

    [Fact]
    public void Quaternion_RotatesWithoutScalingAndHasInverse_WhenNotNormalized()
    {
        var rotation = new Quaternion(0, 0, 2, 2);
        var vector = new Float3(3, 5, 7);

        var rotated = rotation.Rotate(vector);
        var restored = rotation.Inverse().Rotate(rotated);
        var identity = rotation * rotation.Inverse();

        Assert.True(rotated.NearlyEquals(new Float3(-5, 3, 7), 1e-6f));
        Assert.True(restored.NearlyEquals(vector, 1e-6f));
        Assert.Equal(Quaternion.Identity, identity);
    }
}
