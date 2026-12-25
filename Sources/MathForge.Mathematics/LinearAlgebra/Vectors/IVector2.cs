using System.Numerics;

namespace MathForge.LinearAlgebra.Vectors;

public interface IVector2<TSelf, T>
	where TSelf : struct, IVector2<TSelf, T>
	where T : INumber<T>
{
	public T X { get; }

	public T Y { get; }

	public static abstract TSelf Create(T x, T y);

    public static virtual TSelf Zero => TSelf.Create(T.Zero, T.Zero);
    
    public static virtual TSelf One => TSelf.Create(T.One, T.One);
    
    public static virtual TSelf UnitX => TSelf.Create(T.One, T.Zero);
    
    public static virtual TSelf UnitY => TSelf.Create(T.Zero, T.One);

    public static virtual TSelf Add(TSelf left, TSelf right) => TSelf.Create(left.X + right.X, left.Y + right.Y);
    
    public static virtual TSelf Subtract(TSelf left, TSelf right) => TSelf.Create(left.X - right.X, left.Y - right.Y);
    
    public static virtual TSelf Scale(TSelf value, T scalar) => TSelf.Create(value.X * scalar, value.Y * scalar);
    
    public static virtual TSelf Divide(TSelf value, T scalar) => TSelf.Create(value.X / scalar, value.Y / scalar);
}
