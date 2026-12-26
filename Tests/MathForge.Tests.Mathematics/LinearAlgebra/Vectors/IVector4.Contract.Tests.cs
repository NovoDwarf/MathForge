using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Vectors;

public class IVector4_Contract_Tests
{
    [Fact]
    public void VectorOperations_ReturnConsistentResults_WhenUsingNamedAndGenericVectors()
    {
        var named = new Double4(2, 4, 6, 8);
        var generic = new Vector4<double>(2, 4, 6, 8);

        var namedResult = Offset<Double4, double>(named);
        var genericResult = Offset<Vector4<double>, double>(generic);

        Assert.Equal(new Double4(2, 4, 6, 9), namedResult);
        Assert.Equal(new Vector4<double>(2, 4, 6, 9), genericResult);
    }

    private static TVector Offset<TVector, T>(TVector value)
        where TVector : struct, IVector4<TVector, T>
        where T : INumber<T> => TVector.Add(value, TVector.UnitW);
}
