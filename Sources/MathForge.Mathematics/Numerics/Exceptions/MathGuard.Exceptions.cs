using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using MathForge.Intervals;

namespace MathForge.Numerics.Exceptions;

public static partial class MathGuard
{
    /// <summary>Throws when the value is NaN or infinite.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotFinite<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumberBase<TNumber>
        => ThrowExceptionIf(!TNumber.IsFinite(number), exceptionKind, paramName, message);

    /// <summary>Throws when the value is NaN.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfIsNaN<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumberBase<TNumber>
        => ThrowExceptionIf(TNumber.IsNaN(number), exceptionKind, paramName, message);

    /// <summary>Throws when the value is positive or negative infinity.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfIsInfinity<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumberBase<TNumber>
        => ThrowExceptionIf(TNumber.IsInfinity(number), exceptionKind, paramName, message);

    /// <summary>Throws when the value equals zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfZero<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumberBase<TNumber>
        => ThrowExceptionIf(NumericUtils.AreEqual(number, TNumber.Zero), exceptionKind, paramName, message);

    /// <summary>Throws when the value does not equal zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotZero<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumberBase<TNumber>
        => ThrowExceptionIf(!NumericUtils.AreEqual(number, TNumber.Zero), exceptionKind, paramName, message);

    /// <summary>Throws when the value is less than zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNegative<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.LessThan(number, TNumber.Zero), exceptionKind, paramName, message);

    /// <summary>Throws when the value is less than or equal to zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNegativeOrZero<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.LessThanOrEqual(number, TNumber.Zero), exceptionKind, paramName, message);

    /// <summary>Throws when the value is greater than zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfPositive<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.GreaterThan(number, TNumber.Zero), exceptionKind, paramName, message);

    /// <summary>Throws when the value is greater than or equal to zero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfPositiveOrZero<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.GreaterThanOrEqual(number, TNumber.Zero), exceptionKind, paramName, message);

    /// <summary>Throws when the value is less than the specified bound.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfLessThan<TNumber>(TNumber number, TNumber other, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.LessThan(number, other), exceptionKind, paramName, message);

    /// <summary>Throws when the value is less than or equal to the specified bound.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfLessThanOrEqual<TNumber>(TNumber number, TNumber other, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.LessThanOrEqual(number, other), exceptionKind, paramName, message);

    /// <summary>Throws when the value is greater than the specified bound.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfGreaterThan<TNumber>(TNumber number, TNumber other, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.GreaterThan(number, other), exceptionKind, paramName, message);

    /// <summary>Throws when the value is greater than or equal to the specified bound.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Uses the numeric type comparison operators; does not reject NaN on its own. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfGreaterThanOrEqual<TNumber>(TNumber number, TNumber other, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.GreaterThanOrEqual(number, other), exceptionKind, paramName, message);

