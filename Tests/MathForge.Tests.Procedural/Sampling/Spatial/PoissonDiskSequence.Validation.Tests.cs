using MathForge.Sampling.Spatial;

namespace MathForge.Tests.Procedural.Sampling.Spatial;

public sealed class PoissonDiskSequence_Validation_Tests
{
    [Fact]
    public void Constructor_RejectsInvalidSettings()
    {
        var options = new PoissonDiskOptions<double> { Width = 10, Height = 10, Radius = 1 };

        // Act and assert
        Assert.Throws<ArgumentNullException>(() => new PoissonDiskSequence<double>(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PoissonDiskSequence<double>(options with { Width = 0 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PoissonDiskSequence<double>(options with { Height = double.NaN }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PoissonDiskSequence<double>(options with { Radius = double.PositiveInfinity }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PoissonDiskSequence<double>(options with { Radius = -1 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PoissonDiskSequence<double>(options with { MaxAttempts = 0 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PoissonDiskSequence<double>(options with { Radius = double.Epsilon }));
    }
}
