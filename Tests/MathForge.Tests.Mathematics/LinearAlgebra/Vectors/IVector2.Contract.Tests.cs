using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Vectors;

public class IVector2_Contract_Tests
{
    [Fact]
    public void VectorAlgorithm_ReturnsConsistentResults_WhenUsingNamedGenericAndExternalVectors()
    {
        var named = new Int2(3, 5);
        var generic = new Vector2<int>(3, 5);
        var external = new MinimalVector(3, 5);

        var namedResult = Transform(named, 2);
        var genericResult = Transform(generic, 2);
        var externalResult = Transform(external, 2);

        Assert.Equal(new Int2(4, 5), namedResult);
        Assert.Equal(new Vector2<int>(4, 5), genericResult);
        Assert.Equal(new MinimalVector(4, 5), externalResult);
    }

    private static TVector Transform<TVector, T>(TVector value, T scale)
        where TVector : struct, IVector2<TVector, T>
        where T : INumber<T>
    {
        var changed = TVector.Add(TVector.Add(value, TVector.UnitX), TVector.Zero);
        changed = TVector.Subtract(TVector.Add(changed, TVector.One), TVector.One);
        return TVector.Divide(TVector.Scale(changed, scale), scale);
    }

    private readonly record struct MinimalVector(int X, int Y) : IVector2<MinimalVector, int>
    {
        public static MinimalVector Create(int x, int y) => new(x, y);
    }
}
