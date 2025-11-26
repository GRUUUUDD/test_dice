namespace DicePoker.Core.Models;

public enum HandCategory
{
	HighCard = 1,
	Pair = 2,
	TwoPair = 3,
	ThreeOfAKind = 4,
	Straight = 5,
	FullHouse = 6,
	FourOfAKind = 7,
	FiveOfAKind = 8
}

public sealed record HandRank(HandCategory Category, int Primary, int Secondary, int[] Kickers)
{
	public int ScoreValue =>
		((int)Category * 1_000_000) + (Primary * 10_000) + (Secondary * 100) + Kickers.Sum();
}


