using MathForge.Random.Generators.SplitMix;
using MathForge.Statistics.Choices;
using Xunit;

namespace MathForge.Tests.Statistics.Choices;

public sealed class MultinomialLogit_Choice_Tests
{
    [Fact]
    public void Sample_IsTranslationInvariantWithSameSeed()
    {
        var first = new SplitMix64(123);
        var second = new SplitMix64(123);
        var choices = new HashSet<int>();

        for (var index = 0; index < 128; index++)
        {
            var choice = MultinomialLogit.Sample([0, 1, 2], 1, first);
            choices.Add(choice);
            Assert.Equal(choice, MultinomialLogit.Sample([10000, 10001, 10002], 1, second));
        }

        Assert.Equal(new[] { 0, 1, 2 }, choices.Order().ToArray());
    }

    [Fact]
    public void Probabilities_ScaleExtremeUtilitiesWithoutOverflow()
    {
        double[] utilities = [-double.MaxValue, double.MaxValue];
        var expected = Math.Exp(-2) / (1 + Math.Exp(-2));

        var probabilities = MultinomialLogit.Probabilities(utilities, double.MaxValue);

        Assert.Equal(expected, probabilities[0], 14);
        Assert.Equal(1 - expected, probabilities[1], 14);
        Assert.Equal(1, probabilities.Sum(), 14);
    }

    [Fact]
    public void Probabilities_RejectInvalidInputsAndNormalizeEqualUtilities()
    {
        double[] utilities = [9, 9, 9];

        var probabilities = MultinomialLogit.Probabilities(utilities, 2);

        Assert.All(probabilities, probability => Assert.Equal(1d / 3, probability, 14));
        Assert.Throws<ArgumentException>(() => MultinomialLogit.Probabilities([], 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => MultinomialLogit.Probabilities(utilities, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => MultinomialLogit.Probabilities([double.NaN], 1));
    }
}
