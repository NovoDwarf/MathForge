using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Generators.Xoshiro;
using MathForge.Random.Seeding;

namespace MathForge.Sampling.Spatial;

/// <summary>
/// Generates Poisson disk samples separated by a minimum distance in a rectangular domain.
/// </summary>
/// <typeparam name="T">Numeric representation of the sampling coordinates.</typeparam>
/// <remarks>
/// Uses Bridson's active-list algorithm with candidates uniformly distributed in the annulus
/// between one and two radii. A sparse grid stores only occupied cells.
/// </remarks>
public class PoissonDiskSequence<T> : ISampler<Point2<T>> where T : IFloatingPointIeee754<T>
{
    // Keep cell indices in the range of exactly represented integers in double.
    private const double MaxGridExtent = 1L << 52;
   
    private readonly double _radius;

    /// <summary>Creates a sampler over the unit square with a radius of 0.1.</summary>
    public PoissonDiskSequence() : this(new PoissonDiskOptions<T>
    {
        Width = T.One,
        Height = T.One,
        Radius = T.One / Numbers<T>.Ten
    }) { }

    /// <summary>
    /// Creates a sampler with the specified domain, distance, candidate budget and optional seed.</summary>
    /// <param name="options">Settings for the sampler.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A dimension or radius is not positive and finite, the candidate budget is not positive,
    /// or the domain exceeds the supported number of radius-sized cells on either axis.
    /// </exception>
    public PoissonDiskSequence(PoissonDiskOptions<T> options)
    {
        MathGuard.ThrowIfNull(options);
        MathGuard.ThrowIfNotPositiveFinite(options.Width);
        MathGuard.ThrowIfNotPositiveFinite(options.Height);
        MathGuard.ThrowIfNotPositiveFinite(options.Radius);
        MathGuard.ThrowIfNegativeOrZero(options.MaxAttempts);

        _radius = double.CreateChecked(options.Radius);
       
        MathGuard.ThrowIfGreaterThan(double.CreateChecked(options.Width) / _radius, MaxGridExtent, nameof(options), "Width exceeds the maximum grid extent.");
        MathGuard.ThrowIfGreaterThan(double.CreateChecked(options.Height) / _radius, MaxGridExtent, nameof(options), "Height exceeds the maximum grid extent.");

        Options = options;
        Seed = options.Seed ?? RandomSeed.Create64();
    }

    /// <summary>Gets the sampling options.</summary>
    public PoissonDiskOptions<T> Options { get; }

    /// <summary>Gets the resolved seed used for every enumeration.</summary>
    public ulong Seed { get; }

    /// <summary>
    /// Enumerates sample positions in the half-open rectangle [0, width) x [0, height).
    /// </summary>
    /// <remarks>
    /// The same seed and options reproduce the complete enumeration. The algorithm does not
    /// guarantee a maximal packing; the candidate budget controls the search effort.
    /// </remarks>
    public IEnumerable<Point2<T>> Generate()
    {
        var random = new Xoshiro256StarStar(Seed);
        var cells = new Dictionary<(long X, long Y), List<Point2<T>>>();
        var active = new List<Point2<T>>();
       
        var first = new Point2<T>(
            T.Min(T.BitDecrement(Options.Width), Options.Width * random.NextFloatingPoint<T>()),
            T.Min(T.BitDecrement(Options.Height), Options.Height * random.NextFloatingPoint<T>()));
       
        Accept(first);
        yield return first;

        var three = Numbers<T>.Three;
        
        while (active.Count > 0)
        {
            var index = random.Next(active.Count);
            var center = active[index];
            var accepted = false;
           
            for (var attempt = 0; attempt < Options.MaxAttempts; attempt++)
            {
                var angle = T.Tau * random.NextFloatingPoint<T>();
                var scale = T.Sqrt(T.One + three * random.NextFloatingPoint<T>());
                var (sin, cos) = T.SinCos(angle);
                var candidate = new Point2<T>(
                    T.FusedMultiplyAdd(Options.Radius, scale * cos, center.X),
                    T.FusedMultiplyAdd(Options.Radius, scale * sin, center.Y));

                if (!InDomain(candidate) || !IsSeparated(candidate))
                    continue;

                Accept(candidate);
                accepted = true;
               
                yield return candidate;
                break;
            }

            if (accepted)
                continue;
            
            active[index] = active[^1];
            active.RemoveAt(active.Count - 1);
        }
        
        yield break;
        
        bool InDomain(Point2<T> point) => point.X >= T.Zero && point.X < Options.Width && point.Y >= T.Zero && point.Y < Options.Height;

        (long X, long Y) Cell(Point2<T> point) => ((long)(double.CreateChecked(point.X) / _radius), (long)(double.CreateChecked(point.Y) / _radius));

        void Accept(Point2<T> point)
        {
            var key = Cell(point);
          
            if (!cells.TryGetValue(key, out var points))
                cells.Add(key, points = []);
           
            points.Add(point);
            active.Add(point);
        }

        bool IsSeparated(Point2<T> point)
        {
            var cell = Cell(point);
            var x = double.CreateChecked(point.X);
            var y = double.CreateChecked(point.Y);
           
            // Radius-sized cells need only immediate neighbors mathematically; include one
            // more to account for rounding at cell boundaries.
           
            for (var row = cell.Y - 2; row <= cell.Y + 2; row++)
            for (var column = cell.X - 2; column <= cell.X + 2; column++)
            {
                if (!cells.TryGetValue((column, row), out var points))
                    continue;

                foreach (var other in points)
                {
                    if (double.Hypot(x - double.CreateChecked(other.X), y - double.CreateChecked(other.Y)) < _radius)
                        return false;
                }
            }

            return true;
        }
    }
}
