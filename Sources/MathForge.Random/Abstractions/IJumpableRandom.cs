namespace MathForge.Random.Abstractions;

public interface IJumpableRandom : IRandom
{
	public void Jump();
	
	public void LongJump();
}