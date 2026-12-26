using MathForge.Geometry.Primitives;
using MathForge.Topology;
using Xunit;

namespace MathForge.Tests.Mathematics.Topology;

public class Neighborhood_Translation_Tests
{
	[Fact]
	public void Translate_PreservesOrderAndTail_WhenWritingToSpan()
	{
		var neighborhood = Neighborhoods.Moore<int>();
		var center2D = new Point2<int>(20, -10);
		var center3D = new Point3<int>(20, -10, 3);
		var destination2D = new Point2<int>[neighborhood.Count2D + 1];
		var destination3D = new Point3<int>[neighborhood.Count3D + 1];
		
		destination2D[^1] = center2D;
		destination3D[^1] = center3D;

		var count2D = neighborhood.GetNeighbors(center2D, destination2D);
		var count3D = neighborhood.GetNeighbors(center3D, destination3D);

		Assert.Equal(neighborhood.GetNeighbors(center2D).ToArray(), destination2D[..count2D]);
		Assert.Equal(neighborhood.GetNeighbors(center3D).ToArray(), destination3D[..count3D]);
		Assert.Equal(center2D, destination2D[^1]);
		Assert.Equal(center3D, destination3D[^1]);
	}

	[Fact]
	public void Translate_RejectsBeforeWriting_WhenDestinationIsTooSmall()
	{
		var neighborhood = Neighborhoods.VonNeumann<int>();
		var center2D = new Point2<int>(20, 10);
		var center3D = new Point3<int>(20, 10, 3);
		var destination2D = new Point2<int>[3];
		var destination3D = new Point3<int>[5];

		var error2D = Record.Exception(() => neighborhood.GetNeighbors(center2D, destination2D));
		var error3D = Record.Exception(() => neighborhood.GetNeighbors(center3D, destination3D));

		Assert.IsType<ArgumentOutOfRangeException>(error2D);
		Assert.IsType<ArgumentOutOfRangeException>(error3D);
		Assert.All(destination2D, point => Assert.Equal(default, point));
		Assert.All(destination3D, point => Assert.Equal(default, point));
	}

	[Fact]
	public void Translate_PreventsWrapping_WhenCoordinatesOverflow()
	{
		var neighborhood = Neighborhoods.VonNeumann<sbyte>();
		var center = new Point2<sbyte>(sbyte.MaxValue, 0);
		var destination = new Point2<sbyte>[4];

		var enumeration = Record.Exception(() => neighborhood.GetNeighbors(center).ToArray());
		var copy = Record.Exception(() => neighborhood.GetNeighbors(center, destination));

		Assert.IsType<OverflowException>(enumeration);
		Assert.IsType<OverflowException>(copy);
	}

	[Fact]
	public void VonNeumann_PreservesOrder_WhenRadiusIsOne()
	{
		var neighborhood = Neighborhoods.VonNeumann<int>();

		var offsets2D = neighborhood.Offsets2D.ToArray();
		var offsets3D = neighborhood.Offsets3D.ToArray();

		Assert.Equal(new Point2<int>[] { new(0, -1), new(-1, 0), new(1, 0), new(0, 1) }, offsets2D);
		Assert.Equal(new Point3<int>[] { new(0, 0, -1), new(0, 0, 1), new(0, -1, 0), new(0, 1, 0), new(-1, 0, 0), new(1, 0, 0) }, offsets3D);
		Assert.Same(neighborhood, Neighborhoods.VonNeumann<int>(1));
		Assert.Same(neighborhood, Neighborhoods.Euclidean<int>(1));
	}

	[Fact]
	public void Neighborhood_InheritsCountAndSpanTranslation_WhenImplementationUsesLegacyInterface()
	{
		INeighborhood2D<int> neighborhood2D = new CustomNeighborhood();
		INeighborhood3D<int> neighborhood3D = new CustomNeighborhood();
		var center2D = new Point2<int>(10, 20);
		var center3D = new Point3<int>(10, 20, 30);
		Span<Point2<int>> destination2D = stackalloc Point2<int>[1];
		Span<Point3<int>> destination3D = stackalloc Point3<int>[1];

		var count2D = neighborhood2D.GetNeighbors(center2D, destination2D);
		var count3D = neighborhood3D.GetNeighbors(center3D, destination3D);

		Assert.Equal(neighborhood2D.Count2D, count2D);
		Assert.Equal(neighborhood3D.Count3D, count3D);
		Assert.Equal(new Point2<int>(11, 20), destination2D[0]);
		Assert.Equal(new Point3<int>(10, 20, 31), destination3D[0]);
	}

	private sealed class CustomNeighborhood : INeighborhood2D<int>, INeighborhood3D<int>
	{
		private static readonly Point2<int>[] Offset2D = [new(1, 0)];
		private static readonly Point3<int>[] Offset3D = [new(0, 0, 1)];

		public ReadOnlySpan<Point2<int>> Offsets2D => Offset2D;
		public ReadOnlySpan<Point3<int>> Offsets3D => Offset3D;

		public IEnumerable<Point2<int>> GetNeighbors(int x, int y)
		{
			yield return new Point2<int>(x + 1, y);
		}

		public IEnumerable<Point3<int>> GetNeighbors(int x, int y, int z)
		{
			yield return new Point3<int>(x, y, z + 1);
		}
	}
}
