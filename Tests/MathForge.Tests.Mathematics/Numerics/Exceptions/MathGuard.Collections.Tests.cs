using MathForge.Intervals;
using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Exceptions;

public sealed class MathGuard_Collections_Tests
{
    [Fact]
    public void MathGuard_AcceptsCollection_WhenEmptyOrValid()
    {
        var valid = new[] { 0d, 1d };
        var empty = Array.Empty<double>();
        var interval = Interval.Closed(0d, 1d);

        var error = Record.Exception(() =>
        {
            MathGuard.ThrowIfAnyNotFinite(valid);
            MathGuard.ThrowIfAnyNotFinite(valid.AsSpan());
            MathGuard.ThrowIfAnyNotNonNegativeFinite((IEnumerable<double>)valid);
            MathGuard.ThrowIfAnyNotInRange(valid, interval);
            MathGuard.ThrowIfAnyNotPositiveFinite(empty);
            MathGuard.ThrowIfAnyNotPositiveFinite(ReadOnlySpan<double>.Empty);
            MathGuard.ThrowIfAnyNotPositiveFinite((IEnumerable<double>)empty);
        });

        Assert.Null(error);
    }

    [Fact]
    public void MathGuard_RejectsInput_WhenCollectionOrPredicateIsNull()
    {
        double[] values = null!;
        IEnumerable<double> enumerable = null!;

        var arrayError = Assert.Throws<ArgumentNullException>(() => MathGuard.ThrowIfAnyNotFinite(values));
        var enumerableError = Assert.Throws<ArgumentNullException>(() => MathGuard.ThrowIfAnyNotFinite(enumerable));
        var predicateError = Assert.Throws<ArgumentNullException>(() => MathGuard.ThrowIfAny(Array.Empty<int>(), null!));

        Assert.Equal(nameof(values), arrayError.ParamName);
        Assert.Equal(nameof(enumerable), enumerableError.ParamName);
        Assert.Equal("isInvalid", predicateError.ParamName);
    }

    [Fact]
    public void MathGuard_ReportsNameAndActualValue_WhenFirstInvalidElementIsFound()
    {
        var visited = 0;
        var disposed = false;

        var values = Enumerate();
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotPositiveFinite(values, message: "Bad value."));

        Assert.Equal(nameof(values), error.ParamName);
        Assert.Equal(-1, error.ActualValue);
        Assert.StartsWith("Bad value.", error.Message, StringComparison.Ordinal);
        Assert.Equal(2, visited);
        Assert.True(disposed);
       
        return;

        IEnumerable<int> Enumerate()
        {
            try
            {
                visited++;
                yield return 2;
                visited++;
                yield return -1;
                throw new InvalidOperationException("The guard must stop before requesting the third element.");
            }
            finally
            {
                disposed = true;
            }
        }
    }

    [Fact]
    public void MathGuard_ReportsFirstInvalidValue_WhenInputIsSpanOrArray()
    {
        var values = new[] { 1d, double.NaN, double.PositiveInfinity };

        var fromArray = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotFinite(values));
        var fromSpan = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotFinite(values.AsSpan(), "span"));

        Assert.Equal(nameof(values), fromArray.ParamName);
        Assert.Equal("span", fromSpan.ParamName);
        Assert.Equal(double.NaN, fromArray.ActualValue);
        Assert.Equal(double.NaN, fromSpan.ActualValue);
    }

    [Fact]
    public void MathGuard_RespectsEndpoints_WhenUsingRangeAndCustomPredicates()
    {
        var values = new[] { 1, 2, 3 };
        var interval = Interval.ClosedOpen(1, 3);

        var range = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotInRange(values, interval));
        var predicate = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAny(values.AsSpan(), static value => value % 2 == 0));

        Assert.Equal(3, range.ActualValue);
        Assert.Equal(2, predicate.ActualValue);
    }

    private static readonly double[] valuesArray = [1d];

    [Fact]
    public void MathGuard_AppliesSameFiniteAndIntervalRules_WhenUsingSpanOrEnumerable()
    {
        var values = new[] { -0d, 0.5d, double.NaN, 1d };
        var interval = Interval.ClosedOpen(0d, 1d);
        var valid = values.AsSpan(0, 2);

        MathGuard.ThrowIfAnyNotNonNegativeFinite(valid);
        MathGuard.ThrowIfAnyNotInRange(valid, interval);
       
        var enumerableError = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotInRange((IEnumerable<double>)values, interval));
        var rangeError = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotInRange((ReadOnlySpan<double>)values, interval));
        var boundaryError = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotInRange(valuesArray, interval));

        Assert.Equal(double.NaN, enumerableError.ActualValue);
        Assert.Equal(double.NaN, rangeError.ActualValue);
        Assert.Equal(1d, boundaryError.ActualValue);
    }

    [Fact]
    public void MathGuard_PreservesTypeMessageAndParameter_WhenSpanIsInvalid()
    {
        var values = new[] { 1d, double.NaN, -1d };
        var negative = new[] { 1d, -1d, double.PositiveInfinity };
        var expectedArgument = new ArgumentException("bad weights", nameof(values));
        var expectedRange = new ArgumentOutOfRangeException(nameof(negative), "negative weight");
        var expectedDefault = new ArgumentOutOfRangeException(nameof(values));

        var actualArgument = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfAnyNotFinite(values.AsSpan(), MathGuardExceptionKind.Argument, nameof(values), "bad weights"));
        var actualRange = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotNonNegativeFinite((ReadOnlySpan<double>)negative, MathGuardExceptionKind.OutOfRange, nameof(negative), "negative weight"));
        var actualDefault = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfAnyNotPositiveFinite((ReadOnlySpan<double>)values, MathGuardExceptionKind.OutOfRangeDefault, nameof(values), null));

        Assert.Equal(expectedArgument.Message, actualArgument.Message);
        Assert.Equal(nameof(values), actualArgument.ParamName);
        Assert.Equal(expectedRange.Message, actualRange.Message);
        Assert.Equal(nameof(negative), actualRange.ParamName);
        Assert.Null(actualRange.ActualValue);
        Assert.Equal(expectedDefault.Message, actualDefault.Message);
        Assert.Equal(nameof(values), actualDefault.ParamName);
        Assert.Null(actualDefault.ActualValue);
    }

    [Fact]
    public void MathGuard_AcceptsSpan_WhenEmptyOrValid()
    {
        var values = new[] { 1d, 2d };

        var error = Record.Exception(() =>
        {
            MathGuard.ThrowIfAnyNotFinite(values.AsSpan(), MathGuardExceptionKind.Argument, null, null);
            MathGuard.ThrowIfAnyNotPositiveFinite((ReadOnlySpan<double>)values, MathGuardExceptionKind.OutOfRange, null, null);
            MathGuard.ThrowIfAnyNotNonNegativeFinite(ReadOnlySpan<double>.Empty, MathGuardExceptionKind.OutOfRangeDefault, null, null);
        });

        Assert.Null(error);
    }
}
