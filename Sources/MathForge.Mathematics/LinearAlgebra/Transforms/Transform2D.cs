using MathForge.Numerics.Exceptions;
using MathForge.LinearAlgebra.Matrices;
using MathForge.LinearAlgebra.Vectors;

namespace MathForge.LinearAlgebra.Transforms;

/// <summary>Scale, counterclockwise rotation in radians, then translation.</summary>
/// <remarks>Use Identity for a neutral transform. The default struct has zero scale.</remarks>
public struct Transform2D
{
	/// <summary>Gets or sets the world position of the local origin.</summary>
	public Float2 Position { get; set; }
	
	/// <summary>Gets or sets the rotation applied to local coordinates.</summary>
	public float Rotation { get; set; }
	
	/// <summary>Gets or sets the component-wise scale applied before rotation.</summary>
	public Float2 Scale { get; set; }

	/// <summary>Returns the identity element that leaves its operand unchanged.</summary>
	public static Transform2D Identity => new() { Scale = Float2.One };

	/// <summary>Maps a local position into world coordinates, including translation.</summary>
	public Float2 TransformPoint(Float2 point) => TransformDirection(point) + Position;

	/// <summary>Applies the linear part of the transform without translating the direction.</summary>
	public Float2 TransformDirection(Float2 vector)
	{
		var (sin, cos) = Math.SinCos(Rotation);
		
		var x = (double)vector.X * Scale.X;
		var y = (double)vector.Y * Scale.Y;
		
		return new Float2((float)(cos * x - sin * y), (float)(sin * x + cos * y));
	}

	/// <summary>Maps a world position back to local coordinates by reversing the transform.</summary>
	public Float2 InverseTransformPoint(Float2 point) 
		=> InverseTransformDirection(point - Position);

	/// <summary>Reverses the linear transform without applying translation.</summary>
	public Float2 InverseTransformDirection(Float2 vector)
	{
		MathGuard.ThrowIfZero(Scale.X, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires non-zero scale.");
		MathGuard.ThrowIfNotFinite(Scale.X, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires finite scale.");

		MathGuard.ThrowIfZero(Scale.Y, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires non-zero scale.");
		MathGuard.ThrowIfNotFinite(Scale.Y, MathGuardExceptionKind.InvalidOperation, null, "Inverse transformation requires finite scale.");
		
		var (sin, cos) = Math.SinCos(Rotation);
		
		return new Float2(
			(float)((cos * vector.X + sin * vector.Y) / Scale.X),
			(float)((-sin * vector.X + cos * vector.Y) / Scale.Y));
	}

	/// <summary>Homogeneous matrix acting on column vectors (x, y, 1 for points; x, y, 0 for directions).</summary>
	public Matrix3x3<float> ToMatrix()
	{
		var (sin, cos) = Math.SinCos(Rotation);
		
		return new Matrix3x3<float>(
			(float)(cos * Scale.X), (float)(-sin * Scale.Y), Position.X,
			(float)(sin * Scale.X), (float)(cos * Scale.Y), Position.Y,
			0, 0, 1);
	}
}
