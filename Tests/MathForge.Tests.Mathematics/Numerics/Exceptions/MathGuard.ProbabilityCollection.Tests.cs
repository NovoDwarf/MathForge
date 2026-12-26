using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Exceptions;

public sealed class MathGuard_ProbabilityCollection_Tests
{
    [Fact]
    public void Probability_DistinguishesOpenAndClosedChecks_WhenValueIsEndpoint()
    {
        var closed = new[] { 0d, 0.5d, 1d };
        var open = new[] { 0.25d, 0.75d };
        var invalid = new[] { 0.5d, double.NaN, double.PositiveInfinity };

        var valid = Record.Exception(() =>
        {
            MathGuard.ThrowIfAnyNotProbability(closed);
            MathGuard.ThrowIfAnyNotProbability(closed.AsSpan());
            MathGuard.ThrowIfAnyNotOpenProbability((IEnumerable<double>)open);
            MathGuard.ThrowIfAnyNotProbability(ReadOnlySpan<double>.Empty);
        });
        
        var boundary = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotOpenProbability(closed.AsSpan()));
        var finite = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotProbability(invalid));

        Assert.Null(valid);
        Assert.Equal(0d, boundary.ActualValue);
        Assert.Equal(double.NaN, finite.ActualValue);
        Assert.Equal(nameof(invalid), finite.ParamName);
    }

    [Fact]
    public void Range_UsesClosedBoundsAndRejectsNaN_WhenCheckingNumbers()
    {
        var valid = new[] { 1d, 2d, 3d };
        var invalid = new[] { 1d, double.NaN, 4d };

        var good = Record.Exception(() =>
        {
            MathGuard.ThrowIfAnyNotInRange(valid, 1d, 3d);
            MathGuard.ThrowIfAnyNotInRange(valid.AsSpan(), 1d, 3d);
            MathGuard.ThrowIfAnyNotInRange((IEnumerable<double>)valid, 1d, 3d);
        });
        var range = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotInRange(invalid.AsSpan(), 1d, 3d));
        var inverted = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotInRange(valid, 3d, 1d));

        Assert.Null(good);
        Assert.Equal(double.NaN, range.ActualValue);
        Assert.Equal(1d, inverted.ActualValue);
    }

    [Fact]
    public void MathGuard_OmitsActualValue_WhenUsingExactCollectionChecks()
    {
        var probability = new[] { 0.5d, double.PositiveInfinity };
        var open = new[] { 0d, 0.5d };
        const string message = "invalid probability";

        var closedError = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfAnyNotProbability(probability.AsSpan(), MathGuardExceptionKind.Argument, nameof(probability), message));
        var openError = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotOpenProbability(open.AsSpan(), MathGuardExceptionKind.OutOfRange, null, message));
        var rangeError = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotInRange((ReadOnlySpan<double>)open, 0.5, 1d, MathGuardExceptionKind.OutOfRangeDefault, null, null));

        Assert.Equal(nameof(probability), closedError.ParamName);
        Assert.StartsWith(message, closedError.Message, StringComparison.Ordinal);
        Assert.Null(openError.ParamName);
        Assert.Null(openError.ActualValue);
        Assert.Equal(new ArgumentOutOfRangeException(paramName: null).Message, rangeError.Message);
        Assert.Null(rangeError.ActualValue);
    }
}
