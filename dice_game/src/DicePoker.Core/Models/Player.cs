namespace DicePoker.Core.Models;

public sealed class Player
{
	public string Name { get; }
	public int Score { get; private set; }

	public Player(string name)
	{
		Name = string.IsNullOrWhiteSpace(name) ? "Player" : name.Trim();
	}

	public void AddScore(int score)
	{
		Score += score;
	}
}


