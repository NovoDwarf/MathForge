namespace MathForge.Fields.Connectivity;

/// <summary>Selects the adjacent cells considered reachable in one grid step.</summary>
public enum GridConnectivity
{
	/// <summary>Uses the orthogonal neighbors only.</summary>
	Four = 4,
	/// <summary>Includes diagonally adjacent cells as well as orthogonal neighbors.</summary>
	Eight = 8
}