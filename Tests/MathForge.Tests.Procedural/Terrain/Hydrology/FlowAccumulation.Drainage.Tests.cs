using MathForge.Fields;
using MathForge.Terrain.Hydrology;
namespace MathForge.Tests.Procedural.Terrain.Hydrology;
public sealed class FlowAccumulation_Drainage_Tests
{
    [Theory]
    [InlineData(1, 9)]
    [InlineData(9, 1)]
    [InlineData(128, 128)]
    [InlineData(256, 256)]
    public void FlowAccumulation_DrainsAllCells_WhenOutletsAreOnBoundary(int width, int height)
    {
        using var source = new Field<float>(width, height);
        using var flow = new Field<float>(width, height);
        using var replay = new Field<float>(width, height);
        source.Generate((x, y) => MathF.Min(x, width - 1 - x) + MathF.Min(y, height - 1 - y));
        var before = source.Values.ToArray();

        FlowAccumulation.Compute(source, flow);
        FlowAccumulation.Compute(source, replay);

        var outletTotal = 0d;
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                outletTotal += flow[x, y];
        Assert.Equal((double)(width * height), outletTotal);
        Assert.Equal(before, source.Values.ToArray());
        Assert.Equal(flow.Values.ToArray(), replay.Values.ToArray());
        Assert.All(flow.Values.ToArray(), value => Assert.InRange(value, 1f, width * height));
    }
}