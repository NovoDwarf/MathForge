using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Vectors;

public class Vector2_Conversion_Tests
{
    [Fact]
    public void Vector_PreservesCoordinates_WhenConvertingDimensionsAndDeconstructing()
    {
        var original = new Vector2<int>(2, 3);

        var extended = (Vector4<int>)original;
        var shortened = (Vector2<int>)new Vector3<int>(5, 6, 7);
        var (x, y) = original;

        Assert.Equal(new Vector4<int>(2, 3, 0, 0), extended);
        Assert.Equal(new Vector2<int>(5, 6), shortened);
        Assert.Equal(2, x);
        Assert.Equal(3, y);
    }

    [Fact]
    public void Vector_PreservesTypes_WhenUsingNamedAndGenericInterfaces()
    {
        var named = new Int2(100000, 100000);
        var widened = new Double2(1.5, 2.5);

        var generic = (Vector2<int>)named;
        var roundTrip = (Int2)generic;
        var dot = Int2.Dot(named, named);
        var mixed = named + widened;
        var viaContract = Create<Int2, int>(3, 4);

        Assert.Equal(named, roundTrip);
        Assert.Equal(20_000_000_000L, dot);
        Assert.Equal(new Double2(100001.5, 100002.5), mixed);
        Assert.Equal(new Int2(3, 4), viaContract);
        Assert.Equal(new Vector2<int>(3, 4), Create<Vector2<int>, int>(3, 4));
    }

    private static TVector Create<TVector, T>(T x, T y)
        where TVector : struct, IVector2<TVector, T>
        where T : INumber<T> => TVector.Create(x, y);

    [Fact]
    public void Convert_UsesRequestedMode_WhenChangingNumericType()
    {
        var vector = new Vector2<int>(300, -1);

        var checkedError = Record.Exception(() => vector.ConvertChecked<byte>());
        var saturated = vector.ConvertSaturating<byte>();
        var truncated = vector.ConvertTruncating<byte>();

        Assert.IsType<OverflowException>(checkedError);
        Assert.Equal(new Vector2<byte>(255, 0), saturated);
        Assert.Equal(new Vector2<byte>(44, 255), truncated);
    }
}
