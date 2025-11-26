using DicePoker.Core.Models;

namespace DicePoker.Core.Logic;

public static class HintGenerator
{
	public static string SuggestKeepMask(int[] dice)
	{
		// Returns mask like "11001" meaning keep 0,1,4
		var rank = HandEvaluator.Evaluate(dice);
		var counts = dice.GroupBy(v => v).OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key).ToList();
		var bestVal = counts[0].Key;
		var bestCount = counts[0].Count();

		// If near straight (1-4 or 2-5), suggest keeping unique close to straight
		if (IsNearStraight(dice, out var straightSet))
		{
			return string.Concat(dice.Select(v => straightSet.Contains(v) ? "1" : "0"));
		}

		// Otherwise keep all dice of the most frequent value
		return string.Concat(dice.Select(v => v == bestVal ? "1" : "0"));
	}

	private static bool IsNearStraight(int[] dice, out HashSet<int> target)
	{
		target = new HashSet<int>();
		var set = dice.Distinct().ToHashSet();
		var s1 = new HashSet<int> { 1, 2, 3, 4, 5 };
		var s2 = new HashSet<int> { 2, 3, 4, 5, 6 };
		int m1 = s1.Intersect(set).Count();
		int m2 = s2.Intersect(set).Count();
		if (m1 >= 4) { target = s1; return true; }
		if (m2 >= 4) { target = s2; return true; }
		return false;
	}
}


