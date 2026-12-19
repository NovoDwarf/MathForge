# MathForge.Graphics

## Overview

MathForge.Graphics focuses on computer graphics, from representing a scene to producing and transforming images. The field brings together geometry, color, light and the way visual information is sampled and displayed.

Two complementary problems shape the module’s scope. Rendering turns a description of a scene into an image. Image processing works with existing visual data to change its appearance or extract information from it.

## API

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
