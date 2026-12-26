using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Tables;
using MathForge.Random.Abstractions;

namespace MathForge.Statistics.Choices;

/// <summary>Computes probabilities and samples alternatives using the multinomial logit model.</summary>
public static class MultinomialLogit
{
    /// <summary>Returns the softmax probabilities of finite utilities at a positive temperature.</summary>
    /// <param name="utilities">Utilities of the alternatives in index order.</param>
    /// <param name="temperature">Positive finite scale controlling randomness.</param>
    public static double[] Probabilities(ReadOnlySpan<double> utilities, double temperature)
    {
        Validate(utilities, temperature);

        var weights = utilities.Length <= 128 ? stackalloc double[utilities.Length] : new double[utilities.Length];
        FillWeights(utilities, temperature, weights);

        return ProbabilityWeights.Normalize<double>(weights);
    }

    /// <summary>Samples an alternative in proportion to its exponentiated utility.</summary>
    /// <param name="utilities">Utilities of the alternatives in index order.</param>
    /// <param name="temperature">Positive finite scale controlling randomness.</param>
    /// <param name="random">Random generator used for sampling.</param>
    public static int Sample(ReadOnlySpan<double> utilities, double temperature, IRandom random)
    {
        MathGuard.ThrowIfNull(random);
        Validate(utilities, temperature);

        var weights = utilities.Length <= 128 ? stackalloc double[utilities.Length] : new double[utilities.Length];
        FillWeights(utilities, temperature, weights);

        return new CategoricalTable<double>(weights).Sample(random);
    }

    private static void Validate(ReadOnlySpan<double> utilities, double temperature)
    {
        MathGuard.ThrowIfEmpty(utilities, MathGuardExceptionKind.Argument, nameof(utilities), "At least one alternative is required.");
        MathGuard.ThrowIfAnyNotFinite(utilities);
        MathGuard.ThrowIfNotFinite(temperature);
        MathGuard.ThrowIfNegativeOrZero(temperature);
    }

    private static void FillWeights(ReadOnlySpan<double> utilities, double temperature, Span<double> weights)
    {
        var maximum = double.NegativeInfinity;
        
        foreach (var utility in utilities)
            maximum = Math.Max(maximum, utility);

        for (var index = 0; index < utilities.Length; index++)
        {
            var difference = utilities[index] - maximum;
            var exponent = double.IsFinite(difference)
                ? difference / temperature
                : utilities[index] / temperature - maximum / temperature;

            weights[index] = Math.Exp(exponent);
        }
    }
}
