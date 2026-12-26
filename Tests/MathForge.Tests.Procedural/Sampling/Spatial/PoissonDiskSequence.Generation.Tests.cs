using MathForge.Sampling.Spatial;

namespace MathForge.Tests.Procedural.Sampling.Spatial;

public sealed class PoissonDiskSequence_Generation_Tests
{
    [Fact]
    public void Generate_ProducesSeparatedPointsInTheDomain()
    {
        var options = new PoissonDiskOptions<double> { Width = 12, Height = 8, Radius = 0.75, Seed = 42 };
        var sampler = new PoissonDiskSequence<double>(options);

        var points = sampler.Generate().ToArray();

        Assert.True(points.Length > 30);
        Assert.All(points, point =>
        {
            Assert.True(point.X >= 0 && point.X < options.Width);
            Assert.True(point.Y >= 0 && point.Y < options.Height);
        });
        for (var first = 0; first < points.Length; first++)
        for (var second = first + 1; second < points.Length; second++)
        {
            var distance = double.Hypot(points[first].X - points[second].X, points[first].Y - points[second].Y);
            Assert.True(distance >= options.Radius);
        }
    }

    [Fact]
    public void Generate_RepeatsWithTheSameSeed()
    {
        var options = new PoissonDiskOptions<float> { Width = 5, Height = 3, Radius = 0.4f, Seed = 5 };
        var first = new PoissonDiskSequence<float>(options);
        var second = new PoissonDiskSequence<float>(options);

        var expected = first.Generate().ToArray();
        var repeated = first.Generate().ToArray();
        var independent = second.Generate().ToArray();

        Assert.Equal(expected, repeated);
        Assert.Equal(expected, independent);
    }

    [Fact]
    public void Generate_ProducesOnePointWhenRadiusExceedsDomainDiagonal()
    {
        var options = new PoissonDiskOptions<Half>
        {
            Width = (Half)2,
            Height = (Half)1,
            Radius = (Half)3,
            Seed = 7
        };
        var sampler = new PoissonDiskSequence<Half>(options);

        var points = sampler.Generate().ToArray();

        var point = Assert.Single(points);
        Assert.True(point.X >= Half.Zero && point.X < options.Width);
        Assert.True(point.Y >= Half.Zero && point.Y < options.Height);
    }

    [Fact]
    public void DefaultConstructor_UsesUnitSquare()
    {
        var sampler = new PoissonDiskSequence<double>();

        var point = sampler.Generate().First();

        Assert.Equal(1d, sampler.Options.Width);
        Assert.Equal(1d, sampler.Options.Height);
        Assert.Equal(0.1d, sampler.Options.Radius);
        Assert.True(point.X >= 0 && point.X < 1);
        Assert.True(point.Y >= 0 && point.Y < 1);
    }

    [Theory]
    [InlineData(1e-310)]
    [InlineData(1e300)]
    public void Generate_PreservesDistanceAtExtremeScales(double radius)
    {
        var options = new PoissonDiskOptions<double> { Width = 8 * radius, Height = 6 * radius, Radius = radius, Seed = 1 };
        var sampler = new PoissonDiskSequence<double>(options);

        var points = sampler.Generate().ToArray();

        Assert.True(points.Length > 10);
        for (var first = 0; first < points.Length; first++)
        for (var second = first + 1; second < points.Length; second++)
        {
            var distance = double.Hypot(points[first].X - points[second].X, points[first].Y - points[second].Y);
            Assert.True(distance >= radius);
        }
    }
}
