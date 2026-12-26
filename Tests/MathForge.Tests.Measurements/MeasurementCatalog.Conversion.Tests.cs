using MathForge.Measurements;
using MathForge.Measurements.Dimensions;
using MathForge.Measurements.Quantities;
using MathForge.Measurements.Units;

namespace MathForge.Tests.Measurements;

public sealed class MeasurementCatalog_Conversion_Tests
{
    private static Unit<double> Unit(string id, string quantity, double factor = 1, double offset = 0) => new()
    {
        Id = id, DisplayName = id, QuantityId = quantity, SystemId = "si", Factor = factor, Offset = offset
    };

    [Fact]
    public void MeasurementCatalog_ValidatesCanonicalUnitsAndReferences_WhenConstructed()
    {
        var quantity = new Quantity { Id = "temperature", DisplayName = "Temperature", CanonicalUnitId = "K", Dimension = Dimension.Dimensionless };
        var system = new UnitSystem { Id = "si", DisplayName = "SI" };
        var kelvin = Unit("K", "temperature");

        var catalog = new MeasurementCatalog<double>([quantity], [kelvin], [system], []);

        Assert.Same(kelvin, catalog.GetUnit("K"));
        Assert.Throws<ArgumentException>(() => new MeasurementCatalog<double>([quantity], [Unit("K", "temperature", 2)], [system], []));
        Assert.Throws<ArgumentException>(() => new MeasurementCatalog<double>([quantity], [Unit("K", "unknown")], [system], []));
    }

    [Fact]
    public void MeasurementConverter_UsesCanonicalScale_WhenQuantitiesMatch()
    {
        var kelvin = Unit("K", "temperature");
        var celsius = Unit("C", "temperature", offset: 273.15);
        var meter = Unit("m", "length");
        var converter = new MeasurementConverter<double>();

        var freezingInKelvin = converter.Convert(new Measurement<double>(0, celsius), kelvin);
        var freezingInCelsius = converter.Convert(new Measurement<double>(273.15, kelvin), celsius);

        Assert.Equal(273.15, freezingInKelvin.Value);
        Assert.Equal(0, freezingInCelsius.Value);
        Assert.Throws<ArgumentException>(() => converter.Convert(new Measurement<double>(0, celsius), meter));
    }
}
