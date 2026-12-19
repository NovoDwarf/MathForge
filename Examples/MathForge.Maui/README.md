# MathForge.Maui

## Overview

The Windows MAUI application presents MathForge algorithms through interactive controls, plots and drawing surfaces. It is an example application and is excluded from NuGet publication.

## Modules

| Area | Entry points |
| --- | --- |
| Probability | Distribution selection, parameters and plots |
| Graphics | Line and circle drawing, clipping and fractals |
| Measurements | Unit and quantity conversion |

## Build on Windows

Install the .NET 11 SDK and MAUI workload. From the repository root, run

```sh
dotnet build Examples/MathForge.Maui/MathForge.Maui.csproj -c Release
```

The desktop application is part of `MathForge.slnx` and is built separately from the Linux CI solution.
