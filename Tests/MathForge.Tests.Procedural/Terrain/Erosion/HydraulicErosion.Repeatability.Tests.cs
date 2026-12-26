using MathForge.Fields;
using MathForge.Terrain.Erosion;

namespace MathForge.Tests.Procedural.Terrain.Erosion;

public sealed class HydraulicErosion_Repeatability_Tests
{
    [Fact]
    public void HydraulicErosion_RepeatsResults_WhenSeedIsFixed()
    {
        using var first = new Field<float>(5, 5);
        using var second = new Field<float>(5, 5);
        for (var y = 0; y < 5; y++)
        {
            for (var x = 0; x < 5; x++)
                first[x, y] = second[x, y] = (x + y) / 8f;
        }

        var settings = new HydraulicErosionSettings { Iterations = 20, MaxLifetime = 5, ErosionRadius = 1 };

        HydraulicErosion.Apply(first, settings, 42);
        HydraulicErosion.Apply(second, settings, 42);

        Assert.Equal(first.Values.ToArray(), second.Values.ToArray());
        Assert.All(first.Values.ToArray(), value => Assert.True(float.IsFinite(value)));
    }
}
