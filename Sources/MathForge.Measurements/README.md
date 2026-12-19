# MathForge.Measurements

## Overview

MathForge.Measurements connects physical quantities with their numerical representations. A quantity describes what is measured, a dimension describes how it relates to other quantities, and a unit determines how a value is expressed.

The module brings together dimensional arithmetic, conversion between units and the definition of measurement systems through catalogs and schemas.

## API

- **Quantities and dimensions** — `Dimension`, `Quantity`, `Measurement<T>`
- **Units and prefixes** — `Unit<T>`, `UnitSystem`, `Prefix`, `UnitPrefix`
- **Conversion** — `MeasurementConverter<T>`, `LinearConversion<T>`, `AffineConversion<T>`
- **Arithmetic** — `MeasurementArithmetic<T>`
- **Catalogs** — `MeasurementCatalog<T>`, `UnitCatalog<T>`, `QuantityCatalog`
- **Schemas** — `MeasurementSchema`, `MeasurementSchemaValidator`, `MeasurementSchemaLoader<T>`

## Convert kilometres to metres

```csharp
using MathForge.Measurements.Conversions;

var kilometres = new LinearConversion<decimal>(1000m);
decimal metres = kilometres.ToCanonical(1.25m); // 1250
```

For values that already carry units, use `MeasurementConverter<T>.Convert`. The source and target must share the same quantity identifier.

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
