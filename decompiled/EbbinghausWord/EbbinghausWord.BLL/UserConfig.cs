using System.IO.IsolatedStorage;

namespace EbbinghausWord.BLL;

public class UserConfig
{
	private static IsolatedStorageSettings _settings = IsolatedStorageSettings.ApplicationSettings;

	public bool IsAutoPlayVoice
	{
		get
		{
			return GetSettingWithDefault("IsAutoPlayVoice", t: false);
		}
		set
		{
			CreateOrEditSetting("IsAutoPlayVoice", value);
		}
	}

	public bool IsShowWordGroup
	{
		get
		{
			return GetSettingWithDefault("IsShowWordGroup", t: true);
		}
		set
		{
			CreateOrEditSetting("IsShowWordGroup", value);
		}
	}

	public bool IsShowSynonym
	{
		get
		{
			return GetSettingWithDefault("IsShowSynonym", t: true);
		}
		set
		{
			CreateOrEditSetting("IsShowSynonym", value);
		}
	}

	public bool IsShowSentence => GetSettingWithDefault("IsShowSentence", t: true);

	public int UserBookId
	{
		get
		{
			return GetSettingWithDefault("UserBookId", 0);
		}
		set
		{
			CreateOrEditSetting("UserBookId", value);
		}
	}

	public int OrderType
	{
		get
		{
			return GetSettingWithDefault("OrderType", 0);
		}
		set
		{
			CreateOrEditSetting("OrderType", value);
		}
	}

	public int CompletedWordReviewDuration
	{
		get
		{
			return GetSettingWithDefault("CompletedWordReviewDuration", 2);
		}
		set
		{
			CreateOrEditSetting("CompletedWordReviewDuration", value);
		}
	}

	public string SerielizeQueueWord
	{
		get
		{
			return GetSettingWithDefault("SerielizeQueueWord", string.Empty);
		}
		set
		{
			CreateOrEditSetting("SerielizeQueueWord", value);
		}
	}

	public string LastCalcCountDate
	{
		get
		{
			return GetSettingWithDefault("LastCalcCountDate", string.Empty);
		}
		set
		{
			CreateOrEditSetting("LastCalcCountDate", value);
		}
	}

	private static T GetSettingWithDefault<T>(string key, T t)
	{
		T result = default(T);
		if (_settings.TryGetValue<T>(key, ref result))
		{
			return result;
		}
		return t;
	}

	private static void CreateOrEditSetting(string key, object value)
	{
		if (!_settings.Contains(key))
		{
			_settings.Add(key, value);
		}
		else
		{
			_settings[key] = value;
		}
		_settings.Save();
	}
}
