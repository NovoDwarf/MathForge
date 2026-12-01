# MathForge.Core

## Overview

Shared abstractions and metadata for mathematical entities.

## Features

- `MathEntity` is the base class for configurable entities.
- `EntityParameterAttribute` and `CategoriesAttribute` describe parameters and categories.

## Usage

```csharp
using MathForge.Core.Attributes;

var categories = new CategoriesAttribute("Distributions", "Continuous");
var path = categories.Path;
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
