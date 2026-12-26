using MathForge.Distributions.Univariate.Discrete.PhaseType;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.PhaseType;

public sealed class DiscretePhaseTypeDistribution_Probability_Tests
{
    [Fact]
    public void Probability_OnePhaseMatchesGeometricWaitingTime()
    {
        var distribution = new DiscretePhaseTypeDistribution<long, double>([1], new double[,] { { 0.75 } });

        var mass = distribution.ProbabilityMass(3);
        var cumulative = distribution.CumulativeDistribution(3);
        var quantile = distribution.Quantile(0.9);

        Assert.Equal(0.75 * 0.75 * 0.25, mass, 1e-12);
        Assert.Equal(1 - Math.Pow(0.75, 3), cumulative, 1e-12);
        Assert.Equal(9L, quantile);
        Assert.Throws<OverflowException>(() => { _ = distribution.Quantile(1); });
    }

    [Fact]
    public void Probability_MatrixTransitionsDependOnInitialState()
    {
        double[] initial = [1, 0];
        double[,] transitions = { { 0, 0.5 }, { 0, 0.25 } };
        var distribution = new DiscretePhaseTypeDistribution<long, double>(initial, transitions);

        initial[0] = 0;
        transitions[0, 1] = 0;
        var mass = distribution.ProbabilityMass(2);
        var cumulative = distribution.CumulativeDistribution(2);

        Assert.Equal(0.375, mass, 1e-12);
        Assert.Equal(0.875, cumulative, 1e-12);
        Assert.Equal(0.125, distribution.SurvivalFunction(2), 1e-12);
    }

    [Fact]
    public void Quantile_RecognizesFiniteSupport()
    {
        var distribution = new DiscretePhaseTypeDistribution<long, double>([1, 0], new double[,] { { 0, 1 }, { 0, 0 } });

        var lower = distribution.Quantile(0);
        var upper = distribution.Quantile(1);

        Assert.Equal(2L, lower);
        Assert.Equal(2L, upper);
        Assert.Equal(1, distribution.ProbabilityMass(2));
        Assert.Equal(0, distribution.CumulativeDistribution(1));
    }

    [Fact]
    public void Probability_AccountsForImmediateAbsorption()
    {
        var distribution = new DiscretePhaseTypeDistribution<long, double>([0.75], new double[,] { { 0 } });

        var immediateMass = distribution.ProbabilityMass(0);
        var subsequentMass = distribution.ProbabilityMass(1);

        Assert.Equal(0.25, immediateMass);
        Assert.Equal(0.75, subsequentMass);
        Assert.Equal(0.25, distribution.CumulativeDistribution(0));
        Assert.Equal(0L, distribution.Quantile(0.25));
        Assert.Equal(1L, distribution.Quantile(1));
    }

    [Fact]
    public void Constructor_RejectsNonabsorbingClosedClass()
    {
        double[,] transitions = { { 0, 1 }, { 1, 0 } };

        var error = Record.Exception(() => new DiscretePhaseTypeDistribution<long, double>([1, 0], transitions));

        Assert.IsAssignableFrom<ArgumentException>(error);
    }
}
