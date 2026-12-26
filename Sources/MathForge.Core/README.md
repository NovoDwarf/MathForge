# MathForge.Core

Shared mathematical-entity metadata and category attributes. The domain libraries define each mathematical object's behavior; Core supplies the metadata types used to categorize and describe those objects.

## Selected APIs

- **Entities** — `MathEntity`
- **Metadata** — `CategoriesAttribute`

## Describe a category hierarchy

```csharp
using MathForge.Core.Attributes;

var categories = new CategoriesAttribute("Distributions", "Continuous");
var path = string.Join(" / ", categories.Path);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
