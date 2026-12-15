using System.Numerics;

namespace MathForge.Numerical.Functions.Special.Zeta;

/// <summary>
/// Provides special values of the Riemann zeta function.
/// </summary>
public static class Zetas<T>
	where T : IFloatingPoint<T>
{
	/// <summary>Gets the value of zeta(2).</summary>
	public static readonly T Two = T.CreateChecked(1.64493406684822643647);

	/// <summary>Gets the value of zeta(3), also known as Apéry's constant.</summary>
	public static readonly T Three = T.CreateChecked(1.20205690315959428540);

	/// <summary>Gets the value of zeta(4).</summary>
	public static readonly T Four = T.CreateChecked(1.08232323371113819152);

	/// <summary>Gets the value of zeta(5).</summary>
	public static readonly T Five = T.CreateChecked(1.03692775514336992633);

	/// <summary>Gets the value of zeta(6).</summary>
	public static readonly T Six = T.CreateChecked(1.01734306198444913971);
}