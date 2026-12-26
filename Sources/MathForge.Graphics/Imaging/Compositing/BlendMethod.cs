namespace MathForge.Graphics.Imaging.Compositing;

/// <summary>Selects the scalar function used to combine two color channels.</summary>
public enum BlendMethod
{
	/// <summary>Computes the arithmetic mean of the two channels.</summary>
	Average = 0,
	/// <summary>Adds both channel intensities.</summary>
	Add = 1,
	/// <summary>Subtracts the second intensity from the first.</summary>
	Subtract = 2,
	/// <summary>Multiplies the channel intensities.</summary>
	Multiply = 3,
	/// <summary>Divides the first channel by the second and returns one for a zero divisor.</summary>
	Divide = 4,
	/// <summary>Multiplies the complemented channels and complements the result.</summary>
	Screen = 5,
	/// <summary>Uses multiplication below a base value of one half and a screen-style curve above it.</summary>
	Overlay = 6,
	/// <summary>Selects the larger channel value.</summary>
	Max = 7,
	/// <summary>Selects the smaller channel value.</summary>
	Min = 8,
	/// <summary>Gets the exponent used to shape the noise amplitude.</summary>
	Power = 9,
	/// <summary>Raises the positive-clamped base to the reciprocal of a bounded degree.</summary>
	Root = 10,
	/// <summary>Extracts the signed difference between the channel values.</summary>
	ExtractDifferences = 11,
	/// <summary>Adds the signed difference to the first channel to accentuate detail.</summary>
	DetailWithDifferences = 12,
	/// <summary>Returns the absolute difference between the two channels.</summary>
	AbsoluteDifferences = 13
}