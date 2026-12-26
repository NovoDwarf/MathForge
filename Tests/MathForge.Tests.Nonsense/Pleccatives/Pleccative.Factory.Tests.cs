using MathForge.Nonsense.Plecatives;
using MathForge.Nonsense.Pleccatives;
using Xunit;

namespace MathForge.Tests.Nonsense.Pleccatives;

public sealed class Pleccative_Factory_Tests
{
    [Fact]
    public void Plecative_PreservesMagnitude_WhenCreatingThirdSign()
    {
        var number = Pleccative.Plecative(5);

        Assert.Equal(PleccativeSign.Pleccative, number.Sign);
        Assert.Equal(5, number.Magnitude);
    }
}
