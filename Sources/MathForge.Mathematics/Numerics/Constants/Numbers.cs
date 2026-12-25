using System.Numerics;

namespace MathForge.Numerics.Constants;

/// <summary>
/// Provides commonly used integer constants represented in the specified numeric type.
/// </summary>
/// <typeparam name="T">The numeric type of the constants.</typeparam>
public static class Numbers<T> where T : INumberBase<T>
{
	public static readonly T Two = T.CreateChecked(2);
	
	public static readonly T Three = T.CreateChecked(3);
	
	public static readonly T Four = T.CreateChecked(4);
	
	public static readonly T Five = T.CreateChecked(5);
	
	public static readonly T Six = T.CreateChecked(6);
	
	public static readonly T Seven = T.CreateChecked(7);
	
	public static readonly T Eight = T.CreateChecked(8);
	
	public static readonly T Nine = T.CreateChecked(9);
	
	public static readonly T Ten = T.CreateChecked(10);
	
	public static readonly T Eleven = T.CreateChecked(11);
	
	public static readonly T Twelve = T.CreateChecked(12);
	
	public static readonly T Thirdteen = T.CreateChecked(13);
	
	public static readonly T Fourtheen = T.CreateChecked(14);
	
	public static readonly T Fifteen = T.CreateChecked(15);
}