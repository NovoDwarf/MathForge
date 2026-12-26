using MathForge.Noise.Gradient.Perlin;
using MathForge.Noise.Value;

namespace MathForge.Tests.Procedural;

public sealed class LatticeNoise_Normalization_Tests
{
    [Theory]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    [InlineData(false, 3)]
    [InlineData(false, 4)]
    [InlineData(true, 1)]
    [InlineData(true, 2)]
    [InlineData(true, 3)]
    [InlineData(true, 4)]
    public void LatticeNoise_IsBoundedContinuousAndRepeatable_WhenNormalized(bool useValueNoise, int dimensions)
    {
        var sample = CreateSampler(useValueNoise);
        var replay = CreateSampler(useValueNoise);
        var coordinates = new[] { -0.61, 0.35, 0.73, -0.28 };
        const double delta = 0.00001;

        for (var axis = 0; axis < dimensions; axis++)
        {
            var original = coordinates[axis];

            for (var boundary = -2; boundary <= 2; boundary++)
            {
                coordinates[axis] = boundary - delta;
                var left = sample(coordinates, dimensions);
               
                coordinates[axis] = boundary;
                var middle = sample(coordinates, dimensions);
               
                coordinates[axis] = boundary + delta;
                var right = sample(coordinates, dimensions);

                Assert.InRange(Math.Abs(left - middle), 0, 0.0001);
                Assert.InRange(Math.Abs(right - middle), 0, 0.0001);
            }

            for (var step = -13; step <= 13; step++)
            {
                coordinates[axis] = step / 7.0;
                var value = sample(coordinates, dimensions);
                Assert.InRange(value, 0, 1);
                Assert.Equal(value, replay(coordinates, dimensions));
            }

            coordinates[axis] = original;
        }
    }

    private static Func<double[], int, double> CreateSampler(bool useValueNoise)
    {
        if (useValueNoise)
        {
            var noise = new ValueNoise<double>(new() { Seed = 42, Normalize01 = true });
            return (p, dimensions) => dimensions switch
            {
                1 => noise.Sample(p[0]),
                2 => noise.Sample(p[0], p[1]),
                3 => noise.Sample(p[0], p[1], p[2]),
                4 => noise.Sample(p[0], p[1], p[2], p[3]),
                _ => throw new ArgumentOutOfRangeException(nameof(dimensions))
            };
        }

        var perlin = new PerlinNoise<double>(new() { Seed = 42, Normalize01 = true });
        return (p, dimensions) => dimensions switch
        {
            1 => perlin.Sample(p[0]),
            2 => perlin.Sample(p[0], p[1]),
            3 => perlin.Sample(p[0], p[1], p[2]),
            4 => perlin.Sample(p[0], p[1], p[2], p[3]),
            _ => throw new ArgumentOutOfRangeException(nameof(dimensions))
        };
    }
}
