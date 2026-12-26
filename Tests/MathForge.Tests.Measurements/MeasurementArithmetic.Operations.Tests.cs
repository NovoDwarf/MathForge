using MathForge.Measurements;
using MathForge.Measurements.Dimensions;
using MathForge.Measurements.Quantities;
using MathForge.Measurements.Units;

namespace MathForge.Tests.Measurements;

public sealed class MeasurementArithmetic_Operations_Tests
{
    [Fact]
    public void MeasurementArithmetic_ConvertsSumsAndDerivesDimensions_WhenCombiningUnits()
    {
        var dimension = new Dimension(new Dictionary<string, int> { ["L"] = 1 });
        var quantity = new Quantity { Id = "length", DisplayName = "Length", CanonicalUnitId = "m", Dimension = dimension };
        var system = new UnitSystem { Id = "si", DisplayName = "SI" };
        var meter = new Unit<double> { Id = "m", DisplayName = "m", QuantityId = "length", SystemId = "si" };
        var centimeter = new Unit<double> { Id = "cm", DisplayName = "cm", QuantityId = "length", SystemId = "si", Factor = 0.01 };
        var catalog = new MeasurementCatalog<double>([quantity], [meter, centimeter], [system], []);
        var arithmetic = new MeasurementArithmetic<double>(catalog);
        var left = new Measurement<double>(2, meter);
        var right = new Measurement<double>(50, centimeter);

        Assert.Equal(2.5, arithmetic.Add(left, right).Value);
        var area = arithmetic.Multiply(left, right);
        Assert.Equal(100, area.Value);
        Assert.Equal(0.01, area.Unit.Factor);
        Assert.Equal(2, area.Unit.Dimension!.Exponents["L"]);
        Assert.True(arithmetic.Divide(left, left).Unit.Dimension!.IsDimensionless);
    }
}
