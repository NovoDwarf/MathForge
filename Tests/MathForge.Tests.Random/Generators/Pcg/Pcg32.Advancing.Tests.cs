using MathForge.Random.Abstractions;
using MathForge.Random.Generators.Pcg;
using Xunit;

namespace MathForge.Tests.Random.Generators.Pcg;

public class Pcg32_Advancing_Tests
{
	[Theory]
	[InlineData(100)]
	[InlineData(1000)]
	[InlineData(10000)]
	public void Pcg32_ShouldMatchSequentialGeneration_WhenAdvanced(ulong steps)
	{
		var first = new Pcg32(42);
		var second = new Pcg32(42);

		for (ulong index = 0; index < steps; index++)
			first.NextUInt32();

		second.Advance(steps);

		Assert.Equal(first.NextUInt32(), second.NextUInt32());
	}

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(17)]
	[InlineData(1000)]
	public void Advance_ShouldMatchSequentialGeneration_AfterTwoOutputs(ulong steps)
	{
		var expected = new Pcg32(42);
		IAdvanceableRandom<ulong> actual = new Pcg32(42);

		for (ulong index = 0; index < steps + 2; index++)
			expected.NextUInt32();

		actual.NextUInt32();
		actual.NextUInt32();
		actual.Advance(steps);

		for (var index = 0; index < 8; index++)
			Assert.Equal(expected.NextUInt32(), actual.NextUInt32());
	}

	[Fact]
	public void Advance_ShouldBeAdditive_WhenDistanceIsLarge()
	{
		ulong distance = 1UL << 63;
		IAdvanceableRandom<ulong> first = new Pcg32(42);
		IAdvanceableRandom<ulong> second = new Pcg32(42);

		first.Advance(distance);
		first.Advance(7);
		second.Advance(distance + 7);

		for (var index = 0; index < 8; index++)
			Assert.Equal(first.NextUInt32(), second.NextUInt32());
	}
}
