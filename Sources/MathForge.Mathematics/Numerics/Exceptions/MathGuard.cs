using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Intervals;

namespace MathForge.Numerics.Exceptions;

/// <summary>Provides guards for numeric and general argument invariants.</summary>
/// <remarks>
/// Ordinary guards accept checked inputs, an optional parameter name and an optional message.
/// Numeric guards throw <see cref="ArgumentOutOfRangeException"/>; use <see cref="ThrowIfArgumentInvalid"/> for general argument errors.
/// Comparison guards use the numeric type's comparison semantics and do not reject NaN on their own.
/// Overloads accepting <see cref="MathGuardExceptionKind"/> preserve an explicit exception constructor and do not attach an actual value.
/// For a compound condition involving several parameters, supply the relevant argument name explicitly.
/// </remarks>
public static partial class MathGuard
{
    /// <summary>Throws when the value is NaN or infinite.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotFinite<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value should be a finite.")
        where TNumber : INumberBase<TNumber>
    {
        if (!TNumber.IsFinite(number))
            throw new ArgumentOutOfRangeException(paramName ?? nameof(number), number, message);
    }
    
    /// <summary>Throws when the value is outside the specified interval, respecting its endpoints.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="interval">The interval against which the value is checked.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotInRange<TNumber>(TNumber number, Interval<TNumber> interval, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value must belong to the specified interval.")
        where TNumber : INumber<TNumber>
    {
        if (!interval.Contains(number))
            throw new ArgumentOutOfRangeException(paramName ?? nameof(number), number, message);
    }
    
    /// <summary>Throws when the value is NaN.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>No actual value is attached to the exception.</remarks>
    public static void ThrowIfIsNaN<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value should be a number.")
        where TNumber : INumberBase<TNumber>
    {
        if (TNumber.IsNaN(number))
            throw new ArgumentOutOfRangeException(paramName ?? nameof(number), message);
    }

