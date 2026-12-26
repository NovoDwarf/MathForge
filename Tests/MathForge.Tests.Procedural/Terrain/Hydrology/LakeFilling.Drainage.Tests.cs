using MathForge.Fields;
using MathForge.Terrain.Hydrology;

namespace MathForge.Tests.Procedural.Terrain.Hydrology;

public sealed class LakeFilling_Drainage_Tests
{
    [Fact]
    public void LakeFilling_DistinguishesDepressions_WhenOnlyOneTouchesBoundary()
    {
        using var field = new Field<float>(5, 5);
        field.Values.Fill(1f);
        field[0, 0] = 0f;
        field[2, 2] = 0f;
        using var result = new Field<float>(5, 5);

        LakeFilling.Evaluate(field, result, 0.5f, 1f, LakeOutput.WaterDepth);

        Assert.Equal(0f, result[0, 0]);
        Assert.True(result[2, 2] > 0);
        Assert.Throws<ArgumentException>(() => LakeFilling.Evaluate(field, field, 0.5f, 1f, LakeOutput.WaterDepth));
    }
}
