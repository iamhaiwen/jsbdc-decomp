using System;
using System.Collections.Generic;
using System.Linq;
using EbbinghausWord.Common;
using EbbinghausWord.Entities;

namespace EbbinghausWord.BLL;

public static class WordQueueManager
{
	private static List<WordEntity> _queue = new List<WordEntity>();

	public static int Count => _queue.Count;

	public static List<WordEntity> Queue => _queue;

	[Obsolete]
	public static void AddToQueue(this List<WordEntity> wordList)
	{
		foreach (WordEntity word in wordList)
		{
			_queue.Enqueue(word);
		}
	}

	public static void AddToQueue(this List<WordEntity> wordList, int count)
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		IEnumerable<WordEntity> enumerable = wordList.Take(count);
		executeTimer.Show("takeWordList");
		foreach (WordEntity item in enumerable)
		{
			executeTimer.Show("BeforeEnqueue");
			_queue.Enqueue(item);
			executeTimer.Show("EndEnqueue");
		}
	}

	public static void Enqueue(WordEntity wordEntity)
	{
		_queue.Enqueue(wordEntity);
	}

	public static void Enqueue(WordEntity wordEntity, int index)
	{
		_queue.Enqueue(wordEntity, index);
	}

	public static WordEntity Dequeue()
	{
		if (_queue.Count <= 0)
		{
			return null;
		}
		return _queue.Dequeue();
	}

	public static WordEntity Peek()
	{
		if (_queue.Count <= 0)
		{
			return null;
		}
		return _queue.Peek();
	}

	public static void InitQueue()
	{
		_queue = (IsExistSerrielizeQueue() ? LoadSerielizedQueueFile() : new List<WordEntity>());
	}

	public static bool Contains(WordEntity wordEntity)
	{
		return _queue.Contains(wordEntity);
	}

	private static bool IsExistSerrielizeQueue()
	{
		return !string.IsNullOrEmpty(new UserConfig().SerielizeQueueWord);
	}

	private static List<WordEntity> LoadSerielizedQueueFile()
	{
		List<WordEntity> list = null;
		try
		{
			List<WordEntity> list2 = new List<WordEntity>();
			list2.Add(WordBookManager.GetWordByEnglish(new UserConfig().SerielizeQueueWord));
			list = list2;
		}
		catch (Exception)
		{
			list = new List<WordEntity>();
		}
		new UserConfig().SerielizeQueueWord = string.Empty;
		return list;
	}

	public static void SerielizeQueue()
	{
		WordEntity wordEntity = Peek();
		if (wordEntity != null)
		{
			new UserConfig().SerielizeQueueWord = wordEntity.English;
		}
	}

	public static void ClearQueue()
	{
		new UserConfig().SerielizeQueueWord = string.Empty;
	}

	public static void Enqueue(this List<WordEntity> list, WordEntity wordEntity)
	{
		list.Add(wordEntity);
	}

	public static void Enqueue(this List<WordEntity> list, WordEntity wordEntity, int index)
	{
		if (list.Count <= index)
		{
			list.Add(wordEntity);
		}
		else
		{
			list.Insert(index, wordEntity);
		}
	}

	public static WordEntity Dequeue(this List<WordEntity> list)
	{
		WordEntity result = list[0];
		list.RemoveAt(0);
		return result;
	}

	public static WordEntity Peek(this List<WordEntity> list)
	{
		return list[0];
	}
}
