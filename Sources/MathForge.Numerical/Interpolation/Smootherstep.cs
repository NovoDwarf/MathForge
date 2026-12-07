using System.Numerics;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.Interpolation;

public static class Smootherstep
{
	[Pure]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T Calculate<T>(T t) where T : IFloatingPointIeee754<T>
	{
		return t * t * t * (t * (t * Numbers<T>.Six - T.CreateChecked(15)) + Numbers<T>.Ten);
	}
}