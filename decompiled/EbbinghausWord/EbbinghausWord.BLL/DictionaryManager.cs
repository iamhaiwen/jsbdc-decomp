using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Xml.Linq;
using EbbinghausWord.Common;
using EbbinghausWord.DAL;
using EbbinghausWord.Entities;

namespace EbbinghausWord.BLL;

public static class DictionaryManager
{
	private static readonly Dictionary<string, TableDictionaryEntity> _wordDictionary = new Dictionary<string, TableDictionaryEntity>();

	private static AutoResetEvent _resetEvent = new AutoResetEvent(initialState: false);

	private static Dictionary<string, bool> _letters = new Dictionary<string, bool>
	{
		{ "a", false },
		{ "b", false },
		{ "c", false },
		{ "d", false },
		{ "e", false },
		{ "f", false },
		{ "g", false },
		{ "h", false },
		{ "i", false },
		{ "j", false },
		{ "k", false },
		{ "l", false },
		{ "m", false },
		{ "n", false },
		{ "o", false },
		{ "p", false },
		{ "q", false },
		{ "r", false },
		{ "s", false },
		{ "t", false },
		{ "u", false },
		{ "v", false },
		{ "w", false },
		{ "x", false },
		{ "y", false },
		{ "z", false }
	};

	public static string PriorLetter { get; set; }

	public static void InitDb()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		SysDataContext.CreateDb();
		executeTimer.Show("CreateDb");
		InitDictAsync();
		executeTimer.Show("InitDict");
		BookDAL.InitCurrentBookWord();
		executeTimer.Show("InitCurrentBookWord");
	}

	public static DictionaryWord GetWord(string english)
	{
		try
		{
			if (_wordDictionary.ContainsKey(english))
			{
				return DictionaryWord.FromXElement(_wordDictionary[english].CompleteData);
			}
			if (IsWordFirstLetterLoaded(english))
			{
				return CheckAndGetWordDictionary(english);
			}
			_resetEvent = new AutoResetEvent(initialState: false);
			PriorLetter = english[0].ToString().ToLower();
			_resetEvent.WaitOne(2000);
			return CheckAndGetWordDictionary(english);
		}
		catch (Exception)
		{
			return DictionaryWord.CreateEmptyEntity(english);
		}
	}

	private static DictionaryWord CheckAndGetWordDictionary(string english)
	{
		if (!_wordDictionary.ContainsKey(english))
		{
			return DictionaryWord.CreateEmptyEntity(english);
		}
		return DictionaryWord.FromXElement(_wordDictionary[english].CompleteData);
	}

	private static void InitDictionaryFile()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		XElement xElement = XElement.Load("words/dictionary.xml");
		executeTimer.Show("LoadFile");
		foreach (XElement item in xElement.Elements())
		{
			string value = item.Element("E").Value;
			_wordDictionary.Add(value, new TableDictionaryEntity
			{
				English = value,
				CompleteData = item
			});
		}
		executeTimer.Show("Init");
	}

	private static void InitDictAsync()
	{
		if (new UserConfig().SerielizeQueueWord != string.Empty)
		{
			PriorLetter = new UserConfig().SerielizeQueueWord[0].ToString().ToLower();
		}
		new Thread(InitDict).Start();
	}

	private static void InitDict()
	{
		while (true)
		{
			if (PriorLetter != null && !_letters[PriorLetter])
			{
				LoadContent(PriorLetter);
				_resetEvent.Set();
				PriorLetter = null;
				continue;
			}
			if (_letters.Any((KeyValuePair<string, bool> x) => !x.Value))
			{
				string key = _letters.FirstOrDefault((KeyValuePair<string, bool> x) => !x.Value).Key;
				LoadContent(key);
				continue;
			}
			break;
		}
	}

	private static void LoadContent(string letter)
	{
		XElement xElement = XElement.Load("words/dictionary/" + letter + ".xml");
		foreach (XElement item in xElement.Elements())
		{
			string value = item.Element("E").Value;
			_wordDictionary.Add(value, new TableDictionaryEntity
			{
				English = value,
				CompleteData = item
			});
		}
		_letters[letter] = true;
	}

	private static bool IsWordFirstLetterLoaded(string english)
	{
		return _letters[english[0].ToString().ToLower()];
	}
}
