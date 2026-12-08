using System;
using System.Collections.Generic;
using System.Linq;
using EbbinghausWord.Common;
using EbbinghausWord.DAL;
using EbbinghausWord.Entities;

namespace EbbinghausWord.BLL;

public static class WordBookManager
{
	private static List<WordEntity> _wordbook;

	public static List<WordEntity> WordBook
	{
		get
		{
			if (_wordbook == null)
			{
				InitUserWord();
			}
			return _wordbook;
		}
		set
		{
			_wordbook = value;
		}
	}

	public static bool IsNeedReflesh { get; set; }

	public static void InitUserWord()
	{
		_wordbook = new UserDataDAL().GetAllUserBook();
	}

	public static WordEntity GetNextWord()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		if (WordQueueManager.Count < SystemConfig.MinQueueWordCount)
		{
			if (IsHaveWordInWordBook())
			{
				executeTimer.Show("IsHaveWordInWordBook");
				GetReviewWordBookWithoutQueue().AddToQueue(SystemConfig.IncreaseQueueWordCount);
				executeTimer.Show("GetReviewWordBookWithoutQueue");
			}
			else
			{
				executeTimer.Show("IsHaveWordInWordBook");
				var enumerable = from x in _wordbook
					where !x.IsInTheWordBook
					join x in WordQueueManager.Queue on x.English equals x.English into y
					select new
					{
						Word = x,
						Count = y.Count()
					} into x
					where x.Count == 0
					select x;
				List<WordEntity> wordList = (from x in ((new UserConfig().OrderType == 0) ? enumerable : enumerable.OrderBy(x => x.Word.OrderRandom)).Take(SystemConfig.IncreaseQueueWordCount)
					select x.Word).ToList();
				executeTimer.Show("QueryNewWord");
				wordList.AddToQueue(SystemConfig.IncreaseQueueWordCount);
				executeTimer.Show("从字典中加载x个新单词");
			}
		}
		return WordQueueManager.Peek();
	}

	public static void ClearWorkbook()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		UserDataDAL.ClearDb();
		executeTimer.Show("ClearDB");
		WordQueueManager.InitQueue();
		InitUserWord();
		IsNeedReflesh = true;
	}

	public static WordEntity RememberWord()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		WordEntity wordEntity = WordQueueManager.Dequeue();
		if (wordEntity.IsInTheWordBook)
		{
			ReviewManager.SetWordRemeberLevel(wordEntity);
		}
		else if (++wordEntity.RememberTimes < SystemConfig.NewWordRemeberTimes)
		{
			WordQueueManager.Enqueue(wordEntity, wordEntity.RememberTimes + 2);
		}
		else
		{
			ReviewManager.AddToWordbook(wordEntity);
		}
		wordEntity.RememberCounter++;
		wordEntity.LastRemeberingDateTime = DateTime.Now;
		executeTimer.Show("other");
		Edit(wordEntity);
		executeTimer.Show("AsynEdit");
		WordEntity nextWord = GetNextWord();
		executeTimer.Show("GetNextWord");
		return nextWord;
	}

	public static WordEntity ForgetWord()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		WordEntity wordEntity = WordQueueManager.Dequeue();
		wordEntity.RememberTimes = 0;
		wordEntity.RememberLevel = 0;
		wordEntity.IsInTheWordBook = false;
		wordEntity.NotRememberCounter++;
		WordQueueManager.Enqueue(wordEntity, 2);
		executeTimer.Show("before");
		Edit(wordEntity);
		executeTimer.Show("EditOrCreate");
		return GetNextWord();
	}

	public static WordEntity CompleteRemeberWord()
	{
		WordEntity wordEntity = WordQueueManager.Dequeue();
		if (!wordEntity.IsInTheWordBook)
		{
			wordEntity.IsInTheWordBook = true;
			wordEntity.StartRemeberingDateTime = DateTime.Now;
		}
		wordEntity.RememberLevel = SystemConfig.AchievementRememberLevel;
		wordEntity.RememberCounter++;
		wordEntity.LastRemeberingDateTime = DateTime.Now;
		Edit(wordEntity);
		return GetNextWord();
	}

	public static List<WordEntity> GetAchievementWords()
	{
		return _wordbook.Where((WordEntity x) => x.RememberLevel == SystemConfig.AchievementRememberLevel).ToList();
	}

	public static List<WordEntity> GetLearningWords()
	{
		return (from x in _wordbook
			where x.IsInTheWordBook && x.RememberLevel != SystemConfig.AchievementRememberLevel
			orderby x.RememberLevel descending
			select x).ToList();
	}

	public static List<WordEntity> GetWordsInWordbook()
	{
		return _wordbook.Where((WordEntity x) => x.IsInTheWordBook).ToList();
	}

	public static WordEntity GetWordByEnglish(string english)
	{
		return _wordbook.First((WordEntity x) => x.English == english);
	}

	public static void OrderWordBook()
	{
		_wordbook = _wordbook.OrderBy((WordEntity x) => x.English).ToList();
	}

	public static void UnorderWordBook()
	{
		_wordbook = _wordbook.OrderBy((WordEntity x) => x.OrderRandom).ToList();
	}

	public static BookEntity GetCurrentBook()
	{
		return BookDAL.GetAllBook().First((BookEntity x) => x.BookId == new UserConfig().UserBookId);
	}

	public static List<WordEntity> GetCompletedWordToReviewWithoutQueue()
	{
		return (from x in new UserDataDAL().GetCompletedWordToReview()
			where !WordQueueManager.Contains(x)
			select x).ToList();
	}

	private static bool IsHaveWordInWordBook()
	{
		return GetReviewWordBookWithoutQueue().Count != 0;
	}

	private static List<WordEntity> GetReviewWordBookWithoutQueue()
	{
		return (from x in ReviewManager.GetReviewWordBook()
			where !WordQueueManager.Contains(x)
			orderby x.RememberLevel
			select x).ToList();
	}

	private static void Edit(WordEntity wordEntity)
	{
		new UserDataDAL().EditOrCreate(wordEntity.ToTable());
	}
}
