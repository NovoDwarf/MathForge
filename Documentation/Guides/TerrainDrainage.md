# Compute terrain drainage

Generate a small elevation field and derive a second field containing the number of upstream cells that contribute to each grid location.

**Package:** MathForge.Procedural

## Allocate elevation and destination fields

```csharp
using MathForge.Fields;
using MathForge.Terrain.Hydrology;
```

The input stores finite elevation samples on a rectangular grid. Create a distinct destination with the same width and height.

[!code-csharp[](../examples/Program.cs#Terrain)]

[FlowAccumulation](xref:MathForge.Terrain.Hydrology.FlowAccumulation) computes an eight-connected, depression-resolved drainage tree. Each cell contributes one count to itself and its downstream chain. Boundary cells serve as outlets.

The output includes each cell itself: all counts are at least one, and the combined counts of the boundary outlets account for the original 25 input cells.

## Apply downstream terrain operations

Use a separate destination for water masks or derived elevations. The hydrology result is a contributing-cell count, not physical water volume. Erosion algorithms have different mutation and conservation properties.

See [terrain concepts](../concepts/TerrainOverview.md) and the [full terrain pipeline](../modules/MathForge.Procedural/README.md).
