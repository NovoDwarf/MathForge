using MathForge.Intervals;
using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics;

public sealed class MathGuard_Validation_Tests
{
    [Fact]
    public void MathGuard_RespectsBothSignedZeros_WhenCheckingZeroAndSign()
    {
        MathGuard.ThrowIfZero(-1);
        MathGuard.ThrowIfNotZero(-0d);
        MathGuard.ThrowIfNegative(-0d);
        MathGuard.ThrowIfPositive(+0d);
        MathGuard.ThrowIfNegativeOrZero(1);
        MathGuard.ThrowIfPositiveOrZero(-1);

        Check(-0d, () => MathGuard.ThrowIfZero(-0d, "x", "bad"));
        Check(1, () => MathGuard.ThrowIfNotZero(1, "x", "bad"));
        Check(-1, () => MathGuard.ThrowIfNegative(-1, "x", "bad"));
        Check(1, () => MathGuard.ThrowIfPositive(1, "x", "bad"));
        Check(0, () => MathGuard.ThrowIfNegativeOrZero(0, "x", "bad"));
        Check(0, () => MathGuard.ThrowIfPositiveOrZero(0, "x", "bad"));
    }

    [Fact]
    public void MathGuard_ReportsOffendingValue_WhenCheckingComparisonBoundaries()
    {
        MathGuard.ThrowIfLessThan(3, 3);
        MathGuard.ThrowIfGreaterThan(3, 3);
        MathGuard.ThrowIfLessThanOrEqual(4, 3);
        MathGuard.ThrowIfGreaterThanOrEqual(2, 3);
        MathGuard.ThrowIfEquals(2, 3);
        MathGuard.ThrowIfNotEquals(3, 3);
        MathGuard.ThrowIfNegative(double.NaN);

        Check(2, () => MathGuard.ThrowIfLessThan(2, 3, "x", "bad"));
        Check(4, () => MathGuard.ThrowIfGreaterThan(4, 3, "x", "bad"));
        Check(3, () => MathGuard.ThrowIfLessThanOrEqual(3, 3, "x", "bad"));
        Check(3, () => MathGuard.ThrowIfGreaterThanOrEqual(3, 3, "x", "bad"));
        Check(3, () => MathGuard.ThrowIfEquals(3, 3, "x", "bad"));
        Check(2, () => MathGuard.ThrowIfNotEquals(2, 3, "x", "bad"));

        Reject(() => MathGuard.ThrowIfLessThan(1, 2));
        Reject(() => MathGuard.ThrowIfLessThanOrEqual(2, 2));
        Reject(() => MathGuard.ThrowIfGreaterThan(3, 2));
        Reject(() => MathGuard.ThrowIfGreaterThanOrEqual(2, 2));
        Reject(() => MathGuard.ThrowIfEquals(2, 2));
        Reject(() => MathGuard.ThrowIfNotEquals(2, 3));
    }

