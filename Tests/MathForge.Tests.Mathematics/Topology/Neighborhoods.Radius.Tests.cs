using MathForge.Geometry.Primitives;
using MathForge.Topology;
using Xunit;

namespace MathForge.Tests.Mathematics.Topology;

public class Neighborhoods_Radius_Tests
{
	[Theory]
	[InlineData(0, 0, 0)]
	[InlineData(1, 8, 26)]
	[InlineData(2, 24, 124)]
	[InlineData(3, 48, 342)]
	public void Moore_IncludesEveryNeighbor_WhenWithinChebyshevRadius(int radius, int count2D, int count3D)
	{
		var neighborhood = Neighborhoods.Moore<int>(radius);

		var offsets2D = neighborhood.Offsets2D.ToArray();
		var offsets3D = neighborhood.Offsets3D.ToArray();

		Assert.Equal(count2D, offsets2D.Length);
		Assert.Equal(count3D, offsets3D.Length);
		Assert.Equal(count2D, offsets2D.Distinct().Count());
		Assert.Equal(count3D, offsets3D.Distinct().Count());
		Assert.DoesNotContain(default(Point2<int>), offsets2D);
		Assert.DoesNotContain(default(Point3<int>), offsets3D);
		Assert.All(offsets3D, point => Assert.InRange(Math.Max(Math.Abs(point.X), Math.Max(Math.Abs(point.Y), Math.Abs(point.Z))), 1, radius));
	}

	[Theory]
	[InlineData(0, 0, 0)]
	[InlineData(1, 4, 6)]
	[InlineData(2, 12, 24)]
	[InlineData(3, 24, 62)]
	public void VonNeumann_IncludesEveryNeighbor_WhenWithinManhattanRadius(int radius, int count2D, int count3D)
	{
		var neighborhood = Neighborhoods.VonNeumann<int>(radius);

		var offsets2D = neighborhood.Offsets2D.ToArray();
		var offsets3D = neighborhood.Offsets3D.ToArray();

		Assert.Equal(count2D, offsets2D.Distinct().Count());
		Assert.Equal(count3D, offsets3D.Distinct().Count());
		Assert.All(offsets3D, point => Assert.InRange(Math.Abs(point.X) + Math.Abs(point.Y) + Math.Abs(point.Z), 1, radius));
	}

	[Theory]
	[InlineData(0, 0, 0)]
	[InlineData(1, 4, 6)]
	[InlineData(2, 12, 32)]
	[InlineData(3, 28, 122)]
	public void Euclidean_IncludesDiskAndBall_WhenWithinRadius(int radius, int count2D, int count3D)
	{
		var neighborhood = Neighborhoods.Euclidean<int>(radius);

		var offsets2D = neighborhood.Offsets2D.ToArray();
		var offsets3D = neighborhood.Offsets3D.ToArray();

		Assert.Equal(count2D, offsets2D.Distinct().Count());
		Assert.Equal(count3D, offsets3D.Distinct().Count());
		Assert.All(offsets2D, point => Assert.InRange(point.X * point.X + point.Y * point.Y, 1, radius * radius));
		Assert.All(offsets3D, point => Assert.InRange(point.X * point.X + point.Y * point.Y + point.Z * point.Z, 1, radius * radius));
	}

	[Fact]
	public void Neighborhoods_RejectBeforeAllocation_WhenRadiusIsInvalid()
	{
        const int oversizedRadius = int.MaxValue;

		var negative = Record.Exception(() => Neighborhoods.Moore<int>(-1));
		var oversized = Record.Exception(() => Neighborhoods.Euclidean<int>(oversizedRadius));
		var unrepresentable = Record.Exception(() => Neighborhoods.VonNeumann<sbyte>(128));

		Assert.IsType<ArgumentOutOfRangeException>(negative);
		Assert.IsType<ArgumentOutOfRangeException>(oversized);
		Assert.IsType<OverflowException>(unrepresentable);
	}
}
