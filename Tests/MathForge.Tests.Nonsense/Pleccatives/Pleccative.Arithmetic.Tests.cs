using FsCheck;
using FsCheck.Xunit;
using MathForge.Nonsense.Plecatives;
using MathForge.Nonsense.Pleccatives;
using Xunit;

namespace MathForge.Tests.Nonsense.Pleccatives;

public class Pleccative_Arithmetic_Tests
{
	[Property(MaxTest = 1000)]
	public void Negation_RestoresOriginalNumber_WhenAppliedThreeTimes(PositiveInt a, PleccativeSign sign)
	{
		var number = Pleccative.New(a.Get, sign);

		var actual = -(-(-number));

		Assert.Equal(number.Sign, actual.Sign);
		Assert.Equal(number.Magnitude, actual.Magnitude);
	}

	[Property(MaxTest = 1000)]
	public void Add_SumsMagnitudes_WhenSignsMatch(PositiveInt a, PositiveInt b, PleccativeSign sign)
	{
		var left = Pleccative.New(a.Get, sign);
		var right = Pleccative.New(b.Get, sign);

		var actual = left + right;

		Assert.Equal(a.Get + b.Get, actual.Magnitude);
		Assert.Equal(sign, actual.Sign);
	}

	[Property(MaxTest = 1000)]
	public void Add_SubtractsMagnitudes_WhenSignsAreOpposite(PositiveInt a, PositiveInt b)
	{
		var left = Pleccative.Positive(a.Get);
		var right = Pleccative.Negative(b.Get);

		var actual = left + right;

		Assert.Equal(Math.Abs(a.Get - b.Get), actual.Magnitude);

		if (a.Get > b.Get)
			Assert.Equal(PleccativeSign.Positive, actual.Sign);
		else if (a.Get < b.Get)
			Assert.Equal(PleccativeSign.Negative, actual.Sign);
	}
}