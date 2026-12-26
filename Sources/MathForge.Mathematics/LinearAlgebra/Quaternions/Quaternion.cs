using MathForge.LinearAlgebra.Matrices;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics.Exceptions;

namespace MathForge.LinearAlgebra.Quaternions;

/// <summary>A quaternion with scalar component W. Rotation uses right-handed column vectors.</summary>
public readonly partial record struct Quaternion(float X, float Y, float Z, float W)
{
	/// <summary>Returns the identity element that leaves its operand unchanged.</summary>
	public static Quaternion Identity => new(0f, 0f, 0f, 1f);

	private double NormSquared => (double)X * X + (double)Y * Y + (double)Z * Z + (double)W * W;

	/// <summary>Gets the sum of the squared components.</summary>
	public float LengthSquared => (float)NormSquared;

	/// <summary>Gets the Euclidean norm of the four quaternion components.</summary>
	public float Length => (float)Math.Sqrt(NormSquared);

	/// <summary>Returns the quaternion with the vector part negated and the scalar part unchanged.</summary>
	public Quaternion Conjugated => new(-X, -Y, -Z, W);

	/// <summary>Returns a unit quaternion; throws for a zero or non-finite quaternion.</summary>
	public Quaternion Normalized
	{
		get
		{
			var length = Math.Sqrt(NormSquared);
			
			MathGuard.ThrowIfZero(length, MathGuardExceptionKind.InvalidOperation, null, "A rotation requires a non-zero quaternion.");
			MathGuard.ThrowIfNotFinite(length, MathGuardExceptionKind.InvalidOperation, null, "A rotation requires a finite quaternion.");

			return new Quaternion((float)(X / length), (float)(Y / length), (float)(Z / length), (float)(W / length));
		}
	}

	/// <summary>Returns the multiplicative inverse (not just the conjugate for non-unit quaternions).</summary>
	public Quaternion Inverse()
	{
		var squared = NormSquared;
		
		MathGuard.ThrowIfZero(squared, MathGuardExceptionKind.InvalidOperation, null, "A rotation requires a non-zero quaternion.");
		MathGuard.ThrowIfNotFinite(squared, MathGuardExceptionKind.InvalidOperation, null, "A rotation requires a finite quaternion.");
	
		var result = new Quaternion((float)(-X / squared), (float)(-Y / squared), (float)(-Z / squared), (float)(W / squared));
		
		MathGuard.ThrowIfNotFinite(result.X, MathGuardExceptionKind.Arithmetic, null, "The inverse exceeds the float range.");
		MathGuard.ThrowIfNotFinite(result.Y, MathGuardExceptionKind.Arithmetic, null, "The inverse exceeds the float range.");
		MathGuard.ThrowIfNotFinite(result.Z, MathGuardExceptionKind.Arithmetic, null, "The inverse exceeds the float range.");
		MathGuard.ThrowIfNotFinite(result.W, MathGuardExceptionKind.Arithmetic, null, "The inverse exceeds the float range.");
		
		return result;
	}

	/// <summary>Creates a rotation about a nonzero finite axis, with angle in radians.</summary>
	public static Quaternion FromAxisAngle(Float3 axis, float angle)
	{
		MathGuard.ThrowIfNotFinite(angle);
		MathGuard.ThrowIfFalse(Float3.TryNormalize(axis, out var unit), MathGuardExceptionKind.Argument, nameof(axis), "The axis must be finite and nonzero.");
		
		var (sin, cos) = MathF.SinCos(angle * 0.5f);
		return new Quaternion(unit.X * sin, unit.Y * sin, unit.Z * sin, cos);
	}

	/// <summary>Hamilton product; left * right applies the right rotation first.</summary>
	public static Quaternion operator *(Quaternion left, Quaternion right) => new(
		(float)((double)left.W * right.X + (double)left.X * right.W + (double)left.Y * right.Z - (double)left.Z * right.Y),
		(float)((double)left.W * right.Y - (double)left.X * right.Z + (double)left.Y * right.W + (double)left.Z * right.X),
		(float)((double)left.W * right.Z + (double)left.X * right.Y - (double)left.Y * right.X + (double)left.Z * right.W),
		(float)((double)left.W * right.W - (double)left.X * right.X - (double)left.Y * right.Y - (double)left.Z * right.Z));

	/// <summary>Rotates a vector without scaling it, including for non-unit quaternions.</summary>
	public Float3 Rotate(Float3 vector)
	{
		var result = ToRotationMatrix() * new Vector3<float>(vector.X, vector.Y, vector.Z);
		return new Float3(result.X, result.Y, result.Z);
	}

	/// <summary>Returns the equivalent rotation matrix, with vectors multiplied on the right.</summary>
	public Matrix3x3<float> ToRotationMatrix()
	{
		var squared = NormSquared;
		
		MathGuard.ThrowIfZero(squared, MathGuardExceptionKind.InvalidOperation, null, "A rotation requires a non-zero quaternion.");
		MathGuard.ThrowIfNotFinite(squared, MathGuardExceptionKind.InvalidOperation, null, "A rotation requires a finite quaternion.");
		
		var factor = 2 / squared;
		
		var xx = factor * X * X;
		var yy = factor * Y * Y;
		var zz = factor * Z * Z;
		
		var xy = factor * X * Y;
		var xz = factor * X * Z;
		var yz = factor * Y * Z;
		
		var wx = factor * W * X;
		var wy = factor * W * Y;
		var wz = factor * W * Z;

		return new Matrix3x3<float>(
			(float)(1 - yy - zz), (float)(xy - wz), (float)(xz + wy),
			(float)(xy + wz), (float)(1 - xx - zz), (float)(yz - wx),
			(float)(xz - wy), (float)(yz + wx), (float)(1 - xx - yy));
	}
}
