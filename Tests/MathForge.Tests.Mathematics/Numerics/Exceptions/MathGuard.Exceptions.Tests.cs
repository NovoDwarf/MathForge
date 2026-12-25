using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Exceptions;

public sealed class MathGuard_Exceptions_Tests
{
    [Fact]
    public void MathGuard_PreservesNullAndRangeSemantics_WhenExceptionKindIsExplicit()
    {
        const string message = "bad";
        var expectedArgument = new ArgumentException(message, paramName: null);
        var expectedRange = new ArgumentOutOfRangeException(paramName: null, null);
        var expectedDefault = new ArgumentOutOfRangeException(paramName: null);

        var argument = Assert.Throws<ArgumentException>(() =>
           MathGuard.ThrowIfNegative(-1, MathGuardExceptionKind.Argument, null, message));
        var range = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNegative(-1, MathGuardExceptionKind.OutOfRange, null, null));
        var defaultRange = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNegative(-1, MathGuardExceptionKind.OutOfRangeDefault, null, null)); 
        MathGuard.ThrowIfOutsideBounds(double.NaN, 0d, 1d, MathGuardExceptionKind.Argument, null, null);
        var unordered = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfNotInRange(double.NaN, 0d, 1d, MathGuardExceptionKind.Argument, null, null));

        Assert.Equal(expectedDefault.Message, defaultRange.Message);
        Assert.Equal(expectedArgument.Message, argument.Message);
        Assert.Equal(expectedRange.Message, range.Message);
        Assert.Null(range.ActualValue);
        Assert.Null(argument.ParamName);
        Assert.Null(unordered.ParamName);
    }

    [Fact]
    public void MathGuard_RejectsUnknownExceptionKind_WhenGuardIsTriggered()
    {
        const MathGuardExceptionKind unknown = (MathGuardExceptionKind)123;
        var expected = new ArgumentOutOfRangeException(paramName: null);

        MathGuard.ThrowIfNegative(0, unknown, null, null);
        
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNegative(-1, unknown, null, null));
        var fallback = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfOutOfRange(true, MathGuardExceptionKind.OutOfRangeDefault, null, null));

        Assert.Equal("exceptionKind", error.ParamName);
        Assert.Equal(unknown, error.ActualValue);
        Assert.Equal(expected.Message, fallback.Message);
    }
}
