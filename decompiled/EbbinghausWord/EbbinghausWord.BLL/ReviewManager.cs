using System;
using System.Collections.Generic;
using System.Linq;
using EbbinghausWord.Entities;

namespace EbbinghausWord.BLL;

public class ReviewManager
{
	public static List<WordEntity> GetReviewWordBook()
	{
		return WordBookManager.WordBook.Where((WordEntity x) => x.IsInTheWordBook && x.RememberLevel <= SystemConfig.AchievementRememberLevel && DateTime.Now - x.StartRemeberingDateTime > SystemConfig.ForgetTimePoint[x.RememberLevel + 1]).ToList();
	}

	public static void AddToWordbook(WordEntity wordEntity)
	{
		wordEntity.IsInTheWordBook = true;
		wordEntity.StartRemeberingDateTime = DateTime.Now;
		wordEntity.RememberLevel = 0;
	}

	public static void SetWordRemeberLevel(WordEntity wordEntity)
	{
		for (int i = wordEntity.RememberLevel + 1; i < SystemConfig.ForgetTimePoint.Count && DateTime.Now - wordEntity.StartRemeberingDateTime > SystemConfig.ForgetTimePoint[i]; i++)
		{
			wordEntity.RememberLevel = i;
		}
	}
}
