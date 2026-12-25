using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Exceptions;

public sealed class MathGuard_ResultExceptions_Tests
{
    [Theory]
    [InlineData(MathGuardExceptionKind.Arithmetic, typeof(ArithmeticException))]
    [InlineData(MathGuardExceptionKind.Overflow, typeof(OverflowException))]
    [InlineData(MathGuardExceptionKind.InvalidOperation, typeof(InvalidOperationException))]
    [InlineData(MathGuardExceptionKind.DivideByZero, typeof(DivideByZeroException))]
    public void MathGuard_PreservesExceptionType_WhenNumericResultIsInvalid(MathGuardExceptionKind kind, Type expectedType)
    {
        const string message = "Result is invalid.";

        var exception = Record.Exception(() => MathGuard.ThrowIfNotFinite(double.NaN, kind, null, message));

        Assert.NotNull(exception);
        Assert.Equal(expectedType, exception.GetType());
        Assert.Equal(message, exception.Message);
        MathGuard.ThrowIfNotFinite(1d, kind, null, message);
    }

    [Fact]
    public void DivideByZero_PreservesDefaultMessage_WhenCalledWithoutParameters()
    {
        var expected = new DivideByZeroException();

        var actual = Assert.Throws<DivideByZeroException>(() => MathGuard.ThrowIfZero(0, MathGuardExceptionKind.DivideByZero, null, null));

        Assert.Equal(expected.Message, actual.Message);
    }
}
