using MathForge.Fields;
using MathForge.Graphics.Imaging.Bitmaps;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Colors.Palettes;

/// <summary>Maps scalar samples to colors along a gradient.</summary>
public static class ColorRamp
{
    /// <summary>Interpolates between the endpoint colors for each scalar sample and writes the result to the destination bitmap.</summary>
    public static void Apply(Field<float> source, RgbaBitmap destination, ColorF start, ColorF end, bool invert, CancellationToken cancellationToken = default)
    {
        MathGuard.ThrowIfNull(source);
        MathGuard.ThrowIfNull(destination);
        
        MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (source.Width, source.Height), nameof(destination), "Field and bitmap dimensions must match.");
       
        cancellationToken.ThrowIfCancellationRequested();

        for (var y = 0; y < source.Height; y++)
        {
            cancellationToken.ThrowIfCancellationRequested();
           
            for (var x = 0; x < source.Width; x++)
            {
                var t = Math.Clamp(source[x, y], 0f, 1f);
              
                if (invert)
                    t = 1f - t; 
                
                destination.SetPixel(x, y, new ColorF(
                    float.Lerp(start.R, end.R, t), float.Lerp(start.G, end.G, t),
                    float.Lerp(start.B, end.B, t), float.Lerp(start.A, end.A, t)));
            }
        }
    }
}
