using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using System.Runtime.InteropServices;

namespace MathForge.LinearAlgebra.Matrices;

/// <summary>A fixed 4-by-4 matrix with immutable entries.</summary>
/// <typeparam name="T">The scalar type implementing generic math.</typeparam>
/// <remarks>
/// Entries Mij denote one-based row i and column j. The constructor accepts
/// values in row-major order. Matrix multiplication uses column vectors.
/// Arithmetic and determinants follow T's native arithmetic and overflow behavior.
/// </remarks>
[StructLayout(LayoutKind.Auto)]
public readonly struct Matrix4x4<T> where T : INumber<T>
{
    /// <summary>Gets the entry in row 1, column 1.</summary>
    public T M11 { get; }
    /// <summary>Gets the entry in row 1, column 2.</summary>
    public T M12 { get; }
    /// <summary>Gets the entry in row 1, column 3.</summary>
    public T M13 { get; }
    /// <summary>Gets the entry in row 1, column 4.</summary>
    public T M14 { get; }
    
    /// <summary>Gets the entry in row 2, column 1.</summary>
    public T M21 { get; }
    /// <summary>Gets the entry in row 2, column 2.</summary>
    public T M22 { get; }
    /// <summary>Gets the entry in row 2, column 3.</summary>
    public T M23 { get; }
    /// <summary>Gets the entry in row 2, column 4.</summary>
    public T M24 { get; }
    
    /// <summary>Gets the entry in row 3, column 1.</summary>
    public T M31 { get; }
    /// <summary>Gets the entry in row 3, column 2.</summary>
    public T M32 { get; }
    /// <summary>Gets the entry in row 3, column 3.</summary>
    public T M33 { get; }
    /// <summary>Gets the entry in row 3, column 4.</summary>
    public T M34 { get; }
    
    /// <summary>Gets the entry in row 4, column 1.</summary>
    public T M41 { get; }
    /// <summary>Gets the entry in row 4, column 2.</summary>
    public T M42 { get; }
    /// <summary>Gets the entry in row 4, column 3.</summary>
    public T M43 { get; }
    /// <summary>Gets the entry in row 4, column 4.</summary>
    public T M44 { get; }

    /// <summary>Initializes the matrix from entries supplied in row-major order.</summary>
    public Matrix4x4(T m11, T m12, T m13, T m14, T m21, T m22, T m23, T m24, T m31, T m32, T m33, T m34, T m41, T m42, T m43, T m44)
    {
        M11 = m11;
        M12 = m12;
        M13 = m13;
        M14 = m14;
        M21 = m21;
        M22 = m22;
        M23 = m23;
        M24 = m24;
        M31 = m31;
        M32 = m32;
        M33 = m33;
        M34 = m34;
        M41 = m41;
        M42 = m42;
        M43 = m43;
        M44 = m44;
    }

    /// <summary>Returns a value with all components set to zero.</summary>
    public static Matrix4x4<T> Zero => new(
            T.Zero, T.Zero, T.Zero, T.Zero,
            T.Zero, T.Zero, T.Zero, T.Zero,
            T.Zero, T.Zero, T.Zero, T.Zero,
            T.Zero, T.Zero, T.Zero, T.Zero);

    /// <summary>Returns the identity element that leaves its operand unchanged.</summary>
    public static Matrix4x4<T> Identity => new(
            T.One, T.Zero, T.Zero, T.Zero,
            T.Zero, T.One, T.Zero, T.Zero,
            T.Zero, T.Zero, T.One, T.Zero,
            T.Zero, T.Zero, T.Zero, T.One);

    /// <summary>Computes the determinant using the scalar type's arithmetic.</summary>
    public T Determinant => M11 * (M22 * (M33 * M44 - M34 * M43) - M23 * (M32 * M44 - M34 * M42) + M24 * (M32 * M43 - M33 * M42)) - M12 * (M21 * (M33 * M44 - M34 * M43) - M23 * (M31 * M44 - M34 * M41) + M24 * (M31 * M43 - M33 * M41)) + M13 * (M21 * (M32 * M44 - M34 * M42) - M22 * (M31 * M44 - M34 * M41) + M24 * (M31 * M42 - M32 * M41)) - M14 * (M21 * (M32 * M43 - M33 * M42) - M22 * (M31 * M43 - M33 * M41) + M23 * (M31 * M42 - M32 * M41));

    /// <summary>Returns a matrix with rows and columns exchanged.</summary>
    public Matrix4x4<T> Transpose() => new(
            M11, M21, M31, M41,
            M12, M22, M32, M42,
            M13, M23, M33, M43,
            M14, M24, M34, M44);

    /// <summary>Adds the two operands.</summary>
    public static Matrix4x4<T> operator +(Matrix4x4<T> left, Matrix4x4<T> right) =>
        new(
            left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M14 + right.M14,
            left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23, left.M24 + right.M24,
            left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33, left.M34 + right.M34,
            left.M41 + right.M41, left.M42 + right.M42, left.M43 + right.M43, left.M44 + right.M44);

    /// <summary>Subtracts the right operand from the left.</summary>
    public static Matrix4x4<T> operator -(Matrix4x4<T> left, Matrix4x4<T> right) =>
        new(
            left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M14 - right.M14,
            left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23, left.M24 - right.M24,
            left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33, left.M34 - right.M34,
            left.M41 - right.M41, left.M42 - right.M42, left.M43 - right.M43, left.M44 - right.M44);

    /// <summary>Multiplies the operands in the given order, applying scalar factors to every entry.</summary>
    public static Matrix4x4<T> operator *(Matrix4x4<T> left, Matrix4x4<T> right) =>
        new(
            left.M11 * right.M11 + left.M12 * right.M21 + left.M13 * right.M31 + left.M14 * right.M41, left.M11 * right.M12 + left.M12 * right.M22 + left.M13 * right.M32 + left.M14 * right.M42, left.M11 * right.M13 + left.M12 * right.M23 + left.M13 * right.M33 + left.M14 * right.M43, left.M11 * right.M14 + left.M12 * right.M24 + left.M13 * right.M34 + left.M14 * right.M44,
            left.M21 * right.M11 + left.M22 * right.M21 + left.M23 * right.M31 + left.M24 * right.M41, left.M21 * right.M12 + left.M22 * right.M22 + left.M23 * right.M32 + left.M24 * right.M42, left.M21 * right.M13 + left.M22 * right.M23 + left.M23 * right.M33 + left.M24 * right.M43, left.M21 * right.M14 + left.M22 * right.M24 + left.M23 * right.M34 + left.M24 * right.M44,
            left.M31 * right.M11 + left.M32 * right.M21 + left.M33 * right.M31 + left.M34 * right.M41, left.M31 * right.M12 + left.M32 * right.M22 + left.M33 * right.M32 + left.M34 * right.M42, left.M31 * right.M13 + left.M32 * right.M23 + left.M33 * right.M33 + left.M34 * right.M43, left.M31 * right.M14 + left.M32 * right.M24 + left.M33 * right.M34 + left.M34 * right.M44,
            left.M41 * right.M11 + left.M42 * right.M21 + left.M43 * right.M31 + left.M44 * right.M41, left.M41 * right.M12 + left.M42 * right.M22 + left.M43 * right.M32 + left.M44 * right.M42, left.M41 * right.M13 + left.M42 * right.M23 + left.M43 * right.M33 + left.M44 * right.M43, left.M41 * right.M14 + left.M42 * right.M24 + left.M43 * right.M34 + left.M44 * right.M44);

    /// <summary>Multiplies the operands in the given order, applying scalar factors to every entry.</summary>
    public static Matrix4x4<T> operator *(Matrix4x4<T> matrix, T scalar) =>
        new(
            matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar, matrix.M14 * scalar,
            matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar, matrix.M24 * scalar,
            matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar, matrix.M34 * scalar,
            matrix.M41 * scalar, matrix.M42 * scalar, matrix.M43 * scalar, matrix.M44 * scalar);

    /// <summary>Multiplies this matrix by a column vector.</summary>
    public static Vector4<T> operator *(Matrix4x4<T> matrix, Vector4<T> vector) =>
        new(
            matrix.M11 * vector.X + matrix.M12 * vector.Y + matrix.M13 * vector.Z + matrix.M14 * vector.W,
            matrix.M21 * vector.X + matrix.M22 * vector.Y + matrix.M23 * vector.Z + matrix.M24 * vector.W,
            matrix.M31 * vector.X + matrix.M32 * vector.Y + matrix.M33 * vector.Z + matrix.M34 * vector.W,
            matrix.M41 * vector.X + matrix.M42 * vector.Y + matrix.M43 * vector.Z + matrix.M44 * vector.W);

    /// <summary>Copies the entries to an independent mutable dense matrix.</summary>
    public Matrix<T> ToMatrix() => new(4, 4, [M11, M12, M13, M14, M21, M22, M23, M24, M31, M32, M33, M34, M41, M42, M43, M44]);
}
