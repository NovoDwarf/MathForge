using MathForge.Measurements.Schemas;

namespace MathForge.Tests.Measurements;

public sealed class MeasurementSchema_Validation_Tests
{
    private static MeasurementSchema CreateSchema() => new()
    {
        Quantities = [new QuantityDto { Id = "length", CanonicalUnitId = "m", Dimension = new() { ["L"] = 1 } }],
        Systems = [new UnitSystemDto { Id = "si" }],
        Units = [new UnitDto { Id = "m", QuantityId = "length", SystemId = "si", Factor = 1 }],
        Prefixes = [new PrefixDto { Id = "kilo", Power = 3 }]
    };

    [Fact]
    public void Loader_BuildsCatalog_WhenSchemaIsValid()
    {
        var schema = CreateSchema();
        var loader = new MeasurementSchemaLoader<double>();

        var catalog = loader.Load(schema);

        Assert.Equal(1, catalog.GetQuantity("length").Dimension.Exponents["L"]);
        Assert.Equal(3, catalog.GetPrefix("kilo").Power);
        Assert.Equal(1, catalog.GetUnit("m").Factor);
    }

    [Fact]
    public void Validator_ReportsErrors_WhenDuplicatesOrBrokenReferencesExist()
    {
        var schema = CreateSchema();
        schema.Units.Add(new UnitDto { Id = "m", QuantityId = "missing", SystemId = "si", Factor = 0 });

        var errors = new MeasurementSchemaValidator().Validate(schema);

        Assert.Contains(errors, error => error.Code == "InvalidId");
        Assert.Contains(errors, error => error.Code == "InvalidReference");
        Assert.Contains(errors, error => error.Code == "InvalidConversion");
        Assert.Throws<ArgumentException>(() => new MeasurementSchemaLoader<double>().Load(schema));
    }
}
