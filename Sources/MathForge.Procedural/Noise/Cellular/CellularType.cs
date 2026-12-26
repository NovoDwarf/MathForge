namespace MathForge.Noise.Cellular;

/// <summary>Selects the feature distance or combination returned by cellular noise.</summary>
public enum CellularType
{
	/// <summary>Uses the distance to the nearest feature point.</summary>
	F1,
	/// <summary>Uses the distance to the second-nearest feature point.</summary>
	F2,
	/// <summary>Uses the gap between the two shortest distances.</summary>
	F2MinusF1,
	/// <summary>Adds the two shortest distances.</summary>
	F1PlusF2,
	/// <summary>Multiplies the two shortest distances.</summary>
	F1MultiplyF2,
	/// <summary>Divides the nearest distance by the second-nearest distance.</summary>
	F1DivideF2,
	/// <summary>Uses the value assigned to the nearest cell.</summary>
	CellValue
}