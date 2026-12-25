using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Exceptions;

public sealed class MathGuard_Structure_Tests
{
    [Fact]
    public void Dimensions_RequiresMatchingExtents_WhenComparingShapes()
    {
        var actual = (2, 6);
        var expected = (3, 4);

        var exception = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfDimensionsMismatch(actual, expected, nameof(actual), "shape"));

        Assert.Equal(nameof(actual), exception.ParamName);
        Assert.Equal(new ArgumentException("shape", nameof(actual)).Message, exception.Message);
        MathGuard.ThrowIfDimensionsMismatch(actual, actual);
    }

    [Fact]
    public void MathGuard_UsesReferenceEquality_WhenComparingObjects()
    {
        var value = new string('a', 3);
        var distinct = new string('a', 3);

        var exception = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfSameReference(value, value));

        Assert.Equal(nameof(value), exception.ParamName);
        MathGuard.ThrowIfSameReference(value, distinct);
    }

    [Fact]
    public void MathGuard_PreservesConstructor_WhenCheckingEnum()
    {
        const DayOfWeek value = (DayOfWeek)99;

        var exception = Assert.Throws<ArgumentException>(() =>
            MathGuard.ThrowIfNotDefined(value, MathGuardExceptionKind.Argument, nameof(value), "undefined"));

        Assert.Equal(new ArgumentException("undefined", nameof(value)).Message, exception.Message);
        MathGuard.ThrowIfNotDefined(DayOfWeek.Friday);
    }

    [Fact]
    public void MathGuard_ThrowsArgumentException_WhenNullOrWrongLength()
    {
        double[]? values = null;

        var missing = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfNullOrLengthMismatch(values, 2));
        var wrong = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfNullOrLengthMismatch(new double[1], 2));

        Assert.Equal(nameof(values), missing.ParamName);
        Assert.Equal(typeof(ArgumentException), wrong.GetType());
        MathGuard.ThrowIfNullOrLengthMismatch(new double[2], 2);
    }

    [Fact]
    public void Overlap_RejectsSpans_WhenElementsAreShared()
    {
        var values = new int[4];

        var exception = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfOverlapping(values.AsSpan(0, 3), values.AsSpan(2), nameof(values)));

        Assert.Equal(nameof(values), exception.ParamName);
        MathGuard.ThrowIfOverlapping(values.AsSpan(0, 2), values.AsSpan(2));
    }

    private static readonly string[] valuesArray = ["one", "two"];

    [Fact]
    public void MathGuard_PreservesArgumentException_WhenElementIsNull()
    {
        string?[] values = ["one", null];

        var exception = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfAnyNull(values));

        Assert.Equal(nameof(values), exception.ParamName);
        MathGuard.ThrowIfAnyNull(valuesArray);
    }
}
