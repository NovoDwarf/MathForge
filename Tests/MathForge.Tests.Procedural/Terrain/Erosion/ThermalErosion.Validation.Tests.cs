using MathForge.Fields;
using MathForge.Terrain.Erosion;

namespace MathForge.Tests.Procedural.Terrain.Erosion;

public sealed class ThermalErosion_Validation_Tests
{
    [Fact]
    public void ThermalErosion_PreservesHeight_WhenIterationsAreZero()
    {
        using var field = new Field<float>(3, 3);
        field[1, 1] = 1f;

        ThermalErosion.Apply(field, new ThermalErosionSettings { Iterations = 0 });

        Assert.Equal(1f, field[1, 1]);
    }

    [Fact]
    public void ThermalErosion_ThrowsOperationCanceledException_WhenTokenIsCancelled()
    {
        using var field = new Field<float>(3, 3);
        field[1, 1] = 1f;
        var token = new CancellationToken(true);

        var error = Record.Exception(() => ThermalErosion.Apply(field, new ThermalErosionSettings(), token));

        Assert.IsType<OperationCanceledException>(error, exactMatch: false);
    }
}
