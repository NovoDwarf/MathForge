using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.Interpolation.Easing;

/// <summary>Interpolates with a quintic curve whose first two derivatives vanish at both endpoints.</summary>
public static class Smootherstep
{
	/// <summary>Interpolates with a quintic curve whose first two derivatives vanish at both endpoints.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[Pure]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T Calculate<T>(T t) where T : IFloatingPointIeee754<T> 
		=> t * t * t * (t * (t * Numbers<T>.Six - Numbers<T>.Fifteen) + Numbers<T>.Ten);
}