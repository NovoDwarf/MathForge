# MathForge.Measurements

Dimensional arithmetic, measurement values and unit conversion. Quantities describe what is measured, dimensions describe relationships between quantities, and units define how values are expressed. Catalogs and schemas support definition and validation of measurement systems.

## Selected APIs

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
