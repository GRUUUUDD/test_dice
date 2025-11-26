using DicePoker.Core.Models;

namespace DicePoker.Core.Logic;

public static class HandEvaluator
{
	public static HandRank Evaluate(int[] dice)
	{
		Array.Sort(dice);
		var counts = dice.GroupBy(v => v).OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key).ToList();
		var (maxCount, maxVal) = (counts[0].Count(), counts[0].Key);
		var second = counts.Count > 1 ? counts[1] : null;

		if (maxCount == 5) return new HandRank(HandCategory.FiveOfAKind, maxVal, 0, Array.Empty<int>());
		if (maxCount == 4) return new HandRank(HandCategory.FourOfAKind, maxVal, 0, dice.Where(v => v != maxVal).OrderByDescending(v => v).ToArray());
		if (maxCount == 3 && second is not null && second.Count() == 2) return new HandRank(HandCategory.FullHouse, maxVal, second.Key, Array.Empty<int>());

		if (IsStraight(dice))
		{
			return new HandRank(HandCategory.Straight, dice[^1], 0, Array.Empty<int>());
		}

		if (maxCount == 3) return new HandRank(HandCategory.ThreeOfAKind, maxVal, 0, dice.Where(v => v != maxVal).OrderByDescending(v => v).ToArray());
		if (maxCount == 2)
		{
			if (second is not null && second.Count() == 2)
			{
				var pairHigh = Math.Max(maxVal, second.Key);
				var pairLow = Math.Min(maxVal, second.Key);
				var kicker = dice.First(v => v != pairHigh && v != pairLow);
				return new HandRank(HandCategory.TwoPair, pairHigh, pairLow, new[] { kicker });
			}
			return new HandRank(HandCategory.Pair, maxVal, 0, dice.Where(v => v != maxVal).OrderByDescending(v => v).ToArray());
		}

		// High card: primary is the highest die, kickers are others in descending order
		return new HandRank(
			HandCategory.HighCard,
			dice[^1],
			0,
			dice[..^1].Reverse().ToArray()
		);
	}

	private static bool IsStraight(int[] dice)
	{
		// For 5 dice, valid straights are 1-2-3-4-5 and 2-3-4-5-6
		var distinct = dice.Distinct().ToArray();
		if (distinct.Length != 5) return false;
		return (distinct[0] == 1 && distinct[4] == 5) || (distinct[0] == 2 && distinct[4] == 6);
	}
}


