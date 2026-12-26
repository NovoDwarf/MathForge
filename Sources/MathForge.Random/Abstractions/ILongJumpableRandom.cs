namespace MathForge.Random.Abstractions;

/// <summary>Supports a longer fixed jump for separating distant subsequences.</summary>
public interface ILongJumpableRandom : IJumpableRandom
{
	/// <summary>Advances the generator by its long-jump distance.</summary>
	public void LongJump();
}