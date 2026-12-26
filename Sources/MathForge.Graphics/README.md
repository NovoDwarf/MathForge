# MathForge.Graphics

> **Release status:** Deferred from MathForge 1.1.0. This source project is not packaged in that release.

Rasterization and image primitives: normalized colors, ramps, RGBA bitmaps, blending, line and circle rasterization, and region filling. Rasterizers translate geometric primitives into pixel positions and coverage; the package does not provide a complete 3D rendering engine.

## Selected APIs

- **Colors and palettes** — `ColorF`, `ColorRamp`
- **Imaging and blending** — `RgbaBitmap`, `BlendFunctions`, `BlendMethod`
- **Line rasterization** — `BresenhamLineRasterizer`, `DdaLineRasterizer`, `WuLineRasterizer`
- **Circle rasterization** — `BresenhamCircleRasterizer`, `DdaCircleRasterizer`, `WuCircleRasterizer`
- **Region filling** — `FloodFiller`, `SpanFiller`, `ScanlineFiller`
- **Raster output** — `RasterPixel`, `RasterMask`

Generic type arguments are omitted above. Rasterizers take input, coordinate and coverage types.

## Read a normalized color channel

```csharp
using MathForge.Graphics.Colors;

var color = new ColorF(0.2f, 0.4f, 0.8f, 1f);
float red = color.R.Value; // 0.2
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
