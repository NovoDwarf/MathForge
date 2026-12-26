using System.Numerics;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.LinearAlgebra.Decompositions;

/// <summary>Thin Householder QR factorization A = Q R for full-column-rank matrices.</summary>
/// <remarks>Supports rectangular matrices with rows greater than or equal to columns.
/// Rank detection uses a tolerance relative to the largest element of A.</remarks>
public sealed class QrDecomposition<T> where T : IFloatingPointIeee754<T>
{
    private readonly Matrix<T> _q;
    private readonly Matrix<T> _r;
    
    private QrDecomposition(Matrix<T> q, Matrix<T> r)
    {
        _q = q;
        _r = r;
    }

    /// <summary>Gets the number of matrix rows.</summary>
    public int Rows => _q.Rows;
    
    /// <summary>Gets the number of matrix columns.</summary>
    public int Columns => _q.Columns;
    
    /// <summary>Computes a thin QR factorization, rejecting columns below the relative rank threshold.</summary>
    public static QrDecomposition<T> Factor(Matrix<T> matrix, T relativeTolerance)
    {
        MathGuard.ThrowIfNull(matrix);
        MathGuard.ThrowIfLessThan(matrix.Rows, matrix.Columns, MathGuardExceptionKind.Argument, nameof(matrix), "Matrix must have at least as many rows as columns.");
        MathGuard.ThrowIfNotInRange(relativeTolerance, Intervals.Interval.ClosedOpen(T.Zero, T.One), MathGuardExceptionKind.OutOfRangeDefault, nameof(relativeTolerance), null);

        var scale = T.Zero;
       
        foreach (var value in matrix.AsSpan())
        {
            MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Argument, nameof(matrix), "Matrix elements must be finite.");

            scale = T.Max(scale, T.Abs(value));
        }

        MathGuard.ThrowIfZero(scale, MathGuardExceptionKind.Arithmetic, null, "The matrix is rank deficient.");

        var rows = matrix.Rows;
        var columns = matrix.Columns;
        var work = matrix.Clone();
        var reflectors = new Matrix<T>(rows, columns);
       
        for (var column = 0; column < columns; column++)
        {
            var norm = T.Zero;
           
            for (var row = column; row < rows; row++)
                norm = T.Hypot(norm, work[row, column]);

            MathGuard.ThrowIfNotFinite(norm, MathGuardExceptionKind.Arithmetic, null, "QR factorization exceeded the numeric range.");
            
            MathGuard.ThrowIfZero(norm, MathGuardExceptionKind.Arithmetic, null, "The matrix is rank deficient at the requested tolerance.");
            MathGuard.ThrowIfLessThanOrEqual(norm / scale, relativeTolerance, MathGuardExceptionKind.Arithmetic, null, "The matrix is rank deficient at the requested tolerance.");

            var sign = T.CopySign(T.One, work[column, column]);
           
            for (var row = column; row < rows; row++)
                reflectors[row, column] = work[row, column] / norm;

            reflectors[column, column] += sign;
           
            var reflectorNorm = T.Zero;
           
            for (var row = column; row < rows; row++)
                reflectorNorm = T.Hypot(reflectorNorm, reflectors[row, column]);

            for (var row = column; row < rows; row++)
                reflectors[row, column] /= reflectorNorm;

            for (var target = column + 1; target < columns; target++)
                ApplyReflector(work, reflectors, column, target);

            work[column, column] = -sign * norm;
            
            for (var row = column + 1; row < rows; row++)
                work[row, column] = T.Zero;
        }

        var q = new Matrix<T>(rows, columns);
        
        for (var index = 0; index < columns; index++)
            q[index, index] = T.One;

        for (var column = columns - 1; column >= 0; column--)
        for (var target = 0; target < columns; target++)
            ApplyReflector(q, reflectors, column, target);

        var r = new Matrix<T>(columns, columns);
        
        for (var row = 0; row < columns; row++)
        for (var column = row; column < columns; column++)
            r[row, column] = work[row, column];

        return new QrDecomposition<T>(q, r);
    }

    /// <summary>Computes a thin QR factorization, rejecting columns below the relative rank threshold.</summary>
    public static QrDecomposition<T> Factor(Matrix<T> matrix)
    {
        MathGuard.ThrowIfNull(matrix);
        return Factor(matrix, Floats<T>.MachineEpsilon);
    }

    /// <summary>Returns the factor with orthonormal columns.</summary>
    public Matrix<T> Orthogonal() => _q.Clone();
    
    /// <summary>Returns the upper triangular factor.</summary>
    public Matrix<T> Upper() => _r.Clone();

    /// <summary>
    /// Solves the full-column-rank least-squares problem min ||A x - b||₂.
    /// </summary>
    public T[] Solve(ReadOnlySpan<T> rightHandSide)
    {
        MathGuard.ThrowIfLengthMismatch(rightHandSide, Rows, MathGuardExceptionKind.Argument, nameof(rightHandSide), "Right-hand side length must equal matrix row count.");
        MathGuard.ThrowIfAnyNotFinite(rightHandSide, MathGuardExceptionKind.Argument, nameof(rightHandSide), "Right-hand side must be finite.");

        var result = _q.Transpose().Multiply(rightHandSide);
       
        for (var row = Columns - 1; row >= 0; row--)
        {
            var value = result[row];
            for (var column = row + 1; column < Columns; column++)
                value = T.FusedMultiplyAdd(-_r[row, column], result[column], value);

            result[row] = value / _r[row, row];
            MathGuard.ThrowIfNotFinite(result[row], MathGuardExceptionKind.Arithmetic, null, "Solution exceeded the numeric range.");
        }

        return result;
    }

    private static void ApplyReflector(Matrix<T> matrix, Matrix<T> reflectors, int reflector, int column)
    {
        var dot = T.Zero;
       
        for (var row = reflector; row < matrix.Rows; row++)
            dot = T.FusedMultiplyAdd(reflectors[row, reflector], matrix[row, column], dot);

        for (var row = reflector; row < matrix.Rows; row++)
        {
            var component = reflectors[row, reflector];
            var projection = component * dot;
            var value = (matrix[row, column] - projection) - projection;
            
            MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Arithmetic, nameof(value), "QR factorization exceeded the numeric range.");

            matrix[row, column] = value;
        }
    }
}
