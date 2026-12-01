using MathForge.Fields;

namespace MathForge.Tests.Mathematics;

public sealed class FieldTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Dispose_PreventsAllFurtherBufferAccess(bool pooled)
    {
        var field = pooled ? Field<int>.Rent(2, 2) : new Field<int>(2, 2);
        field[0, 0] = 17;
        Assert.Equal(17, field.GetUnchecked(0));

        field.Dispose();
        field.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _ = field.Values.Length);
        Assert.Throws<ObjectDisposedException>(() => field[0, 0]);
        Assert.Throws<ObjectDisposedException>(() => field[0, 0] = 1);
        Assert.Throws<ObjectDisposedException>(() => field.GetUnchecked(0));
        Assert.Throws<ObjectDisposedException>(() => field.GetUnchecked(0, 0));
        Assert.Throws<ObjectDisposedException>(() => field.SetUnchecked(0, 1));
        Assert.Throws<ObjectDisposedException>(() => field.SetUnchecked(0, 0, 1));
    }

    [Fact]
    public void Rent_ClearsReusedValues()
    {
        using (var first = Field<int>.Rent(2, 2))
        {
            first.Values.Fill(42);
        }

        using var second = Field<int>.Rent(2, 2);
        var values = second.Values.ToArray();

        Assert.Equal(new int[4], values);
    }

    [Theory]
    [InlineData(-1, 2)]
    [InlineData(2, 0)]
    public void Constructor_ValidatesDimensionsBeforeAllocation(int width, int height)
    {
        var act = () => { var field = new Field<int>(width, height); };

        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
