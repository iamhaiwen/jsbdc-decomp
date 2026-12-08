using System.Data.Linq.Mapping;

namespace EbbinghausWord.Entities;

[Table]
public class TableVoiceEntity : BaseTableEntity
{
	private string _english;

	private byte[] _voice;

	[Column(/*Could not decode attribute arguments.*/)]
	public string English
	{
		get
		{
			return _english;
		}
		set
		{
			if (!(_english == value))
			{
				NotifyPropertyChanging("English");
				_english = value;
				NotifyPropertyChanged("English");
			}
		}
	}

	[Column(/*Could not decode attribute arguments.*/)]
	public byte[] Voice
	{
		get
		{
			return _voice;
		}
		set
		{
			if (_voice != value)
			{
				NotifyPropertyChanging("Voice");
				_voice = value;
				NotifyPropertyChanged("Voice");
			}
		}
	}
}
