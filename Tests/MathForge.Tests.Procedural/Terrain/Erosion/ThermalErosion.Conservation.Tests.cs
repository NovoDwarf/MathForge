using MathForge.Fields;
using MathForge.Terrain.Erosion;
namespace MathForge.Tests.Procedural.Terrain.Erosion;
public sealed class ThermalErosion_Conservation_Tests
{
    [Fact]
    public void ThermalErosion_ConservesMass_WhenRedistributingHeight()
    {
        using var terrain = new Field<float>(128, 128);
        terrain.Fill(0.2f);
        terrain[64, 64] = 0.95f;
        var before = terrain.Values.ToArray().Sum(value => (double)value);

        ThermalErosion.Apply(terrain, new ThermalErosionSettings { Iterations = 20 });

        Assert.InRange(terrain.Values.ToArray().Sum(value => (double)value), before - 0.001, before + 0.001);
        Assert.True(terrain[64, 64] < 0.95f);
        Assert.All(terrain.Values.ToArray(), value => Assert.InRange(value, 0.2f, 0.95f));
    }

    [Fact]
    public void ThermalErosion_AvoidsDifferenceOverflow_WhenFiniteHeightsAreExtreme()
    {
        using var terrain = new Field<float>(2, 1);
        terrain[0, 0] = float.MaxValue;
        terrain[1, 0] = -float.MaxValue;
        var settings = new ThermalErosionSettings { Iterations = 1, Strength = 1f, Talus = 0f };

        ThermalErosion.Apply(terrain, settings);

        Assert.Equal(0f, terrain[0, 0]);
        Assert.Equal(0f, terrain[1, 0]);
    }
}