    [Fact]
    public void MathGuard_PreservesExceptionContracts_WhenCheckingFiniteValuesAndNaN()
    {
        MathGuard.ThrowIfNotFinite(double.MaxValue);
        MathGuard.ThrowIfIsNaN(double.PositiveInfinity);
        MathGuard.ThrowIfIsInfinity(double.NaN);

        const double input = double.NaN;
        Assert.Equal(nameof(input), Reject(() => MathGuard.ThrowIfNotFinite(input)).ParamName);
        Assert.Equal(nameof(input), Reject(() => MathGuard.ThrowIfIsNaN(input)).ParamName);
        Assert.Equal("number", Reject(() => MathGuard.ThrowIfNotFinite(input, null)).ParamName);
        Assert.Equal("number", Reject(() => MathGuard.ThrowIfIsNaN(input, null)).ParamName);
       
        Check(null, () => MathGuard.ThrowIfIsNaN(input, "x", "bad"));
        Check(input, () => MathGuard.ThrowIfNotFinite(input, "x", "bad"));
        Check(double.NegativeInfinity, () => MathGuard.ThrowIfIsInfinity(double.NegativeInfinity, "x", "bad"));
        Reject(() => MathGuard.ThrowIfIsInfinity(double.PositiveInfinity));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Finite_RejectsValue_WhenNonFinite(double value)
    {
        Check(value, () => MathGuard.ThrowIfNotPositiveFinite(value, "x", "bad"));
        Check(value, () => MathGuard.ThrowIfNotNonNegativeFinite(value, "x", "bad"));
        Check(value, () => MathGuard.ThrowIfNotNonZeroFinite(value, "x", "bad"));
        Reject(() => MathGuard.ThrowIfNotProbability(value));
        Reject(() => MathGuard.ThrowIfNotOpenProbability(value));
        Reject(() => MathGuard.ThrowIfNotInteger(value));
        Reject(() => MathGuard.ThrowIfNotInRange(value, 0d, 1d));
    }

    [Fact]
    public void MathGuard_DistinguishesZeroFromNegatives_WhenCheckingSignAndScale()
    {
        MathGuard.ThrowIfNotPositiveFinite(double.Epsilon);
        MathGuard.ThrowIfNotNonNegativeFinite(-0d);
        MathGuard.ThrowIfNotNonZeroFinite(-2m);

        Reject(() => MathGuard.ThrowIfNotPositiveFinite(0));
        Reject(() => MathGuard.ThrowIfNotNonNegativeFinite(-1));
        Reject(() => MathGuard.ThrowIfNotNonZeroFinite(-0d));
    }

    [Fact]
    public void Interval_EnforcesEndpointRules_WhenRangeIsBoundedOrEmpty()
    {
        var interval = Interval.ClosedOpen(1, 3);
       
        MathGuard.ThrowIfNotInRange(1, interval);
        MathGuard.ThrowIfInRange(3, interval);
        MathGuard.ThrowIfInRange(0, Interval.Empty<int>());

        Check(1, () => MathGuard.ThrowIfInRange(1, interval, "x", "bad"));
        Check(3, () => MathGuard.ThrowIfNotInRange(3, interval, "x", "bad"));
        Assert.Equal("number", Reject(() => MathGuard.ThrowIfNotInRange(3, interval, null)).ParamName);
        Reject(() => MathGuard.ThrowIfInRange(2, interval));

        MathGuard.ThrowIfNotInRange(1, 1, 3);
        MathGuard.ThrowIfNotInRange(3, 1, 3);

        Check(0, () => MathGuard.ThrowIfNotInRange(0, 1, 3, "x", "bad"));
        Reject(() => MathGuard.ThrowIfNotInRange(4, 1, 3));
        Reject(() => MathGuard.ThrowIfNotInRange(2, 3, 1));
    }

    [Fact]
    public void Probability_DistinguishesOpenAndClosedIntervals_WhenValueIsEndpoint()
    {
        MathGuard.ThrowIfNotProbability(0m);
        MathGuard.ThrowIfNotProbability(1m);
        MathGuard.ThrowIfNotOpenProbability(0.5m);

        Reject(() => MathGuard.ThrowIfNotProbability(-0.1m));
        Reject(() => MathGuard.ThrowIfNotProbability(1.1m));
        Reject(() => MathGuard.ThrowIfNotOpenProbability(0m));
        Reject(() => MathGuard.ThrowIfNotOpenProbability(1m));
    }

    [Fact]
    public void MathGuard_ValidatesIntegers_WhenCheckingParityAndPowersOfTwo()
    {
        MathGuard.ThrowIfNotInteger(-2.0);
        MathGuard.ThrowIfNotPowerOfTwo(1);
        MathGuard.ThrowIfNotPowerOfTwo(1UL << 63);
        MathGuard.ThrowIfEven(-3);
        MathGuard.ThrowIfOdd(-2);

        Check(0.5, () => MathGuard.ThrowIfNotInteger(0.5, "x", "bad"));
        Check(3, () => MathGuard.ThrowIfNotPowerOfTwo(3, "x", "bad"));
        Check(0, () => MathGuard.ThrowIfEven(0, "x", "bad"));
        Check(-3, () => MathGuard.ThrowIfOdd(-3, "x", "bad"));
        Reject(() => MathGuard.ThrowIfNotPowerOfTwo(0));
        Reject(() => MathGuard.ThrowIfOdd(1));
        Reject(() => MathGuard.ThrowIfEven(2));
    }

    [Fact]
    public void MathGuard_PreservesExceptionKindAndActualValue_WhenConditionIsMet()
    {
        MathGuard.ThrowIfFalse(true);
        MathGuard.ThrowIfTrue(false);
        MathGuard.ThrowIfOutOfRange(false, "x");
        MathGuard.ThrowIfArgumentInvalid(false, message: "bad");

        Check(true, () => MathGuard.ThrowIfTrue(true, "x", "bad"));
        Check(false, () => MathGuard.ThrowIfFalse(false, "x", "bad"));
        Reject(() => MathGuard.ThrowIfTrue(true));
        Reject(() => MathGuard.ThrowIfFalse(false));
        Check(null, () => MathGuard.ThrowIfOutOfRange(true, "x", "bad"));

        var range = Reject(() => MathGuard.ThrowIfOutOfRange(true, "x"));
        Assert.Equal(new ArgumentOutOfRangeException("x").Message, range.Message);
        var argument = Assert.Throws<ArgumentException>("x", () => MathGuard.ThrowIfArgumentInvalid(true, "x", "bad"));
        Assert.Equal(new ArgumentException("bad", "x").Message, argument.Message);
    }

    private static ArgumentOutOfRangeException Reject(Action action)
    {
        var exception = Record.Exception(action);

        return Assert.IsType<ArgumentOutOfRangeException>(exception);
    }

    private static void Check(object? expected, Action action)
    {
        var exception = Reject(action);
        Assert.Equal("x", exception.ParamName);
        Assert.Equal(expected, exception.ActualValue);
        Assert.StartsWith("bad", exception.Message, StringComparison.Ordinal);
    }
}
