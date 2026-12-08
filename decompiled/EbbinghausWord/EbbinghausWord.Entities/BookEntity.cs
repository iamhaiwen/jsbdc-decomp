using EbbinghausWord.BLL;

namespace EbbinghausWord.Entities;

public class BookEntity
{
	public int BookId { get; set; }

	public string BookName { get; set; }

	public int WordCount { get; set; }

	public int LearningWordCount { get; set; }

	public int LearnedWordCount { get; set; }

	public bool IsEnabledButton => new UserConfig().UserBookId != BookId;

	public string IconPath
	{
		get
		{
			if (new UserConfig().UserBookId == BookId)
			{
				return "/Images\\voice-check.png";
			}
			return "/Images\\book-library.png";
		}
	}

	public string TotalMessage => $"共 {WordCount} ，正在学习 {LearningWordCount}， 已学会 {LearnedWordCount}";
}
