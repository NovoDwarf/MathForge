using MathForge.Numerics.Exceptions;
using MathForge.LinearAlgebra.Matrices;
using MathForge.LinearAlgebra.Quaternions;
using MathForge.LinearAlgebra.Vectors;

namespace MathForge.LinearAlgebra.Transforms;

/// <summary>Scale, right-handed rotation, then translation.</summary>
/// <remarks>Use Identity for a neutral transform. The default struct has zero scale and zero quaternion.</remarks>
public struct Transform3D
{
	/// <summary>Gets or sets the world position of the local origin.</summary>
	public Float3 Position { get; set; }
	
	/// <summary>Gets or sets the rotation applied to local coordinates.</summary>
	public Quaternion Rotation { get; set; }
	
	/// <summary>Gets or sets the component-wise scale applied before rotation.</summary>
	public Float3 Scale { get; set; }

	/// <summary>Returns the identity element that leaves its operand unchanged.</summary>
	public static Transform3D Identity => new() { Scale = Float3.One, Rotation = Quaternion.Identity };

	/// <summary>Maps a local position into world coordinates, including translation.</summary>
	public Float3 TransformPoint(Float3 point) => TransformDirection(point) + Position;

	/// <summary>Applies the linear part of the transform without translating the direction.</summary>
	public Float3 TransformDirection(Float3 vector) => Rotation.Rotate(vector * Scale);

	/// <summary>Maps a world position back to local coordinates by reversing the transform.</summary>
	public Float3 InverseTransformPoint(Float3 point) => InverseTransformDirection(point - Position);

	/// <summary>Reverses the linear transform without applying translation.</summary>
	public Float3 InverseTransformDirection(Float3 vector)
	{
		MathGuard.ThrowIfZero(Scale.X, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires non-zero scale.");
		MathGuard.ThrowIfNotFinite(Scale.X, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires finite scale.");

		MathGuard.ThrowIfZero(Scale.Y, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires non-zero scale.");
		MathGuard.ThrowIfNotFinite(Scale.Y, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires finite scale.");
		
		MathGuard.ThrowIfZero(Scale.Z, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires non-zero scale.");
		MathGuard.ThrowIfNotFinite(Scale.Z, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires finite scale.");
		
		return Rotation.Conjugated.Rotate(vector) / Scale;
	}

	/// <summary>Homogeneous matrix acting on column vectors ((x, y, z, 1) for points, (x, y, z, 0) for directions).</summary>
	public Matrix4x4<float> ToMatrix()
	{
		var r = Rotation.ToRotationMatrix();
		
		return new(
			r.M11 * Scale.X, r.M12 * Scale.Y, r.M13 * Scale.Z, Position.X,
			r.M21 * Scale.X, r.M22 * Scale.Y, r.M23 * Scale.Z, Position.Y,
			r.M31 * Scale.X, r.M32 * Scale.Y, r.M33 * Scale.Z, Position.Z,
			0, 0, 0, 1);
	}
}
