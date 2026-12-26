using MathForge.Fields;
using MathForge.Terrain.Hydrology;
namespace MathForge.Tests.Procedural.Terrain.Hydrology;
public sealed class LakeFilling_Field_Tests
{
    [Fact]
    public void LakeFilling_PreservesBoundaryAndSource_WhenBlendingEnclosedDepression()
    {
        using var source = new Field<float>(5, 5);
        using var target = new Field<float>(5, 5);
        source.Fill(0.8f);
        source[0, 0] = source[2, 2] = 0.1f;
        var before = source.Values.ToArray();

        LakeFilling.Evaluate(source, target, 0.5f, 0.5f, LakeOutput.Elevation);

        Assert.Equal(0.3f, target[2, 2], 5);
        Assert.Equal(0.1f, target[0, 0]);
        Assert.Equal(before, source.Values.ToArray());
    }
}