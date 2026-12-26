using MathForge.Measurements.Units;

namespace MathForge.Tests.Measurements;

public sealed class UnitPrefix_Application_Tests
{
    [Fact]
    public void UnitPrefix_ScalesUnit_WhenPrefixesAreAllowed()
    {
        var meter = new Unit<double> { Id = "m", DisplayName = "m", QuantityId = "length", SystemId = "si", AllowPrefixes = true };
        var prefix = new Prefix { Id = "k", DisplayName = "k", Power = 3 };

        var kilometer = UnitPrefix.Apply(meter, prefix);

        Assert.Equal("km", kilometer.Id);
        Assert.Equal(1000, kilometer.Factor);
        Assert.Equal("length", kilometer.QuantityId);
    }

    [Fact]
    public void UnitPrefix_RejectsUnit_WhenOffsetExistsOrScaleIsUnrepresentable()
    {
        var celsius = new Unit<double> { Id = "C", DisplayName = "C", QuantityId = "temperature", SystemId = "si", AllowPrefixes = true, Offset = 273.15 };
        var integer = new Unit<int> { Id = "m", DisplayName = "m", QuantityId = "length", SystemId = "si", AllowPrefixes = true };

        var offsetError = Record.Exception(() => UnitPrefix.Apply(celsius, new Prefix { Power = 3 }));
        var scaleError = Record.Exception(() => UnitPrefix.Apply(integer, new Prefix { Power = -3 }));

        Assert.IsType<InvalidOperationException>(offsetError);
        Assert.IsType<InvalidOperationException>(scaleError);
    }
}
