using System.Data.Linq.Mapping;
using System.Xml.Linq;

namespace EbbinghausWord.Entities;

[Table]
public class TableDictionaryEntity : BaseTableEntity
{
	private string _english;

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

	public XElement CompleteData { get; set; }
}
