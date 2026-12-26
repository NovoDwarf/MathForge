namespace MathForge.Fields.Statistics;

/// <summary>Selects the target intensity mapping used during histogram equalization.</summary>
public enum EqualizerProfile
{
	/// <summary>Maps cumulative ranks linearly.</summary>
	Uniform = 0,
	/// <summary>Maps cumulative ranks through an exponential curve.</summary>
	Exponential = 1,
	/// <summary>Maps cumulative ranks through a logarithmic curve.</summary>
	Logarithmic = 2,
	/// <summary>Smooths the transition at both ends of the cumulative range.</summary>
	SmoothStep = 3
}