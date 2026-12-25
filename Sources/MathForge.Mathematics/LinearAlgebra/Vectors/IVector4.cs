using System.Numerics;

namespace MathForge.LinearAlgebra.Vectors;

public interface IVector4<TSelf, T>
	where TSelf : struct, IVector4<TSelf, T>
	where T : INumber<T>
{
	public T X { get; }

	public T Y { get; }

	public T Z { get; }

	public T W { get; }

	public static abstract TSelf Create(T x, T y, T z, T w);

    public static virtual TSelf Zero => TSelf.Create(T.Zero, T.Zero, T.Zero, T.Zero);
    
    public static virtual TSelf One => TSelf.Create(T.One, T.One, T.One, T.One);
    
    public static virtual TSelf UnitX => TSelf.Create(T.One, T.Zero, T.Zero, T.Zero);
    
    public static virtual TSelf UnitY => TSelf.Create(T.Zero, T.One, T.Zero, T.Zero);
    
    public static virtual TSelf UnitZ => TSelf.Create(T.Zero, T.Zero, T.One, T.Zero);
    
    public static virtual TSelf UnitW => TSelf.Create(T.Zero, T.Zero, T.Zero, T.One);

    public static virtual TSelf Add(TSelf left, TSelf right) => TSelf.Create(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);
   
    public static virtual TSelf Subtract(TSelf left, TSelf right) => TSelf.Create(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);
   
    public static virtual TSelf Scale(TSelf value, T scalar) => TSelf.Create(value.X * scalar, value.Y * scalar, value.Z * scalar, value.W * scalar);
   
    public static virtual TSelf Divide(TSelf value, T scalar) => TSelf.Create(value.X / scalar, value.Y / scalar, value.Z / scalar, value.W / scalar);
}
