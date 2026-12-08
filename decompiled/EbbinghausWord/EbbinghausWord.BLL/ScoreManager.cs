using System;
using System.Collections.Generic;
using System.IO;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text;
using EbbinghausWord.Common;
using EbbinghausWord.DAL;
using EbbinghausWord.Entities;

namespace EbbinghausWord.BLL;

public class ScoreManager
{
	private static readonly IsolatedStorageFile _isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();

	private static List<ScoreEntity> _scoreEntities = new List<ScoreEntity>();

	public static List<ScoreEntity> Scores => _scoreEntities;

	public static void InitScore()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		_scoreEntities = new List<ScoreEntity>();
		if (!IsScoreFileExist())
		{
			_scoreEntities.Add(new ScoreEntity
			{
				Date = DateTime.Now.AddDays(-1.0).ToEWDateFormat(),
				Score = "0"
			});
		}
		else
		{
			LoadScore();
		}
		executeTimer.Show("IsScoreFileExist");
		if (IsExistTodayScore())
		{
			executeTimer.Show("IsExistTodayScore");
			UpdateTodayScore();
			executeTimer.Show("UpdateTodayScore");
		}
		else
		{
			executeTimer.Show("IsExistTodayScore");
			SetNewScore();
			executeTimer.Show("UpdateTodayScore");
		}
		SaveScoreFile();
		executeTimer.Show("SaveScoreFile");
	}

	public static double GetCurrentScore()
	{
		List<WordEntity> wordBook = WordBookManager.WordBook;
		return (double)(wordBook.Sum((WordEntity x) => x.RememberLevel) + wordBook.Count((WordEntity x) => x.IsInTheWordBook)) * 0.1;
	}

	public static int GetCurrentBookTotalScore()
	{
		return new BookDAL().GetCurrentBookWordCount();
	}

	private static bool IsScoreFileExist()
	{
		return _isolatedStorageFile.FileExists(SystemConfig.ScoreFileName);
	}

	public static void UpdateTodayScore()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		string ewDate = DateTime.Now.ToEWDateFormat();
		_scoreEntities.First((ScoreEntity x) => x.Date == ewDate).Score = GetCurrentScore().ToString();
		executeTimer.Show();
	}

	private static void SetNewScore()
	{
		ScoreEntity scoreEntity = _scoreEntities.OrderByDescending((ScoreEntity x) => x.Date).ToList()[0];
		scoreEntity.Score = GetCurrentScore().ToString();
		_scoreEntities.Add(new ScoreEntity
		{
			Date = DateTime.Now.ToEWDateFormat(),
			Score = GetCurrentScore().ToString()
		});
	}

	private static void LoadScore()
	{
		_scoreEntities = new List<ScoreEntity>();
		using StreamReader streamReader = new StreamReader(_isolatedStorageFile.OpenFile(SystemConfig.ScoreFileName, FileMode.OpenOrCreate));
		while (true)
		{
			string text = streamReader.ReadLine();
			if (!string.IsNullOrEmpty(text))
			{
				_scoreEntities.Add(ScoreEntity.CreateByString(text));
				continue;
			}
			break;
		}
	}

	private static bool IsExistTodayScore()
	{
		return _scoreEntities.Count((ScoreEntity x) => x.Date == DateTime.Now.ToEWDateFormat()) != 0;
	}

	private static void SaveScoreFile()
	{
		using StreamWriter streamWriter = new StreamWriter(_isolatedStorageFile.OpenFile(SystemConfig.ScoreFileName, FileMode.Create, FileAccess.ReadWrite));
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ScoreEntity scoreEntity in _scoreEntities)
		{
			stringBuilder.AppendLine(scoreEntity.ToString());
		}
		streamWriter.Write(stringBuilder.ToString());
	}
}
