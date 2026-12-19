# MathForge.Core

## Overview

MathForge.Core defines the concepts that libraries across MathForge share. Its role is to give mathematical objects and algorithms a consistent way to describe themselves, expose their parameters and participate in applications that combine several modules.

Domain libraries own the meaning and behavior of each object. Core provides the common vocabulary that lets tools and applications work with those objects across domains.

## API

- **Entities** — `MathEntity`
- **Metadata** — `CategoriesAttribute`, `EntityParameterAttribute`

## Describe a category hierarchy

```csharp
using MathForge.Core.Attributes;

var categories = new CategoriesAttribute("Distributions", "Continuous");
var path = string.Join(" / ", categories.Path);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
