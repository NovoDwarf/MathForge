namespace MathForge.Geometry.Angles;

/// <summary>Stores an angular displacement in radians.</summary>
/// <param name="Radians">Angular displacement in radians.</param>
public readonly record struct Angle(double Radians)
{
	/// <summary>Gets the equivalent angle in degrees.</summary>
	public double Degrees => Radians * (180.0 / Math.PI);

	/// <summary>Creates an angle from a radian measure.</summary>
	[Pure]
	public static Angle FromRadians(double radians) 
		=> new(radians);

	/// <summary>Converts degrees to radians and constructs the angle.</summary>
	[Pure]
	public static Angle FromDegrees(double degrees) 
		=> new(degrees * (Math.PI / 180.0));
}
