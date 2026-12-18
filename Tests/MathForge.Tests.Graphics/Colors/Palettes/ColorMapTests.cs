using MathForge.Fields;
using MathForge.Graphics.Colors;
using MathForge.Graphics.Colors.Palettes;
using MathForge.Graphics.Imaging.Bitmaps;
using MathForge.Graphics.Imaging.Compositing;
using MathForge.Numerics.Scalars;
using Xunit;

namespace MathForge.Tests.Graphics.Colors.Palettes;

public sealed class ColorMapTests
{
    [Fact]
    public void ColorRampRejectsMismatchedDimensions()
    {
        using var field = new Field<float>(2, 1);
        using var bitmap = new RgbaBitmap(new Field<NormalizedFloat>(1, 1), new Field<NormalizedFloat>(1, 1), new Field<NormalizedFloat>(1, 1), new Field<NormalizedFloat>(1, 1));
       
        Assert.Throws<ArgumentException>(() => ColorRamp.Apply(field, bitmap, ColorF.White, ColorF.White, false, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void ColorRampInterpolatesAndInvertsEndpoints()
    {
        using var field = new Field<float>(3, 1);
       
        field[0, 0] = 0f;
        field[1, 0] = 0.5f;
        field[2, 0] = 1f;
       
        using var bitmap = new RgbaBitmap(new Field<NormalizedFloat>(3, 1), new Field<NormalizedFloat>(3, 1), new Field<NormalizedFloat>(3, 1), new Field<NormalizedFloat>(3, 1));
        
        ColorRamp.Apply(field, bitmap, new ColorF(0, 0, 0, 1), new ColorF(1, 1, 1, 1), true, TestContext.Current.CancellationToken);
       
        Assert.Equal(1f, (float)bitmap.GetPixel(0, 0).R);
        Assert.Equal(0.5f, (float)bitmap.GetPixel(1, 0).R);
        Assert.Equal(0f, (float)bitmap.GetPixel(2, 0).R);
        Assert.Equal(0.75f, BlendFunctions.Screen(0.5f, 0.5f));
    }
}
