using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Intervals;

namespace MathForge.Numerics.Exceptions;

public static partial class MathGuard
{
    /// <summary>Throws for the first element matching the invalid-value predicate.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="isInvalid">A predicate that returns true for an invalid element.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">The error message passed to the exception constructor.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection or predicate is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The sequence is consumed immediately and at most once. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAny<T>(IEnumerable<T> values, Predicate<T> isInvalid, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        ThrowIfNull(values, paramName);
        ThrowIfNull(isInvalid);

        foreach (var value in values)
        {
            if (isInvalid(value))
                throw new ArgumentOutOfRangeException(paramName, value, message);
        }
    }

    /// <summary>Throws for the first element matching the invalid-value predicate.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="isInvalid">A predicate that returns true for an invalid element.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">The error message passed to the exception constructor.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The predicate is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAny<T>(ReadOnlySpan<T> values, Predicate<T> isInvalid, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        ThrowIfNull(isInvalid);

        foreach (var value in values)
        {
            if (isInvalid(value))
                throw new ArgumentOutOfRangeException(paramName, value, message);
        }
    }

    /// <summary>Throws for the first element matching the invalid-value predicate.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="isInvalid">A predicate that returns true for an invalid element.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">The error message passed to the exception constructor.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection or predicate is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAny<T>(T[] values, Predicate<T> isInvalid, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        ThrowIfNull(values, paramName);
        ThrowIfAny((ReadOnlySpan<T>)values, isInvalid, paramName, message);
    }

    /// <summary>Throws for the first NaN or infinite element.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The sequence is consumed immediately and at most once. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotFinite<TNumber>(IEnumerable<TNumber> values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value should be a finite.")
        where TNumber : INumberBase<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value), paramName, message);

    /// <summary>Throws for the first NaN or infinite element.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotFinite<TNumber>(ReadOnlySpan<TNumber> values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value should be a finite.")
        where TNumber : INumberBase<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value), paramName, message);

    /// <summary>Throws for the first NaN or infinite element.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotFinite<TNumber>(TNumber[] values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value should be a finite.")
        where TNumber : INumberBase<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value), paramName, message);

    /// <summary>Throws for the first element that is not finite and strictly positive.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The sequence is consumed immediately and at most once. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotPositiveFinite<TNumber>(IEnumerable<TNumber> values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value must be finite and positive.")
        where TNumber : INumber<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThanOrEqual(value, TNumber.Zero), paramName, message);

    /// <summary>Throws for the first element that is not finite and strictly positive.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotPositiveFinite<TNumber>(ReadOnlySpan<TNumber> values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value must be finite and positive.")
        where TNumber : INumber<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThanOrEqual(value, TNumber.Zero), paramName, message);

    /// <summary>Throws for the first element that is not finite and strictly positive.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotPositiveFinite<TNumber>(TNumber[] values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value must be finite and positive.")
        where TNumber : INumber<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThanOrEqual(value, TNumber.Zero), paramName, message);

    /// <summary>Throws for the first element that is not finite and nonnegative.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The sequence is consumed immediately and at most once. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotNonNegativeFinite<TNumber>(IEnumerable<TNumber> values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value must be finite and nonnegative.")
        where TNumber : INumber<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThan(value, TNumber.Zero), paramName, message);

    /// <summary>Throws for the first element that is not finite and nonnegative.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotNonNegativeFinite<TNumber>(ReadOnlySpan<TNumber> values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value must be finite and nonnegative.")
        where TNumber : INumber<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThan(value, TNumber.Zero), paramName, message);

    /// <summary>Throws for the first element that is not finite and nonnegative.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotNonNegativeFinite<TNumber>(TNumber[] values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value must be finite and nonnegative.")
        where TNumber : INumber<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThan(value, TNumber.Zero), paramName, message);

    /// <summary>Throws for the first element outside the specified interval, respecting its endpoints.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="interval">The interval against which the value is checked.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The sequence is consumed immediately and at most once. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotInRange<TNumber>(IEnumerable<TNumber> values, Interval<TNumber> interval, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value must belong to the specified interval.")
        where TNumber : INumber<TNumber>
    {
        ThrowIfNull(values, paramName);
      
        foreach (var value in values)
            ThrowIfNotInRange(value, interval, paramName, message);
    }

    /// <summary>Throws for the first element outside the specified interval, respecting its endpoints.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="interval">The interval against which the value is checked.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotInRange<TNumber>(ReadOnlySpan<TNumber> values, Interval<TNumber> interval, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value must belong to the specified interval.")
        where TNumber : INumber<TNumber>
    {
        foreach (var value in values)
            ThrowIfNotInRange(value, interval, paramName, message);
    }

    /// <summary>Throws for the first element outside the specified interval, respecting its endpoints.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="interval">The interval against which the value is checked.</param>
    /// <param name="paramName">The argument name to report; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">The guard condition is satisfied.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The first invalid element is attached to the exception as its actual value.</remarks>
    public static void ThrowIfAnyNotInRange<TNumber>(TNumber[] values, Interval<TNumber> interval, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Value must belong to the specified interval.")
        where TNumber : INumber<TNumber>
    {
        ThrowIfNull(values, paramName);
        
        ThrowIfAnyNotInRange((ReadOnlySpan<TNumber>)values, interval, paramName, message);
    }

    /// <summary>Throws for the first NaN or infinite element.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The actual value is not attached to the exception. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfAnyNotFinite<TNumber>(ReadOnlySpan<TNumber> values, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumberBase<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value), exceptionKind, paramName, message);

    /// <summary>Throws for the first element that is not finite and strictly positive.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The actual value is not attached to the exception. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfAnyNotPositiveFinite<TNumber>(ReadOnlySpan<TNumber> values, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThanOrEqual(value, TNumber.Zero), exceptionKind, paramName, message);

    /// <summary>Throws for the first element that is not finite and nonnegative.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection of values to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use if validation fails.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The message to pass unchanged to the exception constructor; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid element. The actual value is not attached to the exception. Validation uses the exact requested constructor without an actual value; the exception kind is inspected only on failure.</remarks>
    public static void ThrowIfAnyNotNonNegativeFinite<TNumber>(ReadOnlySpan<TNumber> values, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThan(value, TNumber.Zero), exceptionKind, paramName, message);

    private static void ThrowIfAny<T>(ReadOnlySpan<T> values, Predicate<T> isInvalid, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
    {
        foreach (var value in values)
            ThrowExceptionIf(isInvalid(value), exceptionKind, paramName, message);
    }

    /// <summary>Throws for the first element outside the finite closed unit interval [0, 1].</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">An invalid probability is found.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid value, which is attached to the exception. The sequence is consumed immediately and at most once.</remarks>
    public static void ThrowIfAnyNotProbability<TNumber>(IEnumerable<TNumber> values,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Every probability must be finite and between zero and one, inclusive.")
        where TNumber : IFloatingPoint<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThan(value, TNumber.Zero) || NumericUtils.GreaterThan(value, TNumber.One), paramName, message);

    /// <summary>Throws for the first element outside the finite closed unit interval [0, 1].</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">An invalid probability is found.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid value, which is attached to the exception.</remarks>
    public static void ThrowIfAnyNotProbability<TNumber>(ReadOnlySpan<TNumber> values,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Every probability must be finite and between zero and one, inclusive.")
        where TNumber : IFloatingPoint<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThan(value, TNumber.Zero) || NumericUtils.GreaterThan(value, TNumber.One), paramName, message);

    /// <summary>Throws for the first element outside the finite closed unit interval [0, 1].</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">An invalid probability is found.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid value, which is attached to the exception.</remarks>
    public static void ThrowIfAnyNotProbability<TNumber>(TNumber[] values,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Every probability must be finite and between zero and one, inclusive.")
        where TNumber : IFloatingPoint<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThan(value, TNumber.Zero) || NumericUtils.GreaterThan(value, TNumber.One), paramName, message);

    /// <summary>Throws for the first element outside the finite closed unit interval [0, 1].</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="values">The span to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use upon failure.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The error message passed unchanged; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">An invalid probability is found and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An invalid probability is found and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    public static void ThrowIfAnyNotProbability<TNumber>(ReadOnlySpan<TNumber> values,
        MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : IFloatingPoint<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThan(value, TNumber.Zero) || NumericUtils.GreaterThan(value, TNumber.One), exceptionKind, paramName, message);

    /// <summary>Throws for the first element outside the finite open unit interval (0, 1).</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">An invalid probability is found.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid value, which is attached to the exception. The sequence is consumed immediately and at most once.</remarks>
    public static void ThrowIfAnyNotOpenProbability<TNumber>(IEnumerable<TNumber> values,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Every probability must be finite and strictly between zero and one.")
        where TNumber : IFloatingPoint<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThanOrEqual(value, TNumber.Zero) || NumericUtils.GreaterThanOrEqual(value, TNumber.One), paramName, message);

    /// <summary>Throws for the first element outside the finite open unit interval (0, 1).</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">An invalid probability is found.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid value, which is attached to the exception.</remarks>
    public static void ThrowIfAnyNotOpenProbability<TNumber>(ReadOnlySpan<TNumber> values,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Every probability must be finite and strictly between zero and one.")
        where TNumber : IFloatingPoint<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThanOrEqual(value, TNumber.Zero) || NumericUtils.GreaterThanOrEqual(value, TNumber.One), paramName, message);

    /// <summary>Throws for the first element outside the finite open unit interval (0, 1).</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; omitting it uses the declared default.</param>
    /// <exception cref="ArgumentOutOfRangeException">An invalid probability is found.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid value, which is attached to the exception.</remarks>
    public static void ThrowIfAnyNotOpenProbability<TNumber>(TNumber[] values,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = "Every probability must be finite and strictly between zero and one.")
        where TNumber : IFloatingPoint<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThanOrEqual(value, TNumber.Zero) || NumericUtils.GreaterThanOrEqual(value, TNumber.One), paramName, message);

    /// <summary>Throws for the first element outside the finite open unit interval (0, 1).</summary>
    /// <typeparam name="TNumber">The floating-point numeric type.</typeparam>
    /// <param name="values">The span to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use upon failure.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The error message passed unchanged; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">An invalid probability is found and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An invalid probability is found and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    public static void ThrowIfAnyNotOpenProbability<TNumber>(ReadOnlySpan<TNumber> values,
        MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : IFloatingPoint<TNumber>
        => ThrowIfAny(values, static value => !TNumber.IsFinite(value) || NumericUtils.LessThanOrEqual(value, TNumber.Zero) || NumericUtils.GreaterThanOrEqual(value, TNumber.One), exceptionKind, paramName, message);

    /// <summary>Throws for the first value outside the closed interval, including unordered values.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="minimum">The inclusive lower bound.</param>
    /// <param name="maximum">The inclusive upper bound.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentOutOfRangeException">An out-of-range value is found.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid value. The sequence is consumed immediately and at most once.</remarks>
    public static void ThrowIfAnyNotInRange<TNumber>(IEnumerable<TNumber> values, TNumber minimum, TNumber maximum,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        ThrowIfNull(values, paramName);
        foreach (var value in values)
            ThrowIfNotInRange(value, minimum, maximum, paramName, message);
    }

    /// <summary>Throws for the first value outside the closed interval, including unordered values.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="minimum">The inclusive lower bound.</param>
    /// <param name="maximum">The inclusive upper bound.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentOutOfRangeException">An out-of-range value is found.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid value.</remarks>
    public static void ThrowIfAnyNotInRange<TNumber>(ReadOnlySpan<TNumber> values, TNumber minimum, TNumber maximum,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        foreach (var value in values)
            ThrowIfNotInRange(value, minimum, maximum, paramName, message);
    }

    /// <summary>Throws for the first value outside the closed interval, including unordered values.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="minimum">The inclusive lower bound.</param>
    /// <param name="maximum">The inclusive upper bound.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentOutOfRangeException">An out-of-range value is found.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Empty collections pass. Validation stops at the first invalid value.</remarks>
    public static void ThrowIfAnyNotInRange<TNumber>(TNumber[] values, TNumber minimum, TNumber maximum,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        ThrowIfNull(values, paramName);
        ThrowIfAnyNotInRange((ReadOnlySpan<TNumber>)values, minimum, maximum, paramName, message);
    }

    /// <summary>Throws for the first value outside the closed interval, including unordered values.</summary>
    /// <typeparam name="TNumber">The numeric type.</typeparam>
    /// <param name="values">The span to validate.</param>
    /// <param name="minimum">The inclusive lower bound.</param>
    /// <param name="maximum">The inclusive upper bound.</param>
    /// <param name="exceptionKind">The exact exception constructor to use upon failure.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The error message passed unchanged; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">An out-of-range value is found and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An out-of-range value is found and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    public static void ThrowIfAnyNotInRange<TNumber>(ReadOnlySpan<TNumber> values, TNumber minimum, TNumber maximum,
        MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TNumber : INumber<TNumber>
    {
        foreach (var value in values)
            ThrowIfNotInRange(value, minimum, maximum, exceptionKind, paramName, message);
    }
}
