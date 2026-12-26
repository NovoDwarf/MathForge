using MathForge.Fields;
using MathForge.Terrain.Erosion;
using MathForge.Terrain.Hydrology;
namespace MathForge.Tests.Procedural.Terrain.Hydrology;
public sealed class RiverCarving_Field_Tests
{
    [Fact]
    public void RiverCarving_RepeatsWithoutRaisingTerrain_WhenInputIsNormalized()
    {
        const int size = 128;
        using var terrain = new Field<float>(size, size);
        using var repeat = new Field<float>(size, size);
        using var carved = new Field<float>(size, size);
        using var riverMask = new Field<float>(size, size);
        using var coast = new Field<float>(size, size);
        using var lakes = new Field<float>(size, size);
        terrain.Generate((x, y) => 0.2f + 0.6f * (x + y) / (2f * (size - 1)));
        repeat.CopyFrom(terrain);
        var thermal = new ThermalErosionSettings { Iterations = 2 };
        var hydraulic = new HydraulicErosionSettings { Iterations = 500, MaxLifetime = 16 };
        var river = new RiverSettings(0.2f, 0.05f, 0.4f);

        ThermalErosion.Apply(terrain, thermal);
        ThermalErosion.Apply(repeat, thermal);
        HydraulicErosion.Apply(terrain, hydraulic, 42);
        HydraulicErosion.Apply(repeat, hydraulic, 42);
        var source = terrain.Values.ToArray();
        RiverCarving.Evaluate(terrain, carved, river, RiverOutput.Elevation);
        RiverCarving.Evaluate(terrain, riverMask, river, RiverOutput.WaterMask);
        LakeFilling.Evaluate(carved, lakes, 0.4f, 1f, LakeOutput.WaterDepth);
        CoastalErosion.EvaluateField(carved, coast, new(0.3f, 0.1f, 0.3f, 1), CoastalErosionOutput.Elevation);

        Assert.Equal(terrain.Values.ToArray(), repeat.Values.ToArray());
        Assert.Equal(source, terrain.Values.ToArray());
        Assert.Contains(riverMask.Values.ToArray(), value => value > 0f);
        Assert.Contains(carved.Values.ToArray().Zip(source), pair => pair.First < pair.Second);
        Assert.All(carved.Values.ToArray().Zip(source), pair => Assert.InRange(pair.First, 0f, pair.Second));
        foreach (var map in new[] { riverMask, lakes, coast })
            Assert.All(map.Values.ToArray(), value => Assert.InRange(value, 0f, 1f));
    }
}