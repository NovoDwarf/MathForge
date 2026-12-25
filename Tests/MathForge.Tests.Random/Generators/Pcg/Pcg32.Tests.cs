using MathForge.Random.Generators.Pcg;
using Xunit;

namespace MathForge.Tests.Random.Generators.Pcg;

public class Pcg32_Tests
{
	[Fact]
	public void Pcg32_ReferenceVector()
	{
		var random = new Pcg32(42, 54);

		Assert.Equal(0xA15C02B7U, random.NextUInt32());
		Assert.Equal(0x7B47F409U, random.NextUInt32());
		Assert.Equal(0xBA1D3330U, random.NextUInt32());
		Assert.Equal(0x83D2F293U, random.NextUInt32());
		Assert.Equal(0xBFA4784BU, random.NextUInt32());
		Assert.Equal(0xCBED606EU, random.NextUInt32());
	}
	
	[Fact]
	public void Pcg32_Advance()
	{
		var first = new Pcg32(42);
		var second = new Pcg32(42);

		const ulong steps = 1000;

		for (ulong index = 0; index < steps; index++)
			first.NextUInt32();

		second.Advance(steps);

		Assert.Equal(first.NextUInt32(), second.NextUInt32());
	}
}