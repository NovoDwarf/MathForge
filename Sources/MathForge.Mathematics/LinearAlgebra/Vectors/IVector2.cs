using System.Numerics;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>Defines the coordinate and arithmetic contract for a 2-component vector.</summary>
/// <typeparam name="TSelf">Concrete vector type implementing this contract.</typeparam>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public interface IVector2<TSelf, T>
	where TSelf : struct, IVector2<TSelf, T>
	where T : INumber<T>
{
	/// <summary>Gets the coordinate along the X axis.</summary>
	public T X { get; }

	/// <summary>Gets the coordinate along the Y axis.</summary>
	public T Y { get; }

	/// <summary>Constructs a vector from components supplied in axis order.</summary>
	public static abstract TSelf Create(T x, T y);

    /// <summary>Returns a value with all components set to zero.</summary>
    public static virtual TSelf Zero => TSelf.Create(T.Zero, T.Zero);
    
    /// <summary>Returns a value with all components set to one.</summary>
    public static virtual TSelf One => TSelf.Create(T.One, T.One);
    
    /// <summary>Gets the unit vector along positive X.</summary>
    public static virtual TSelf UnitX => TSelf.Create(T.One, T.Zero);
    
    /// <summary>Gets the unit vector along positive Y.</summary>
    public static virtual TSelf UnitY => TSelf.Create(T.Zero, T.One);

    /// <summary>Adds matching components of the two vectors.</summary>
    public static virtual TSelf Add(TSelf left, TSelf right) => TSelf.Create(left.X + right.X, left.Y + right.Y);
    
    /// <summary>Subtracts corresponding coordinates of the second vector from the first.</summary>
    public static virtual TSelf Subtract(TSelf left, TSelf right) => TSelf.Create(left.X - right.X, left.Y - right.Y);
    
    /// <summary>Multiplies every coordinate by the scalar.</summary>
    public static virtual TSelf Scale(TSelf value, T scalar) => TSelf.Create(value.X * scalar, value.Y * scalar);
    
    /// <summary>Divides each coordinate by the scalar.</summary>
    public static virtual TSelf Divide(TSelf value, T scalar) => TSelf.Create(value.X / scalar, value.Y / scalar);
}
