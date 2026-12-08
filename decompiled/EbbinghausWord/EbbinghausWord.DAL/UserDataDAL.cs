using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using EbbinghausWord.BLL;
using EbbinghausWord.Common;
using EbbinghausWord.Entities;

namespace EbbinghausWord.DAL;

public class UserDataDAL
{
	private static SysDataContext _db = new SysDataContext();

	public void EditOrCreate(TableUserWordEntity tableUserWordEntity)
	{
		TableUserWordEntity tableUserWordEntity2 = ((IQueryable<TableUserWordEntity>)_db.TableUserWordEntities).FirstOrDefault((TableUserWordEntity x) => x.English == tableUserWordEntity.English);
		if (tableUserWordEntity2 == null)
		{
			_db.TableUserWordEntities.InsertOnSubmit(tableUserWordEntity);
		}
		else
		{
			tableUserWordEntity2.IsInTheWordBook = tableUserWordEntity.IsInTheWordBook;
			tableUserWordEntity2.LastRemeberingDateTime = tableUserWordEntity.LastRemeberingDateTime;
			tableUserWordEntity2.NotRememberCounter = tableUserWordEntity.NotRememberCounter;
			tableUserWordEntity2.RememberCounter = tableUserWordEntity.RememberCounter;
			tableUserWordEntity2.RememberLevel = tableUserWordEntity.RememberLevel;
			tableUserWordEntity2.RememberTimes = tableUserWordEntity.RememberTimes;
			tableUserWordEntity2.StartRemeberingDateTime = tableUserWordEntity.StartRemeberingDateTime;
		}
		((DataContext)_db).SubmitChanges();
	}

	public List<WordEntity> GetAllUserBook()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		DateTime now = DateTime.Now;
		List<string> currentBookEnglishList = new BookDAL().GetCurrentBookEnglishList();
		executeTimer.Show();
		List<TableUserWordEntity> inner = ((IEnumerable<TableUserWordEntity>)_db.TableUserWordEntities).ToList();
		executeTimer.Show();
		var source = from x in currentBookEnglishList
			join x in inner on x equals x.English into y
			select new
			{
				English = x,
				Word = y
			};
		List<WordEntity> list = (from x in source
			where x.Word.Any()
			select WordEntity.FromTable(x.Word.First())).ToList();
		list.AddRange((from x in source
			where !x.Word.Any()
			select new WordEntity
			{
				English = x.English,
				LastRemeberingDateTime = now,
				StartRemeberingDateTime = now
			}).ToList());
		return list;
	}

	public bool IsHaveCompletedWordToReview()
	{
		DateTime now = DateTime.Now;
		int duration = new UserConfig().CompletedWordReviewDuration * 7;
		new BookDAL().GetCurrentBookEnglishList();
		int num = ((IQueryable<TableUserWordEntity>)_db.TableUserWordEntities).Count((TableUserWordEntity x) => x.RememberLevel == SystemConfig.AchievementRememberLevel && x.LastRemeberingDateTime.Value.AddDays(duration) < now);
		return num != 0;
	}

	public List<WordEntity> GetCompletedWordToReview()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		int num = new UserConfig().CompletedWordReviewDuration * 7;
		DateTime deadline = DateTime.Now.AddDays(-num);
		int completedLevel = SystemConfig.AchievementRememberLevel;
		executeTimer.Show("GetCurrentBookEnglishList");
		List<WordEntity> result = ((IQueryable<TableUserWordEntity>)_db.TableUserWordEntities).Where((TableUserWordEntity x) => x.RememberLevel == completedLevel && x.LastRemeberingDateTime.Value < deadline).Select(WordEntity.FromTable).ToList();
		executeTimer.Show("Query");
		return result;
	}

	public static void ClearDb()
	{
		foreach (TableUserWordEntity tableUserWordEntity in _db.TableUserWordEntities)
		{
			tableUserWordEntity.IsInTheWordBook = false;
			tableUserWordEntity.RememberLevel = 0;
			tableUserWordEntity.RememberTimes = 0;
		}
		((DataContext)_db).SubmitChanges();
	}
}
