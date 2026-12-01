using System.Numerics;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

namespace MathForge;

public static class Smootherstep
{
	[Pure]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T Calculate<T>(T t)
		where T : IFloatingPointIeee754<T>
	{
		return t * t * t * (t * (t * T.CreateChecked(6) - T.CreateChecked(15)) + T.CreateChecked(10));
	}
}