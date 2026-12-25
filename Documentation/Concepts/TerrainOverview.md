# Terrain and drainage

Terrain processing uses rectangular [Field&lt;TValue&gt;](xref:MathForge.Fields.Field%601) storage for elevation and derived rasters. A coordinate `(x, y)` maps to the row-major index `y * Width + x`.

## Elevation and output fields

Erosion and water-mask algorithms expect finite, normalized elevations in [0, 1]. These are dimensionless model values, not elevations in metres. Flow accumulation accepts finite elevations and reports a contributor count, not a velocity, rainfall intensity or physical water volume.

Allocate output fields with the same dimensions as the input. Operations that expect a distinct destination reject aliasing. Fields own their buffers and may use pooled storage; dispose them when finished and do not use spans after disposal.

## Hydrological operations

| Operation | Result |
| --- | --- |
| FlowAccumulation | Count of cells contributing to each cell, including that cell itself. |
| LakeFilling | Inland depressions identified at a specified water level; output can represent a normalized depth mask. |
| RiverCarving | A river water mask or a derived elevation field. |
| CoastalErosion | An elevation or water-related derived field, distinguishing boundary-connected water from inland lakes. |

Flow accumulation builds a depression-resolved drainage tree using eight-neighbor adjacency and boundary outlets. Lake filling uses four-neighbor boundary connectivity. The two operations solve different connectivity problems.

## Mutation and conservation

Thermal and hydraulic erosion transform the elevation field in place. Thermal redistribution on normalized finite inputs conserves total elevation up to rounding. Hydraulic erosion simulates seeded droplets and clamps elevation; it is not a closed mass-conserving fluid solver. Its parameters are simulation controls rather than calibrated physical units.

Cancellation interrupts supported operations and may leave an input or destination partially updated; treat cancelled output as incomplete.

See [compute terrain drainage](../guides/TerrainDrainage.md) for the simplest hydrology pipeline and [MathForge.Procedural](../modules/MathForge.Procedural/README.md) for erosion and water masks.
