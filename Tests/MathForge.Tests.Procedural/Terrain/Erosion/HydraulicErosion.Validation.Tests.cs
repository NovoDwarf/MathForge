using MathForge.Fields;
using MathForge.Terrain.Erosion;
namespace MathForge.Tests.Procedural.Terrain.Erosion;
public sealed class HydraulicErosion_Validation_Tests
{
    [Fact]
    public void HydraulicErosion_ObservesCancellation_WhenIterationCountIsZero()
    {
        using var map = new Field<float>(3, 3);
        var settings = new HydraulicErosionSettings { Iterations = 0 };

        var exception = Record.Exception(() => HydraulicErosion.Apply(map, settings, 42, cancellationToken: new CancellationToken(true)));

        Assert.IsType<OperationCanceledException>(exception, exactMatch: false);
    }

    [Fact]
    public void HydraulicErosion_FailsBeforeMutation_WhenTerrainIsNonFinite()
    {
        using var map = new Field<float>(5, 5);
        map.Fill(0.5f);
        map[2, 2] = float.PositiveInfinity;
        var before = map.Values.ToArray();

        var exception = Record.Exception(() => HydraulicErosion.Apply(map, new HydraulicErosionSettings { Iterations = 10 }, 42));

        Assert.IsType<ArgumentException>(exception);
        Assert.Equal(before, map.Values.ToArray());
    }
}