    /// <summary>Throws when the value is positive or negative infinity.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfIsInfinity<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value must not be infinite.")
        where TNumber : INumberBase<TNumber>
    {
        if (TNumber.IsInfinity(number))
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value equals zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfZero<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value must not be zero.")
        where TNumber : INumberBase<TNumber>
    {
        if (NumericUtils.AreEqual(number, TNumber.Zero))
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value does not equal zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotZero<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value must be zero.")
        where TNumber : INumberBase<TNumber>
    {
        if (!NumericUtils.AreEqual(number, TNumber.Zero))
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is less than zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own.</remarks>
    public static void ThrowIfNegative<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value must not be negative.")
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.LessThan(number, TNumber.Zero))
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is less than or equal to zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own.</remarks>
    public static void ThrowIfNegativeOrZero<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value must be positive.")
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.LessThanOrEqual(number, TNumber.Zero))
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is greater than zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own.</remarks>
    public static void ThrowIfPositive<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value must not be positive.")
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.GreaterThan(number, TNumber.Zero))
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is greater than or equal to zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own.</remarks>
    public static void ThrowIfPositiveOrZero<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = "Value must be negative.")
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.GreaterThanOrEqual(number, TNumber.Zero))
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is less than the specified bound.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own.</remarks>
    public static void ThrowIfLessThan<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.LessThan(number, other))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be greater than or equal to {other}.");
    }

    /// <summary>Throws when the value is less than or equal to the specified bound.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own.</remarks>
    public static void ThrowIfLessThanOrEqual<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.LessThanOrEqual(number, other))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be greater than {other}.");
    }

    /// <summary>Throws when the value is greater than the specified bound.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own.</remarks>
    public static void ThrowIfGreaterThan<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.GreaterThan(number, other))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be less than or equal to {other}.");
    }

    /// <summary>Throws when the value is greater than or equal to the specified bound.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own.</remarks>
    public static void ThrowIfGreaterThanOrEqual<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.GreaterThanOrEqual(number, other))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be less than {other}.");
    }
    
    /// <summary>Throws unless the value is a finite probability in the closed interval [0, 1].</summary>
    /// <typeparam name="T">The floating-point numeric type.</typeparam>
    /// <param name="value">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the parameter-name-only exception constructor.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>No actual value is attached to the exception.</remarks>
    public static void ThrowIfNotProbability<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null, string? message = null) where T : IFloatingPoint<T>
    {
        if (IsInvalidProbability(value))
            throw message is null ? new ArgumentOutOfRangeException(paramName) : new ArgumentOutOfRangeException(paramName, message);
    }

    /// <summary>Throws when the Boolean value is true.</summary>
    /// <param name="value">The Boolean argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfTrue(bool value, [CallerArgumentExpression(nameof(value))] string? paramName = null, string? message = null)
    {
        if (value)
            throw new ArgumentOutOfRangeException(paramName, value, message ?? "Value must be false.");
    }

    /// <summary>Throws when the Boolean value is false.</summary>
    /// <param name="value">The Boolean argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfFalse(bool value, [CallerArgumentExpression(nameof(value))] string? paramName = null, string? message = null)
    {
        if (!value)
            throw new ArgumentOutOfRangeException(paramName, value, message ?? "Value must be true.");
    }

    /// <summary>Throws when the value is not a positive power of two.</summary>
    /// <typeparam name="TNumber">The binary integer type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotPowerOfTwo<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : IBinaryInteger<TNumber>
    {
        if (!TNumber.IsPow2(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be a power of two.");
    }

    /// <summary>Throws when the integer is even.</summary>
    /// <typeparam name="TNumber">The binary integer type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfEven<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : IBinaryInteger<TNumber>
    {
        if (TNumber.IsEvenInteger(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be odd.");
    }

    /// <summary>Throws when the integer is odd.</summary>
    /// <typeparam name="TNumber">The binary integer type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfOdd<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : IBinaryInteger<TNumber>
    {
        if (TNumber.IsOddInteger(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be even.");
    }

    /// <summary>Throws when the value equals the specified comparison value.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfEquals<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.AreEqual(number, other))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must not be equal to {other}.");
    }

    /// <summary>Throws when the value does not equal the specified comparison value.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotEquals<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!NumericUtils.AreEqual(number, other))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be equal {other}.");
    }

    /// <summary>Throws when the value is inside the specified interval, respecting its endpoints.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="interval">The interval against which the value is checked.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfInRange<TNumber>(TNumber number, Interval<TNumber> interval,
        [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (interval.Contains(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be outside the specified interval.");
    }

    /// <summary>Throws unless the value belongs to the closed interval [minimum, maximum], rejecting unordered values and inverted bounds.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="minimum">The lower bound.</param>
    /// <param name="maximum">The upper bound.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotInRange<TNumber>(TNumber number, TNumber minimum, TNumber maximum,
        [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!(NumericUtils.GreaterThanOrEqual(number, minimum) && NumericUtils.LessThanOrEqual(number, maximum)))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be between {minimum} and {maximum}.");
    }

    /// <summary>Throws unless the value is finite and strictly positive.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotPositiveFinite<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!TNumber.IsFinite(number) || NumericUtils.LessThanOrEqual(number, TNumber.Zero))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be finite and positive.");
    }

    /// <summary>Throws unless the value is finite and nonnegative.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotNonNegativeFinite<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!TNumber.IsFinite(number) || NumericUtils.LessThan(number, TNumber.Zero))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be finite and nonnegative.");
    }

    /// <summary>Throws unless the value is finite and nonzero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotNonZeroFinite<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!TNumber.IsFinite(number) || TNumber.IsZero(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be finite and nonzero.");
    }

    /// <summary>Throws when the value is not a finite whole number.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    public static void ThrowIfNotInteger<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumberBase<TNumber>
    {
        if (!TNumber.IsInteger(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be an integer.");
    }
    
    /// <summary>Throws unless the value is a finite probability in the open interval (0, 1).</summary>
    /// <typeparam name="T">The floating-point numeric type.</typeparam>
    /// <param name="value">The numeric argument to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the parameter-name-only exception constructor.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>No actual value is attached to the exception.</remarks>
    public static void ThrowIfNotOpenProbability<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null, string? message = null) where T : IFloatingPoint<T>
    {
        if (IsInvalidOpenProbability(value))
            throw message is null ? new ArgumentOutOfRangeException(paramName) : new ArgumentOutOfRangeException(paramName, message);
    }

    /// <summary>Throws when a compound numeric range condition is violated.</summary>
    /// <param name="condition">A condition that indicates an invalid argument when true.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">The error message passed to the exception constructor.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>No actual value is attached to the exception.</remarks>
    public static void ThrowIfOutOfRange([DoesNotReturnIf(true)] bool condition, [CallerArgumentExpression(nameof(condition))] string? paramName = null, string? message = null)
    {
        if (condition)
            throw new ArgumentOutOfRangeException(paramName, message);
    }
    
    /// <summary>Throws when a general argument invariant is violated.</summary>
    /// <param name="condition">A condition that indicates an invalid argument when true.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">The error message passed to the exception constructor.</param>
    /// <exception cref="ArgumentException">The condition is true.</exception>
    public static void ThrowIfArgumentInvalid([DoesNotReturnIf(true)] bool condition, [CallerArgumentExpression(nameof(condition))] string? paramName = null, string? message = null)
    {
        if (condition)
            throw new ArgumentException(message, paramName);
    }

    /// <summary>Throws when the value is less than the minimum or greater than the maximum.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="minimum">The lower bound.</param>
    /// <param name="maximum">The upper bound.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the guard-specific default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Unordered values do not satisfy either comparison; use ThrowIfNotInRange to reject them.</remarks>
    public static void ThrowIfOutsideBounds<TNumber>(TNumber number, TNumber minimum, TNumber maximum, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (NumericUtils.LessThan(number, minimum) || NumericUtils.GreaterThan(number, maximum))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be between {minimum} and {maximum}.");
    }

    private static bool IsInvalidProbability<T>(T value) where T : IFloatingPoint<T>
        => !T.IsFinite(value) || NumericUtils.LessThan(value, T.Zero) || NumericUtils.GreaterThan(value, T.One);

    private static bool IsInvalidOpenProbability<T>(T value) where T : IFloatingPoint<T>
        => !T.IsFinite(value) || NumericUtils.LessThanOrEqual(value, T.Zero) || NumericUtils.GreaterThanOrEqual(value, T.One);
}
