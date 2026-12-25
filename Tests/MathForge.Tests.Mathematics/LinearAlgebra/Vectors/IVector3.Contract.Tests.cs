using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Vectors;

public class IVector3_Contract_Tests
{
    [Fact]
    public void VectorOperations_ReturnConsistentResults_WhenUsingNamedAndGenericVectors()
    {
        var named = new Int3(2, 4, 6);
        var generic = new Vector3<int>(2, 4, 6);

        var namedResult = Offset<Int3, int>(named);
        var genericResult = Offset<Vector3<int>, int>(generic);

        Assert.Equal(new Int3(2, 4, 7), namedResult);
        Assert.Equal(new Vector3<int>(2, 4, 7), genericResult);
    }

    private static TVector Offset<TVector, T>(TVector value)
        where TVector : struct, IVector3<TVector, T>
        where T : INumber<T> => TVector.Add(value, TVector.UnitZ);
}
