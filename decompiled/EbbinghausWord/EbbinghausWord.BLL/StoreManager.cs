using System;
using System.Collections.Generic;
using System.IO;
using System.IO.IsolatedStorage;
using System.Text;
using System.Windows;
using EbbinghausWord.Entities;

namespace EbbinghausWord.BLL;

public static class StoreManager
{
	private static readonly IsolatedStorageFile _solatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();

	public static void SaveUserWordbook()
	{
		WordBookManager.WordBook.SaveUserWordBookFile(SystemConfig.UserWordkBookFileName);
	}

	public static bool IsFileExist(string fileName)
	{
		return _solatedStorageFile.FileExists(fileName);
	}

	public static void DeleteFile(string fileName)
	{
		_solatedStorageFile.DeleteFile(fileName);
	}

	public static DateTimeOffset GetFileLastWriteTime(string fileName)
	{
		return _solatedStorageFile.GetLastWriteTime(fileName);
	}

	public static void SaveUserWordBookFile<T>(this IEnumerable<T> collection, string fileName)
	{
		IsolatedStorageFileStream isolatedStorageFileStream = _solatedStorageFile.OpenFile(fileName, FileMode.Create, FileAccess.ReadWrite);
		StreamWriter streamWriter = new StreamWriter(isolatedStorageFileStream);
		StringBuilder stringBuilder = new StringBuilder();
		using (IEnumerator<T> enumerator = collection.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				stringBuilder.AppendLine(enumerator.Current.ToString());
			}
		}
		streamWriter.Write(stringBuilder.ToString());
		streamWriter.Close();
		isolatedStorageFileStream.Close();
	}

	public static List<WordEntity> OpenFile(string fileName)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		IsolatedStorageFileStream isolatedStorageFileStream = _solatedStorageFile.OpenFile(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
		StreamReader streamReader = new StreamReader(isolatedStorageFileStream);
		List<WordEntity> list = new List<WordEntity>();
		while (true)
		{
			string text = streamReader.ReadLine();
			if (text == null)
			{
				break;
			}
			try
			{
				list.Add(WordEntity.CreateEntityFromString(text));
			}
			catch (Exception)
			{
				MessageBox.Show("ErrorLine : " + text);
			}
		}
		isolatedStorageFileStream.Close();
		return list;
	}

	public static void CopyDBFile(string fileName)
	{
		using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
		if (isolatedStorageFile.FileExists(fileName))
		{
			return;
		}
		using IsolatedStorageFileStream isolatedStorageFileStream = isolatedStorageFile.CreateFile(fileName);
		Stream stream = Application.GetResourceStream(new Uri("/EbbinghausWord;component/words/" + fileName, UriKind.Relative)).Stream;
		byte[] buffer = new byte[stream.Length];
		stream.Read(buffer, 0, (int)stream.Length);
		isolatedStorageFileStream.Write(buffer, 0, (int)stream.Length);
	}

	public static void CopyDBFile(string fileName, bool isOverride)
	{
		CopyDBFile(fileName);
	}
}
