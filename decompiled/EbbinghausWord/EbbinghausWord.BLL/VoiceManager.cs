using System;
using System.Collections.Generic;
using System.IO;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Net;
using System.Threading;
using EbbinghausWord.DAL;
using EbbinghausWord.Entities;

namespace EbbinghausWord.BLL;

public class VoiceManager
{
	private static readonly IsolatedStorageFile _solatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();

	private static int _downloadIndex = 0;

	private bool _isBreakDownload;

	public event EventHandler<VoiceEventArgs> GetVoiceCompleted;

	public event EventHandler<VoiceFailedEventArgs> GetVoiceFailed;

	public event EventHandler<VoiceFailedEventArgs> VoiceDownloading;

	public event EventHandler<MuliDownloadPercentageEventArgs> MuliDownloadPercentaging;

	public event EventHandler<EventArgs> MultiDownloadVoiceCompleted;

	public event EventHandler<EventArgs> CancelVoiceCompleted;

	private void OnGetVoice(string english)
	{
		if (this.GetVoiceCompleted != null)
		{
			using (IsolatedStorageFileStream isolatedStorageFileStream = _solatedStorageFile.OpenFile("voice.mp3", FileMode.Create))
			{
				byte[] voiceStream = new VoiceDAL().GetVoiceStream(english);
				isolatedStorageFileStream.Write(voiceStream, 0, voiceStream.Length);
				this.GetVoiceCompleted(this, new VoiceEventArgs
				{
					VoiceFileStream = isolatedStorageFileStream
				});
			}
		}
	}

	private void OnGetVoiceFailed(string errorWord)
	{
		if (this.GetVoiceFailed != null)
		{
			this.GetVoiceFailed(this, new VoiceFailedEventArgs
			{
				ErrorWord = errorWord
			});
		}
	}

	private void ClientOpenReadCompleted(object sender, OpenReadCompletedEventArgs e)
	{
		string text = e.UserState.ToString();
		try
		{
			byte[] array = new byte[e.Result.Length];
			e.Result.Read(array, 0, (int)e.Result.Length);
			new VoiceDAL().AddVoice(new TableVoiceEntity
			{
				English = text,
				Voice = array
			});
			OnGetVoice(text);
		}
		catch (Exception)
		{
			OnGetVoiceFailed(text);
		}
	}

	public void GetVoiceAsync(string english, bool isCheckExist = true)
	{
		if (isCheckExist && IsVoiceExist(english))
		{
			OnGetVoice(english);
			return;
		}
		try
		{
			if (this.VoiceDownloading != null)
			{
				this.VoiceDownloading(this, null);
			}
			WebClient webClient = new WebClient();
			webClient.OpenReadCompleted += ClientOpenReadCompleted;
			webClient.OpenReadAsync(new Uri("http://dict.youdao.com/dictvoice?audio=" + english, UriKind.Absolute), english);
		}
		catch (Exception)
		{
			OnGetVoiceFailed(english);
		}
	}

	public static bool IsVoiceExist(string english)
	{
		return new VoiceDAL().IsVoiceExist(english);
	}

	public static void DeleteVoiceFile(string english)
	{
		if (IsVoiceExist(english))
		{
			new VoiceDAL().DeleteVoice(english);
		}
	}

	public static List<BookVoiceEntity> GetAllBookVoiceInfo()
	{
		List<BookEntity> allBook = BookDAL.GetAllBook();
		List<TableBookWordEntity> allBookWords = BookDAL.GetAllBookWords();
		List<TableBookWordEntity> inner = new VoiceDAL().GetAllDownloadedEnglish().Join(allBookWords, (string x) => x, (TableBookWordEntity x) => x.English, (string x, TableBookWordEntity y) => y).ToList();
		return (from x in allBook
			join x in allBookWords on x.BookId equals x.BookId into y
			select new
			{
				Book = x,
				BookWordCount = y.Count()
			} into x
			join x in inner on x.Book.BookId equals x.BookId into y
			select new BookVoiceEntity
			{
				BookId = x.Book.BookId,
				BookName = x.Book.BookName,
				HasDownloadWordCount = y.Count(),
				TotalWordCount = x.BookWordCount
			} into x
			where x.TotalWordCount != 0
			select x).ToList();
	}

	private void DownloadVoice(int bookId)
	{
		VoiceManager voiceManager = new VoiceManager();
		AutoResetEvent resetEvent = new AutoResetEvent(initialState: false);
		int currentWordIndex = 0;
		int totalWordCount = new BookDAL().GetBookWordCountByBookId(bookId);
		voiceManager.GetVoiceCompleted += delegate
		{
			if (this.MuliDownloadPercentaging != null)
			{
				this.MuliDownloadPercentaging(null, new MuliDownloadPercentageEventArgs
				{
					HaveDownloadCount = currentWordIndex,
					TotalCount = totalWordCount
				});
			}
			resetEvent.Set();
		};
		List<string> englishForDownloadByBookId = new VoiceDAL().GetEnglishForDownloadByBookId(bookId);
		currentWordIndex = totalWordCount - englishForDownloadByBookId.Count;
		foreach (string item in englishForDownloadByBookId)
		{
			currentWordIndex++;
			_ = totalWordCount;
			if (_isBreakDownload)
			{
				return;
			}
			voiceManager.GetVoiceAsync(item, isCheckExist: false);
			resetEvent.WaitOne(5000);
		}
		if (this.MultiDownloadVoiceCompleted != null)
		{
			this.MultiDownloadVoiceCompleted(this, null);
		}
	}

	public void StartDownloadVoice(int bookId)
	{
		_isBreakDownload = false;
		_downloadIndex = 0;
		new Thread((ThreadStart)delegate
		{
			DownloadVoice(bookId);
		}).Start();
	}

	public void StopDownloadVoice()
	{
		_isBreakDownload = true;
	}
}
