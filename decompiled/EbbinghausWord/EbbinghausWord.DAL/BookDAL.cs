using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using EbbinghausWord.BLL;
using EbbinghausWord.Common;
using EbbinghausWord.Entities;

namespace EbbinghausWord.DAL;

public class BookDAL
{
	private static readonly List<BookEntity> _allBooks = new List<BookEntity>
	{
		new BookEntity
		{
			BookId = 1,
			BookName = "中考词汇"
		},
		new BookEntity
		{
			BookId = 2,
			BookName = "高考词汇"
		},
		new BookEntity
		{
			BookId = 4,
			BookName = "全国大学英语四级"
		},
		new BookEntity
		{
			BookId = 6,
			BookName = "全国大学英语六级"
		},
		new BookEntity
		{
			BookId = 7,
			BookName = "研究生入学考试"
		},
		new BookEntity
		{
			BookId = 21,
			BookName = "TOFEL"
		},
		new BookEntity
		{
			BookId = 22,
			BookName = "IELTS"
		},
		new BookEntity
		{
			BookId = 23,
			BookName = "GRE"
		},
		new BookEntity
		{
			BookId = 11,
			BookName = "新概念英语1"
		},
		new BookEntity
		{
			BookId = 12,
			BookName = "新概念英语2"
		},
		new BookEntity
		{
			BookId = 13,
			BookName = "新概念英语3"
		},
		new BookEntity
		{
			BookId = 14,
			BookName = "新概念英语4"
		}
	};

	private static readonly SysDataContext _sysDb = new SysDataContext();

	private static List<TableBookWordEntity> _currentBookWords = null;

	private static List<TableBookWordEntity> _allBookWords = null;

	public static void InitCurrentBookWord()
	{
		_currentBookWords = new List<TableBookWordEntity>();
		if (new UserConfig().UserBookId == 0)
		{
			return;
		}
		XElement xElement = XElement.Load("words/relation/" + new UserConfig().UserBookId + ".xml");
		foreach (XElement item in xElement.Elements())
		{
			_currentBookWords.Add(TableBookWordEntity.FromXElemnt(item, new UserConfig().UserBookId));
		}
	}

	public static List<TableBookWordEntity> GetAllBookWords()
	{
		if (_allBookWords == null)
		{
			_allBookWords = new List<TableBookWordEntity>();
			_allBooks.ForEach(delegate(BookEntity x)
			{
				XElement xElement = XElement.Load("words/relation/" + x.BookId + ".xml");
				foreach (XElement item in xElement.Elements())
				{
					_allBookWords.Add(TableBookWordEntity.FromXElemnt(item, x.BookId));
				}
			});
		}
		return _allBookWords;
	}

	public static List<BookEntity> GetAllBook()
	{
		return _allBooks;
	}

	public static List<BookEntity> GetAllBookDetails()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		var inner = ((IQueryable<TableUserWordEntity>)_sysDb.TableUserWordEntities).Select((TableUserWordEntity x) => new { x.English, x.IsInTheWordBook, x.RememberLevel }).ToList();
		executeTimer.Show("GetAllUserWords");
		var outer = from x in GetAllBookWords()
			group x by x.BookId into x
			select new
			{
				BookId = x.Key,
				WordCount = x.Count()
			};
		var inner2 = GetAllBookWords().Join(inner, (TableBookWordEntity x) => x.English, x => x.English, (TableBookWordEntity x, y) => new
		{
			BookId = x.BookId,
			IsInTheWordBook = y.IsInTheWordBook,
			RemeberLevel = y.RememberLevel
		});
		int achievementRememberLevel = SystemConfig.AchievementRememberLevel;
		List<BookEntity> result = (from x in outer.Join(_allBooks, x => x.BookId, (BookEntity x) => x.BookId, (x, BookEntity y) => new BookEntity
			{
				BookId = x.BookId,
				BookName = y.BookName,
				WordCount = x.WordCount
			})
			join x in inner2 on x.BookId equals x.BookId into y
			select new BookEntity
			{
				BookId = x.BookId,
				BookName = x.BookName,
				WordCount = x.WordCount,
				LearningWordCount = y.Count(z => z.IsInTheWordBook && z.RemeberLevel != achievementRememberLevel),
				LearnedWordCount = y.Count(z => z.RemeberLevel == achievementRememberLevel)
			}).ToList();
		executeTimer.Show("Query");
		return result;
	}

	public List<string> GetCurrentBookEnglishList()
	{
		return _currentBookWords.Select((TableBookWordEntity x) => x.English).ToList();
	}

	public int GetCurrentBookWordCount()
	{
		return _currentBookWords.Count();
	}

	public int GetBookWordCountByBookId(int bookId)
	{
		return GetAllBookWords().Count((TableBookWordEntity x) => x.BookId == bookId);
	}
}