    /// <summary>Throws when the value equals the specified comparison value.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfEquals<TNumber>(TNumber number, TNumber other,
       MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.AreEqual(number, other), exceptionKind, paramName, message);

    /// <summary>Throws when the value does not equal the specified comparison value.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="other">The numeric comparison value.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotEquals<TNumber>(TNumber number, TNumber other, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(!NumericUtils.AreEqual(number, other), exceptionKind, paramName, message);

    /// <summary>Throws unless the value is a finite probability in the closed interval [0, 1].</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotProbability<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : IFloatingPoint<TNumber>
        => ThrowExceptionIf(!TNumber.IsFinite(number) || NumericUtils.LessThan(number, TNumber.Zero) || NumericUtils.GreaterThan(number, TNumber.One), exceptionKind, paramName, message);

    /// <summary>Throws unless the value is a finite probability in the open interval (0, 1).</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotOpenProbability<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : IFloatingPoint<TNumber>
        => ThrowExceptionIf(!TNumber.IsFinite(number) || NumericUtils.LessThanOrEqual(number, TNumber.Zero) || NumericUtils.GreaterThanOrEqual(number, TNumber.One), exceptionKind, paramName, message);

    /// <summary>Throws when the value is not a positive power of two.</summary>
    /// <typeparam name="TNumber">The binary integer type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotPowerOfTwo<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : IBinaryInteger<TNumber>
        => ThrowExceptionIf(!TNumber.IsPow2(number), exceptionKind, paramName, message);

    /// <summary>Throws when the integer is even.</summary>
    /// <typeparam name="TNumber">The binary integer type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfEven<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : IBinaryInteger<TNumber>
        => ThrowExceptionIf(TNumber.IsEvenInteger(number), exceptionKind, paramName, message);

    /// <summary>Throws when the integer is odd.</summary>
    /// <typeparam name="TNumber">The binary integer type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfOdd<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : IBinaryInteger<TNumber>
        => ThrowExceptionIf(TNumber.IsOddInteger(number), exceptionKind, paramName, message);

    /// <summary>Throws when the value is not a finite whole number.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotInteger<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumberBase<TNumber>
        => ThrowExceptionIf(!TNumber.IsInteger(number), exceptionKind, paramName, message);

    /// <summary>Throws unless the value is finite and strictly positive.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotPositiveFinite<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(!TNumber.IsFinite(number) || NumericUtils.LessThanOrEqual(number, TNumber.Zero), exceptionKind, paramName, message);

    /// <summary>Throws unless the value is finite and nonnegative.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotNonNegativeFinite<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(!TNumber.IsFinite(number) || NumericUtils.LessThan(number, TNumber.Zero), exceptionKind, paramName, message);

    /// <summary>Throws unless the value is finite and nonzero.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotNonZeroFinite<TNumber>(TNumber number, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(!TNumber.IsFinite(number) || TNumber.IsZero(number), exceptionKind, paramName, message);

    /// <summary>Throws when the value is outside the specified interval, respecting its endpoints.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="interval">The interval against which the value is checked.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotInRange<TNumber>(TNumber number, Interval<TNumber> interval, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(!interval.Contains(number), exceptionKind, paramName, message);

    /// <summary>Throws when the value is inside the specified interval, respecting its endpoints.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="interval">The interval against which the value is checked.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfInRange<TNumber>(TNumber number, Interval<TNumber> interval, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(interval.Contains(number), exceptionKind, paramName, message);

    /// <summary>Throws unless the value belongs to the closed interval [minimum, maximum], rejecting unordered values and inverted bounds.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="minimum">The lower bound.</param>
    /// <param name="maximum">The upper bound.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfNotInRange<TNumber>(TNumber number, TNumber minimum, TNumber maximum, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(!(NumericUtils.GreaterThanOrEqual(number, minimum) && NumericUtils.LessThanOrEqual(number, maximum)), exceptionKind, paramName, message);

    /// <summary>Throws when the value is less than the minimum or greater than the maximum.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="number">The numeric argument to validate.</param>
    /// <param name="minimum">The lower bound.</param>
    /// <param name="maximum">The upper bound.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Unordered values do not satisfy either comparison; use ThrowIfNotInRange to reject them. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfOutsideBounds<TNumber>(TNumber number, TNumber minimum, TNumber maximum, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowExceptionIf(NumericUtils.LessThan(number, minimum) || NumericUtils.GreaterThan(number, maximum), exceptionKind, paramName, message);

    /// <summary>Throws when the Boolean value is true.</summary>
    /// <param name="value">The Boolean argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfTrue(bool value, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        => ThrowExceptionIf(value, exceptionKind, paramName, message);

    /// <summary>Throws when the Boolean value is false.</summary>
    /// <param name="value">The Boolean argument to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfFalse(bool value, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        => ThrowExceptionIf(!value, exceptionKind, paramName, message);

    /// <summary>Throws when a compound numeric range condition is violated.</summary>
    /// <param name="condition">A condition that indicates an invalid argument when true.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfOutOfRange([DoesNotReturnIf(true)] bool condition, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        => ThrowExceptionIf(condition, exceptionKind, paramName, message);
    
    private static void ThrowExceptionIf([DoesNotReturnIf(true)] bool condition, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
    {
        if (!condition)
            return;

        throw exceptionKind switch
        {
            MathGuardExceptionKind.Argument => new ArgumentException(message, paramName),
            MathGuardExceptionKind.OutOfRange => new ArgumentOutOfRangeException(paramName, message),
            MathGuardExceptionKind.OutOfRangeDefault => new ArgumentOutOfRangeException(paramName),
            MathGuardExceptionKind.Arithmetic => message is null ? new ArithmeticException() : new ArithmeticException(message),
            MathGuardExceptionKind.Overflow => message is null ? new OverflowException() : new OverflowException(message),
            MathGuardExceptionKind.InvalidOperation => message is null ? new InvalidOperationException() : new InvalidOperationException(message),
            MathGuardExceptionKind.DivideByZero => message is null ? new DivideByZeroException() : new DivideByZeroException(message),
            _ => new ArgumentOutOfRangeException(nameof(exceptionKind), exceptionKind, "Unknown exception kind.")
        };
    }
}
