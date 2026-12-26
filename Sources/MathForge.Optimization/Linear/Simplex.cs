using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerics;
using MathForge.Numerics.Comparers;
using MathForge.Numerics.Exceptions;
using MathForge.Optimization.Multivariate;

namespace MathForge.Optimization.Linear;

/// <summary>
/// Dense two-phase simplex for non-negative decision variables.
/// </summary>
public static class Simplex
{
    private sealed class Tableau
    {
        private readonly Matrix<double> _data;
        private readonly int[] _basis;
        
        private readonly int _variables;
        private readonly int _rows;
        private readonly int _rhs;
        private readonly int _limit;
       
        private readonly double _tolerance;

        public Tableau(Matrix<double> a, ReadOnlySpan<double> bounds, double tolerance, int limit)
        {
            _limit = limit;
            _tolerance = tolerance;

            _variables = a.Columns;
            _rows = a.Rows;
            _basis = new int[_rows];

            var artificial = _variables + _rows;

            _rhs = artificial;

            foreach (var bound in bounds)
            {
                if (NumericUtils.LessThan(bound, 0d, 0d))
                    _rhs++;
            }

            _data = new Matrix<double>(_rows + 1, _rhs + 1);
            for (var i = 0; i < _rows; i++)
            {
                // Normalize equivalent constraints before applying absolute pivot tolerances.
                var scale = 0.0;

                foreach (var coefficient in a.GetRowSpan(i))
                    scale = Math.Max(scale, Math.Abs(coefficient));

                if (FloatingPointComparer.IsNearlyZero(scale, 0d))
                    scale = 1;

                var sign = NumericUtils.LessThan(bounds[i], 0d, 0d) ? -1 : 1;
                for (var j = 0; j < _variables; j++)
                    _data[i, j] = sign * a[i, j] / scale;

                _data[i, _variables + i] = sign;
                _data[i, _rhs] = Math.Abs(bounds[i]) / scale;

                MathGuard.ThrowIfNotFinite(_data[i, _rhs]);

                _basis[i] = sign > 0 ? _variables + i : artificial++;
                _data[i, _basis[i]] = 1;
            }
        }

        public int Iterations { get; private set; }

        public double Value => _data[_rows, _rhs];

        public LinearProgramStatus Solve(ReadOnlySpan<double> objective)
        {
            var columns = _variables + _rows;

            if (_rhs > columns)
            {
                var status = FindFeasibleBasis(columns);
                if (status != LinearProgramStatus.Optimal)
                    return status;
            }

            var costs = _data.GetRowSpan(_rows);
            costs.Clear();

            for (var j = 0; j < _variables; j++)
                costs[j] = -objective[j];

            CanonicalizeCosts();

            return Optimize(columns);
        }

        private LinearProgramStatus FindFeasibleBasis(int columns)
        {
            _data.GetRowSpan(_rows)[columns.._rhs].Fill(1);

            CanonicalizeCosts();

            var status = Optimize(_rhs);

            if (status != LinearProgramStatus.Optimal)
                return status;

            if (NumericUtils.LessThan(Value, 0d, _tolerance))
                return LinearProgramStatus.Infeasible;

            for (var i = 0; i < _rows; i++)
            {
                if (_basis[i] < columns)
                    continue;

                _data[i, _rhs] = 0;
                for (var j = 0; j < columns; j++)
                {
                    if (FloatingPointComparer.IsNearlyZero(_data[i, j], _tolerance))
                        continue;

                    if (Iterations >= _limit)
                        return LinearProgramStatus.IterationLimit;

                    Pivot(i, j);
                    break;
                }
            }

            return LinearProgramStatus.Optimal;
        }

        private void CanonicalizeCosts()
        {
            for (var i = 0; i < _rows; i++)
                Eliminate(_rows, i, _basis[i]);
        }

        private LinearProgramStatus Optimize(int columns)
        {
            while (true)
            {
                // Bland's rule uses the smallest eligible variable index on both ties.
                var entering = 0;

                while (entering < columns && NumericUtils.GreaterThanOrEqual(_data[_rows, entering], 0d, _tolerance))
                    entering++;

                if (entering == columns)
                    return LinearProgramStatus.Optimal;

                var leaving = FindLeavingRow(entering);
             
                if (leaving < 0)
                    return LinearProgramStatus.Unbounded;

                if (Iterations >= _limit)
                    return LinearProgramStatus.IterationLimit;

                Pivot(leaving, entering);
            }
        }

