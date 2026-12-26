using System.Numerics;

namespace MathForge.Numerics.Constants;

/// <summary>
/// Provides commonly used integer constants represented in the specified numeric type.
/// </summary>
/// <typeparam name="T">The numeric type of the constants.</typeparam>
public static class Numbers<T> where T : INumberBase<T>
{
	/// <summary>Gets the integer 2 represented in the selected numeric type.</summary>
	public static readonly T Two = T.CreateChecked(2);
	
	/// <summary>Gets the integer 3 represented in the selected numeric type.</summary>
	public static readonly T Three = T.CreateChecked(3);
	
	/// <summary>Gets the integer 4 represented in the selected numeric type.</summary>
	public static readonly T Four = T.CreateChecked(4);
	
	/// <summary>Gets the integer 5 represented in the selected numeric type.</summary>
	public static readonly T Five = T.CreateChecked(5);
	
	/// <summary>Gets the integer 6 represented in the selected numeric type.</summary>
	public static readonly T Six = T.CreateChecked(6);
	
	/// <summary>Gets the integer 7 represented in the selected numeric type.</summary>
	public static readonly T Seven = T.CreateChecked(7);
	
	/// <summary>Gets the integer 8 represented in the selected numeric type.</summary>
	public static readonly T Eight = T.CreateChecked(8);
	
	/// <summary>Gets the integer 9 represented in the selected numeric type.</summary>
	public static readonly T Nine = T.CreateChecked(9);
	
	/// <summary>Gets the integer 10 represented in the selected numeric type.</summary>
	public static readonly T Ten = T.CreateChecked(10);
	
	/// <summary>Gets the integer 11 represented in the selected numeric type.</summary>
	public static readonly T Eleven = T.CreateChecked(11);
	
	/// <summary>Gets the integer 12 represented in the selected numeric type.</summary>
	public static readonly T Twelve = T.CreateChecked(12);
	
	/// <summary>Gets the integer 13 represented in the selected numeric type.</summary>
	public static readonly T Thirdteen = T.CreateChecked(13);
	
	/// <summary>Gets the integer 14 represented in the selected numeric type.</summary>
	public static readonly T Fourtheen = T.CreateChecked(14);
	
	/// <summary>Gets the integer 15 represented in the selected numeric type.</summary>
	public static readonly T Fifteen = T.CreateChecked(15);
}