using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using EbbinghausWord.BLL;

namespace EbbinghausWord.Entities;

public class WordEntity : INotifyPropertyChanged, IEquatable<WordEntity>
{
	private int _rememberLevel;

	private int _orderRandom;

	private DictionaryWord _dictionaryWord;

	private static HashAlgorithm _hash = new SHA1Managed();

	public string English { get; set; }

	public int RememberLevel
	{
		get
		{
			return _rememberLevel;
		}
		set
		{
			_rememberLevel = value;
			NotifyChanged("RememberLevel");
		}
	}

	public int RememberTimes { get; set; }

	public DateTime StartRemeberingDateTime { get; set; }

	public DateTime LastRemeberingDateTime { get; set; }

	public bool IsInTheWordBook { get; set; }

	public int RememberCounter { get; set; }

	public int NotRememberCounter { get; set; }

	public int OrderRandom
	{
		get
		{
			if (_orderRandom == 0)
			{
				byte[] array = _hash.ComputeHash(Encoding.UTF8.GetBytes(English));
				_orderRandom = array[0] + array[1];
			}
			return _orderRandom;
		}
	}

	public string Soundmark => GetDictionaryWord().Soundmark;

	public string Chinese => GetDictionaryWord().Chinese;

	public List<SynonymEntity> Synonyms => GetDictionaryWord().Synonyms;

	public List<WordGroupEntity> WordGroups => GetDictionaryWord().WordGroups;

	public List<SentenceEntity> Sentences => GetDictionaryWord().Sentences.Take(1).ToList();

	public string WordStatus
	{
		get
		{
			if (!IsInTheWordBook)
			{
				return "生词";
			}
			if (RememberLevel != SystemConfig.AchievementRememberLevel)
			{
				return "学习中";
			}
			return "熟词";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private DictionaryWord GetDictionaryWord()
	{
		return _dictionaryWord ?? (_dictionaryWord = DictionaryManager.GetWord(English));
	}

	private void NotifyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}

	public bool Equals(WordEntity other)
	{
		return other.English == English;
	}

	public override string ToString()
	{
		return $"{English},{(IsInTheWordBook ? 1 : 0)},{RememberLevel},{StartRemeberingDateTime},{RememberCounter},{NotRememberCounter},{RememberTimes}";
	}

	public static WordEntity CreateEntityFromString(string str)
	{
		string[] array = str.Split(',');
		WordEntity wordEntity = new WordEntity();
		wordEntity.English = array[0].Trim();
		wordEntity.IsInTheWordBook = array[1] == "1";
		wordEntity.RememberLevel = int.Parse(array[2]);
		wordEntity.StartRemeberingDateTime = DateTime.Parse(array[3]);
		wordEntity.RememberCounter = int.Parse(array[4]);
		wordEntity.NotRememberCounter = int.Parse(array[5]);
		wordEntity.RememberTimes = ((array.Length != 6) ? int.Parse(array[6]) : 0);
		return wordEntity;
	}

	public static WordEntity FromTable(TableUserWordEntity tableUserWordEntity)
	{
		WordEntity wordEntity = new WordEntity();
		wordEntity.English = tableUserWordEntity.English;
		wordEntity.IsInTheWordBook = tableUserWordEntity.IsInTheWordBook;
		wordEntity.NotRememberCounter = tableUserWordEntity.NotRememberCounter;
		wordEntity.RememberCounter = tableUserWordEntity.RememberCounter;
		wordEntity.RememberLevel = tableUserWordEntity.RememberLevel;
		wordEntity.RememberTimes = tableUserWordEntity.RememberTimes;
		wordEntity.StartRemeberingDateTime = tableUserWordEntity.StartRemeberingDateTime.Value;
		wordEntity.LastRemeberingDateTime = tableUserWordEntity.LastRemeberingDateTime.Value;
		return wordEntity;
	}

	public TableUserWordEntity ToTable()
	{
		TableUserWordEntity tableUserWordEntity = new TableUserWordEntity();
		tableUserWordEntity.English = English;
		tableUserWordEntity.IsInTheWordBook = IsInTheWordBook;
		tableUserWordEntity.NotRememberCounter = NotRememberCounter;
		tableUserWordEntity.RememberCounter = RememberCounter;
		tableUserWordEntity.RememberLevel = RememberLevel;
		tableUserWordEntity.RememberTimes = RememberTimes;
		tableUserWordEntity.StartRemeberingDateTime = StartRemeberingDateTime;
		tableUserWordEntity.LastRemeberingDateTime = LastRemeberingDateTime;
		return tableUserWordEntity;
	}
}
