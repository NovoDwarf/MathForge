using MathForge.Fields;
using MathForge.Terrain.Erosion;

namespace MathForge.Tests.Procedural.Terrain.Erosion;

public sealed class CoastalErosion_Field_Tests
{
    [Fact]
    public void CoastalErosion_DeepensOnlyBoundaryConnectedWaterAndPreservesSource_WhenFlooding()
    {
        using var source = new Field<float>(7, 7);
        using var output = new Field<float>(7, 7);
        source.Fill(0.8f);
        source[0, 3] = source[1, 3] = 0.1f;
        source[5, 5] = 0.1f;
        var before = source.Values.ToArray();
        var settings = new CoastalErosionSettings(0.5f, 0.2f, 0.5f, 2);

        CoastalErosion.EvaluateField(source, output, settings, CoastalErosionOutput.WaterDepth);

        Assert.True(output[0, 3] > 0f);
        Assert.Equal(0f, output[5, 5]);
        Assert.Equal(before, source.Values.ToArray());
        Assert.All(output.Values.ToArray(), value => Assert.InRange(value, 0f, 1f));
    }

    [Fact]
    public void CoastalErosion_RejectsBeforeWriting_WhenOutputsAreAliasedMismatchedOrInvalid()
    {
        using var source = new Field<float>(3, 3);
        using var mismatch = new Field<float>(2, 3);
        using var output = new Field<float>(3, 3);
        output.Fill(0.9f);
        var settings = new CoastalErosionSettings(0.5f, 0.2f, 0.5f, 0);

        var alias = Record.Exception(() => CoastalErosion.EvaluateField(source, source, settings, CoastalErosionOutput.Elevation));
        var shape = Record.Exception(() => CoastalErosion.EvaluateField(source, mismatch, settings, CoastalErosionOutput.Elevation));
        var invalid = Record.Exception(() => CoastalErosion.EvaluateField(source, output, settings, (CoastalErosionOutput)99));

        Assert.IsType<ArgumentException>(alias);
        Assert.IsType<ArgumentException>(shape);
        Assert.IsType<ArgumentOutOfRangeException>(invalid);
        Assert.All(output.Values.ToArray(), value => Assert.Equal(0.9f, value));
    }

    [Fact]
    public void CoastalErosion_DisablesBeachWithoutNaN_WhenBeachWidthIsZero()
    {
        var settings = new CoastalErosionSettings(0.5f, 0f, 0f, 0);

        var sample = CoastalErosion.EvaluatePoint(0.5f, settings);

        Assert.Equal(0f, sample.Beach);
        Assert.True(float.IsFinite(sample.Elevation));
        Assert.True(float.IsFinite(sample.WaterDepth));
    }

    [Fact]
    public void CoastalErosion_RejectsWork_WhenTerrainIsNonFiniteOrOperationIsCancelled()
    {
        using var source = new Field<float>(3, 3);
        using var destination = new Field<float>(3, 3);
        source[1, 1] = float.NaN;
        var settings = new CoastalErosionSettings(0.5f, 0.2f, 0.5f, 0);

        var invalid = Record.Exception(() => CoastalErosion.EvaluateField(source, destination, settings, CoastalErosionOutput.Beach));
        var cancelled = Record.Exception(() => CoastalErosion.EvaluateField(source, destination, settings, CoastalErosionOutput.Elevation, new CancellationToken(true)));

        Assert.IsType<ArgumentException>(invalid);
        Assert.IsType<OperationCanceledException>(cancelled, exactMatch: false);
    }
}