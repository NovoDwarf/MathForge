using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using System.Runtime.InteropServices;

namespace MathForge.LinearAlgebra.Matrices;

/// <summary>A fixed 3-by-3 matrix with immutable entries.</summary>
/// <typeparam name="T">The scalar type implementing generic math.</typeparam>
/// <remarks>
/// Entries Mij denote one-based row i and column j. The constructor accepts
/// values in row-major order. Matrix multiplication uses column vectors.
/// Arithmetic and determinants follow T's native arithmetic and overflow behavior.
/// </remarks>
[StructLayout(LayoutKind.Auto)]
public readonly struct Matrix3x3<T> where T : INumber<T>
{
    public T M11 { get; }
    public T M12 { get; }
    public T M13 { get; }
    
    public T M21 { get; }
    public T M22 { get; }
    public T M23 { get; }
    
    public T M31 { get; }
    public T M32 { get; }
    public T M33 { get; }

    public Matrix3x3(T m11, T m12, T m13, T m21, T m22, T m23, T m31, T m32, T m33)
    {
        M11 = m11;
        M12 = m12;
        M13 = m13;
        M21 = m21;
        M22 = m22;
        M23 = m23;
        M31 = m31;
        M32 = m32;
        M33 = m33;
    }

    public static Matrix3x3<T> Zero => new(
            T.Zero, T.Zero, T.Zero,
            T.Zero, T.Zero, T.Zero,
            T.Zero, T.Zero, T.Zero);

    public static Matrix3x3<T> Identity => new(
            T.One, T.Zero, T.Zero,
            T.Zero, T.One, T.Zero,
            T.Zero, T.Zero, T.One);

    /// <summary>Computes the determinant using the scalar type's arithmetic.</summary>
    public T Determinant => M11 * (M22 * M33 - M23 * M32) - M12 * (M21 * M33 - M23 * M31) + M13 * (M21 * M32 - M22 * M31);

    /// <summary>Returns a matrix with rows and columns exchanged.</summary>
    public Matrix3x3<T> Transpose() => new(
            M11, M21, M31,
            M12, M22, M32,
            M13, M23, M33);

    public static Matrix3x3<T> operator +(Matrix3x3<T> left, Matrix3x3<T> right) =>
        new(
            left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13,
            left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23,
            left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33);

    public static Matrix3x3<T> operator -(Matrix3x3<T> left, Matrix3x3<T> right) =>
        new(
            left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13,
            left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23,
            left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33);

    public static Matrix3x3<T> operator *(Matrix3x3<T> left, Matrix3x3<T> right) =>
        new(
            left.M11 * right.M11 + left.M12 * right.M21 + left.M13 * right.M31, left.M11 * right.M12 + left.M12 * right.M22 + left.M13 * right.M32, left.M11 * right.M13 + left.M12 * right.M23 + left.M13 * right.M33,
            left.M21 * right.M11 + left.M22 * right.M21 + left.M23 * right.M31, left.M21 * right.M12 + left.M22 * right.M22 + left.M23 * right.M32, left.M21 * right.M13 + left.M22 * right.M23 + left.M23 * right.M33,
            left.M31 * right.M11 + left.M32 * right.M21 + left.M33 * right.M31, left.M31 * right.M12 + left.M32 * right.M22 + left.M33 * right.M32, left.M31 * right.M13 + left.M32 * right.M23 + left.M33 * right.M33);

    public static Matrix3x3<T> operator *(Matrix3x3<T> matrix, T scalar) =>
        new(
            matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar,
            matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar,
            matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar);

    /// <summary>Multiplies this matrix by a column vector.</summary>
    public static Vector3<T> operator *(Matrix3x3<T> matrix, Vector3<T> vector) =>
        new(
            matrix.M11 * vector.X + matrix.M12 * vector.Y + matrix.M13 * vector.Z,
            matrix.M21 * vector.X + matrix.M22 * vector.Y + matrix.M23 * vector.Z,
            matrix.M31 * vector.X + matrix.M32 * vector.Y + matrix.M33 * vector.Z);

    /// <summary>Copies the entries to an independent mutable dense matrix.</summary>
    public Matrix<T> ToMatrix() => new(3, 3, [M11, M12, M13, M21, M22, M23, M31, M32, M33]);
}
