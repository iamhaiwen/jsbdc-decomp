using System;
using System.Collections.Generic;
using Microsoft.Phone.Marketplace;

namespace EbbinghausWord.BLL;

public static class SystemConfig
{
	private static readonly string _appTitle = "极速背单词 免费版";

	private static readonly string _appCode = "free";

	private static bool _isTrial = false;

	private static readonly string _version = "1.3";

	private static readonly int _minQueueWordCount = 7;

	private static readonly int _increaseQueueWordCount = 7;

	private static readonly int _newWordRemeberTimes = 3;

	private static readonly List<TimeSpan> _forgetTimePoint = new List<TimeSpan>
	{
		TimeSpan.FromMinutes(0.0),
		TimeSpan.FromMinutes(3.0),
		TimeSpan.FromMinutes(7.0),
		TimeSpan.FromHours(3.0),
		TimeSpan.FromHours(9.0),
		TimeSpan.FromHours(22.0),
		TimeSpan.FromDays(2.0),
		TimeSpan.FromDays(3.0),
		TimeSpan.FromDays(5.0),
		TimeSpan.FromDays(7.0),
		TimeSpan.FromDays(50000.0)
	};

	private static readonly double[] _scoreRatio = new double[10] { 0.1, 0.2, 0.3, 0.4, 0.55, 0.7, 0.8, 0.9, 1.0, 0.0 };

	private static double _totalScore = 100.0;

	private static readonly string _userWorkBookFileName = "userwordbook.dat";

	private static readonly string _backupFileName = "backup.dat";

	public static string BackupFileName => _backupFileName;

	public static string UserWordkBookFileName => _userWorkBookFileName;

	public static List<TimeSpan> ForgetTimePoint => _forgetTimePoint;

	public static int AchievementRememberLevel => _forgetTimePoint.Count - 2;

	public static int MinQueueWordCount => _minQueueWordCount;

	public static int IncreaseQueueWordCount => _increaseQueueWordCount;

	public static string Version => _version;

	public static double[] ScoreRatio => _scoreRatio;

	public static double TotalScore => _totalScore;

	public static string ScoreFileName => $"score{new UserConfig().UserBookId}.dat";

	public static int NewWordRemeberTimes => _newWordRemeberTimes;

	public static string AppTitle => _appTitle;

	public static string AppCode
	{
		get
		{
			if (!IsTrial)
			{
				return _appCode;
			}
			return "trial";
		}
	}

	public static bool IsTrial => _isTrial;

	public static void CheckLicense()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		_isTrial = new LicenseInformation().IsTrial();
	}
}
