using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Exceptions;

public sealed class MathGuard_Arguments_Tests
{
    [Fact]
    public void NullArguments_ReportCallerExpression()
    {
        string? value = null;
       
        Assert.Throws<ArgumentNullException>("value", () => MathGuard.ThrowIfNull(value));
        Assert.Throws<ArgumentNullException>("value", () => MathGuard.ThrowIfNullOrEmpty(value));
        Assert.Throws<ArgumentNullException>("value", () => MathGuard.ThrowIfNullOrWhiteSpace(value));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("invalid")]
    public void StringGuards_DistinguishEmptyAndWhiteSpace(string? message)
    {
        MathGuard.ThrowIfNull("", message: message);
        MathGuard.ThrowIfNullOrEmpty(" ", message: message);
        MathGuard.ThrowIfNullOrWhiteSpace(" a ", message: message);
       
        var empty = Assert.Throws<ArgumentException>("text", () => MathGuard.ThrowIfNullOrEmpty("", "text", message));
        var spaces = Assert.Throws<ArgumentException>("text", () => MathGuard.ThrowIfNullOrWhiteSpace(" \t", "text", message));
       
        if (message is not null)
        {
            Assert.StartsWith(message, empty.Message);
            Assert.StartsWith(message, spaces.Message);
        }
    }

    [Fact]
    public void CustomMessage_PreservesNullException()
    {
        var error = Assert.Throws<ArgumentNullException>("text", () => MathGuard.ThrowIfNullOrEmpty(null, "text", "missing"));
       
        Assert.StartsWith("missing", error.Message);
    }
}
