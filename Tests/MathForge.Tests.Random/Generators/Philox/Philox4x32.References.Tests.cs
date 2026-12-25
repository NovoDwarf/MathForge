using MathForge.Random.Generators.Philox;
using Xunit;

namespace MathForge.Tests.Random.Generators.Philox;

public class Philox4x32_Matching_Tests
{
	[Fact]
	public void Philox4x32_ShouldMatchReferenceVector_WhenSeeded()
	{
		var random = new Philox4x32([0, 0]);

		Assert.Equal(0x6627E8D5U, random.NextUInt32());
		Assert.Equal(0xE169C58DU, random.NextUInt32());
		Assert.Equal(0xBC57AC4CU, random.NextUInt32());
		Assert.Equal(0x9B00DBD8U, random.NextUInt32());
	}
}