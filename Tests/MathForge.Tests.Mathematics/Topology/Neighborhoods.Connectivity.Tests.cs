using MathForge.Geometry.Primitives;
using MathForge.Topology;
using Xunit;

namespace MathForge.Tests.Mathematics.Topology;

public class Neighborhoods_Connectivity_Tests
{
	[Fact]
	public void Neighborhoods_UseDistinctStandardConnectivity_WhenShapeIsFixed()
	{
		var cross = Neighborhoods.CrossDiagonal<int>();
		var faceEdge = Neighborhoods.FaceEdge<int>();
		var moore = Neighborhoods.Moore<int>();
		var vonNeumann = Neighborhoods.VonNeumann<int>();

		var diagonal2D = cross.Offsets2D.ToArray();
		var diagonal3D = cross.Offsets3D.ToArray();
		var faceEdge3D = faceEdge.Offsets3D.ToArray();

		Assert.Equal(4, diagonal2D.Length);
		Assert.Equal(8, diagonal3D.Length);
		Assert.All(diagonal2D, point => Assert.True(point.X != 0 && point.Y != 0));
		Assert.All(diagonal3D, point => Assert.True(point.X != 0 && point.Y != 0 && point.Z != 0));
		Assert.Equal(18, faceEdge3D.Length);
		Assert.Equal(8, faceEdge.Count2D);
		Assert.Equal(26, moore.Count3D);
		Assert.Equal(6, vonNeumann.Count3D);
		Assert.Equal([.. moore.Offsets3D], [.. faceEdge3D, .. diagonal3D], HashSet<Point3<int>>.CreateSetComparer());
	}

	[Fact]
	public void Hexagonal_ReturnsSixDirections_WhenUsingAxialCoordinates()
	{
		var neighborhood = Neighborhoods.Hexagonal<int>();
		var center = new Point2<int>(5, -2);
		Span<Point2<int>> destination = stackalloc Point2<int>[6];

		var count = neighborhood.GetNeighbors(center, destination);
		var offsets = neighborhood.Offsets2D.ToArray();

		Assert.Equal(6, count);
		Assert.Equal(6, offsets.Distinct().Count());
		Assert.All(offsets, point => Assert.Equal(1, (Math.Abs(point.X) + Math.Abs(point.Y) + Math.Abs(point.X + point.Y)) / 2));
		Assert.Equal(neighborhood.GetNeighbors(center).ToArray(), destination.ToArray());
	}
}
