using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using MathForge.Intervals;
using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Exceptions;

public sealed class MathGuard_Contract_Tests
{
    [Fact]
    public void MathGuard_UsesCanonicalDiagnosticParameters_WhenOverloadIsPublic()
    {
        var methods = typeof(MathGuard).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        var visible = methods.Where(method => method.GetCustomAttribute<EditorBrowsableAttribute>()?.State != EditorBrowsableState.Never).ToArray();

        var signatures = visible.Select(method =>
        {
            var parameters = method.GetParameters();
            var exact = parameters.Length >= 4 && parameters[^3].ParameterType == typeof(MathGuardExceptionKind);
            return (Parameters: parameters, Exact: exact);
        }).ToArray();

        Assert.NotEmpty(signatures);
        Assert.All(signatures, signature =>
        {
            var parameters = signature.Parameters;
            Assert.Equal("paramName", parameters[^2].Name);
            Assert.Equal(typeof(string), parameters[^2].ParameterType);
            Assert.Equal("message", parameters[^1].Name);
            Assert.Equal(typeof(string), parameters[^1].ParameterType);

            var expression = parameters[^2].GetCustomAttribute<CallerArgumentExpressionAttribute>();
           
            if (signature.Exact)
            {
                Assert.False(parameters[^2].IsOptional);
                Assert.False(parameters[^1].IsOptional);
                Assert.Null(expression);
            }
            else
            {
                Assert.True(parameters[^2].IsOptional);
                Assert.True(parameters[^1].IsOptional);
                Assert.NotNull(expression);
                Assert.Equal(parameters[0].Name, expression!.ParameterName);
            }
        });
    }

    [Fact]
    public void MathGuard_AcceptsNamedMessage_WhenParameterNameIsOmitted()
    {
        const double number = double.NaN;
        var interval = Interval.Closed(0d, 1d);
        const string message = "bad argument";

        var finite = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNotFinite(number, message: message));
        var nan = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfIsNaN(number, message: message));
        var range = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNotInRange(number, interval, message: message));
        var probability = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNotProbability(number, message: message));
        var open = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNotOpenProbability(number, message: message));

        Assert.Equal(new ArgumentOutOfRangeException(nameof(number), number, message).Message, finite.Message);
        Assert.Equal(new ArgumentOutOfRangeException(nameof(number), message).Message, nan.Message);
        Assert.Equal(finite.Message, range.Message);
        Assert.Equal(nan.Message, probability.Message);
        Assert.Equal(nan.Message, open.Message);
        Assert.Equal(number, finite.ActualValue);
        Assert.Equal(number, range.ActualValue);
        Assert.Null(nan.ActualValue);
        Assert.Null(probability.ActualValue);
        Assert.Null(open.ActualValue);
        Assert.All([finite, nan, range, probability, open], error => Assert.Equal(nameof(number), error.ParamName));
    }

    [Fact]
    public void Probability_PreservesDefaultConstructor_WhenParameterNameIsExplicit()
    {
        const double probability = -0.5;
        var expectedDefault = new ArgumentOutOfRangeException(nameof(probability));

        var inferred = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNotProbability(probability));
        var unnamed = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNotProbability(probability, paramName: null));
        var canonical = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNotProbability(probability, paramName: nameof(probability), message: null));
        var exact = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfNotProbability(probability, MathGuardExceptionKind.OutOfRange, nameof(probability), null));

        Assert.Equal(expectedDefault.Message, inferred.Message);
        Assert.Equal(new ArgumentOutOfRangeException(paramName: null).Message, unnamed.Message);
        Assert.Equal(expectedDefault.Message, canonical.Message);
        Assert.Equal(new ArgumentOutOfRangeException(nameof(probability), (string?)null).Message, exact.Message);
        Assert.Null(inferred.ActualValue);
        Assert.Null(unnamed.ActualValue);
        Assert.Null(canonical.ActualValue);
        Assert.Null(exact.ActualValue);
    }

    [Fact]
    public void MathGuard_PreservesCanonicalOrder_WhenUsingGeneralArgumentGuard()
    {
        const bool unexpected = true;
        const string message = "bad argument";
        var expected = new ArgumentException(message, nameof(unexpected));

        var canonical = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfArgumentInvalid(unexpected, nameof(unexpected), message));
        var inferred = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfArgumentInvalid(unexpected, message: message));
        var unnamed = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfArgumentInvalid(unexpected, paramName: null, message: message));
        var range = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfOutOfRange(unexpected, message: message));

        Assert.Equal(expected.Message, canonical.Message);
        Assert.Equal(expected.Message, inferred.Message);
        Assert.Equal(new ArgumentException(message, paramName: null).Message, unnamed.Message);
        Assert.Equal(nameof(unexpected), canonical.ParamName);
        Assert.Equal(nameof(unexpected), inferred.ParamName);
        Assert.Null(unnamed.ParamName);
        Assert.Equal(nameof(unexpected), range.ParamName);
        Assert.Null(range.ActualValue);
    }
}