        private int FindLeavingRow(int entering)
        {
            var leaving = -1;
            var bestRatio = double.PositiveInfinity;

            for (var row = 0; row < _rows; row++)
            {
                var coefficient = _data[row, entering];
               
                if (NumericUtils.LessThanOrEqual(coefficient, 0d, _tolerance))
                    continue;

                var ratio = _data[row, _rhs] / coefficient;
                // A larger ratio can violate the tighter constraint, even within the pivot tolerance.

                if (leaving >= 0 && !NumericUtils.LessThan(ratio, bestRatio, 0d))
                {
                    if (!NumericUtils.Approximately(ratio, bestRatio, 0d) || _basis[row] >= _basis[leaving])
                        continue;
                }

                leaving = row;
                bestRatio = ratio;
            }

            return leaving;
        }

        private void Pivot(int row, int column)
        {
            var pivot = _data[row, column];
            var values = _data.GetRowSpan(row);

            for (var j = 0; j <= _rhs; j++)
                values[j] /= pivot;

            MathGuard.ThrowIfAnyNotFinite(values, MathGuardExceptionKind.Arithmetic, nameof(values), "Nonfinite pivot row.");

            for (var i = 0; i <= _rows; i++)
            {
                if (i != row)
                    Eliminate(i, row, column);
            }

            _basis[row] = column;
            Iterations++;
        }

        private void Eliminate(int target, int source, int column)
        {
            var row = _data.GetRowSpan(target);
            var factor = row[column];

            if (FloatingPointComparer.IsNearlyZero(factor, 0d))
                return;

            var pivot = _data.GetRowSpan(source);

            for (var j = 0; j <= _rhs; j++)
                row[j] = Math.FusedMultiplyAdd(-factor, pivot[j], row[j]);

            row[column] = 0;

            MathGuard.ThrowIfAnyNotFinite(row, MathGuardExceptionKind.Arithmetic, nameof(row), "Nonfinite simplex tableau.");
        }

        public double[] Point()
        {
            var result = new double[_variables];
            for (var i = 0; i < _rows; i++)
            {
                if (_basis[i] < _variables)
                    result[_basis[i]] = _data[i, _rhs];
            }

            return result;
        }
    }

    /// <summary>Maximizes the linear objective subject to the supplied upper bounds and nonnegative variables. Only an optimal result contains a solution point.</summary>
    /// <param name="constraints">Constraint matrix with one row per inequality and one column per variable.</param>
    /// <param name="bounds">Upper bound for each constraint row.</param>
    /// <param name="objective">Objective coefficient for each nonnegative decision variable.</param>
    /// <param name="tolerance">Absolute pivot tolerance after row scaling.</param>
    /// <param name="maxIterations">Maximum iteration budget.</param>
    /// <returns>The termination status, solution, objective value and pivot count. Unbounded problems return positive infinity.</returns>
    public static (LinearProgramStatus Status, double[] Point, double Value, int Iterations) Maximize(Matrix<double> constraints, ReadOnlySpan<double> bounds, ReadOnlySpan<double> objective, double tolerance = 1e-10, int maxIterations = 10000)
    {
        MathGuard.ThrowIfNull(constraints);
        MultivariateSearch.ValidatePoint(objective, tolerance, maxIterations);

        if (objective.Length != constraints.Columns || bounds.Length != constraints.Rows)
            throw new ArgumentException("Expected one row per bound and one column per coefficient.", nameof(constraints));

        const string finiteInput = "Linear programs require finite input.";
       
        MathGuard.ThrowIfAnyNotFinite(constraints.AsSpan(), MathGuardExceptionKind.Argument, nameof(constraints), finiteInput);
        MathGuard.ThrowIfAnyNotFinite(bounds, MathGuardExceptionKind.Argument, nameof(bounds), finiteInput);

        var tableau = new Tableau(constraints, bounds, tolerance, maxIterations);
        var status = tableau.Solve(objective);

        if (status != LinearProgramStatus.Optimal)
            return (status, [], status == LinearProgramStatus.Unbounded ? double.PositiveInfinity : double.NaN, tableau.Iterations);

        return (status, tableau.Point(), tableau.Value, tableau.Iterations);
    }
}
