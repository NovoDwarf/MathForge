namespace MathForge.Random.Abstractions;

/// <summary>Supports advancing a generator by a fixed jump without drawing the intervening values.</summary>
public interface IJumpableRandom : IRandom
{
	/// <summary>Advances the generator by its algorithm-specific jump distance.</summary>
	public void Jump();
}