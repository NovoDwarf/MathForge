using MathForge.LinearAlgebra.Matrices;
using MathForge.LinearAlgebra.Quaternions;
using MathForge.LinearAlgebra.Vectors;

namespace MathForge.LinearAlgebra.Transforms;

/// <summary>Scale, right-handed rotation, then translation.</summary>
/// <remarks>Use Identity for a neutral transform. The default struct has zero scale and zero quaternion.</remarks>
public struct Transform3D
{
	public Float3 Position { get; set; }
	
	public Quaternion Rotation { get; set; }
	
	public Float3 Scale { get; set; }

	public static Transform3D Identity => new() { Scale = Float3.One, Rotation = Quaternion.Identity };

	public Float3 TransformPoint(Float3 point) => TransformDirection(point) + Position;

	public Float3 TransformDirection(Float3 vector) => Rotation.Rotate(vector * Scale);

	public Float3 InverseTransformPoint(Float3 point) => InverseTransformDirection(point - Position);

	public Float3 InverseTransformDirection(Float3 vector)
	{
		if (Scale.X == 0f)
			throw new InvalidOperationException("Inverse transformation requires non-zero scale.");
		if (!float.IsFinite(Scale.X))
			throw new InvalidOperationException("Inverse transformation requires finite scale.");

		if (Scale.Y == 0f)
			throw new InvalidOperationException("Inverse transformation requires non-zero scale.");
		if (!float.IsFinite(Scale.Y))
			throw new InvalidOperationException("Inverse transformation requires finite scale.");
		
		if (Scale.Z == 0f)
			throw new InvalidOperationException("Inverse transformation requires non-zero scale.");
		if (!float.IsFinite(Scale.Z))
			throw new InvalidOperationException("Inverse transformation requires finite scale.");
		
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
