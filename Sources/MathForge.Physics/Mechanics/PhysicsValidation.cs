using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics.Exceptions;
using MathForge.Physics.Quantities;

namespace MathForge.Physics.Mechanics;

internal static class PhysicsValidation
{
    public static void RequireFinite(Double3 value, string parameterName)
    {
        MathGuard.ThrowIfNotFinite(value.X, MathGuardExceptionKind.OutOfRange, parameterName, "All vector components must be finite.");
        MathGuard.ThrowIfNotFinite(value.Y, MathGuardExceptionKind.OutOfRange, parameterName, "All vector components must be finite.");
        MathGuard.ThrowIfNotFinite(value.Z, MathGuardExceptionKind.OutOfRange, parameterName, "All vector components must be finite.");
    }

    public static void RequireFinite(double value, string parameterName)
    {
        MathGuard.ThrowIfNotFinite(value, parameterName, "Value must be finite.");
    }

    public static void RequireNonNegative(double value, string parameterName)
    {
        RequireFinite(value, parameterName);
        MathGuard.ThrowIfNegative(value, parameterName);
    }

    public static void ValidateEvaluation(Mass mass, double time)
    {
        RequirePositive(mass.Kilograms, nameof(mass));
        RequireFinite(time, nameof(time));
    }

    public static void RequirePositive(double value, string parameterName)
    {
        RequireFinite(value, parameterName);
        MathGuard.ThrowIfNegativeOrZero(value, parameterName);
    }

    public static Double3 RequireFiniteResult(Double3 value)
    {
        MathGuard.ThrowIfNotFinite(value.X, MathGuardExceptionKind.Arithmetic, null, "The physical calculation produced a non-finite result.");
        MathGuard.ThrowIfNotFinite(value.Y, MathGuardExceptionKind.Arithmetic, null, "The physical calculation produced a non-finite result.");
        MathGuard.ThrowIfNotFinite(value.Z, MathGuardExceptionKind.Arithmetic, null, "The physical calculation produced a non-finite result.");
        
        return value;
    }

}
