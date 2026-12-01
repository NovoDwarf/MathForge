# MathForge.Graphics

## Overview

Drawing, clipping, and image primitives built on MathForge types.

## Features

- `ColorF` and `RgbaBitmap` represent colors and channel-based images.
- Line and circle rasterizers, clippers, and fill algorithms are available.
- Some graphics types are still under development.

## Usage

```csharp
using MathForge.Graphics.Colors;

var color = new ColorF(0.2f, 0.4f, 0.8f);
float red = color.R.Value;
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
