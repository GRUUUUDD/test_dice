namespace DicePoker.Core.Models;

public sealed class Die
{
	public int Value { get; private set; }
	private static readonly Random Random = new();

	public Die(int initial = 1)
	{
		Value = Math.Clamp(initial, 1, 6);
	}

	public int Roll()
	{
		Value = Random.Next(1, 7);
		return Value;
	}
}


