using System.Numerics;

namespace MathForge.Numerics.Constants;

public static class Numbers<T> where T : IFloatingPointIeee754<T>
{
	public static readonly T One = T.One;
	public static readonly T Two = T.CreateChecked(2);
	public static readonly T Three = T.CreateChecked(3);
	public static readonly T Four = T.CreateChecked(4);
	public static readonly T Five = T.CreateChecked(5);
	public static readonly T Six = T.CreateChecked(6);
	public static readonly T Seven = T.CreateChecked(7);
	public static readonly T Eight = T.CreateChecked(8);
	public static readonly T Nine = T.CreateChecked(9);
	public static readonly T Ten = T.CreateChecked(10);
	public static readonly T Fifteen = T.CreateChecked(15);

	public static readonly T Half = T.CreateChecked(0.5);
	public static readonly T Quarter = T.CreateChecked(0.25);
	public static readonly T Third = T.CreateChecked(1.0 / 3.0);

	public static readonly T TwoThirds = T.CreateChecked(2.0 / 3.0);
	public static readonly T ThreeQuarters = T.CreateChecked(0.75);

	public static readonly T Root2 = T.Sqrt(Two);
	public static readonly T Root3 = T.Sqrt(Three);
	public static readonly T Root5 = T.Sqrt(Five);

	public static readonly T InverseRoot2 = T.One / Root2;
	public static readonly T InverseRoot3 = T.One / Root3;
	public static readonly T InverseRoot5 = T.One / Root5;
}