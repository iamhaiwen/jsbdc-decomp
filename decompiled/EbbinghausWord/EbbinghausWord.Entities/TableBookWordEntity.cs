using System.Data.Linq.Mapping;
using System.Xml.Linq;

namespace EbbinghausWord.Entities;

[Table]
public class TableBookWordEntity : BaseTableEntity
{
	private int _id;

	private int _bookId;

	private string _english;

	[Column(/*Could not decode attribute arguments.*/)]
	public int Id
	{
		get
		{
			return _id;
		}
		set
		{
			if (_id != value)
			{
				NotifyPropertyChanging("Id");
				_id = value;
				NotifyPropertyChanged("Id");
			}
		}
	}

	[Column]
	public int BookId
	{
		get
		{
			return _bookId;
		}
		set
		{
			if (_bookId != value)
			{
				NotifyPropertyChanging("BookId");
				_bookId = value;
				NotifyPropertyChanged("BookId");
			}
		}
	}

	[Column]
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

	public static TableBookWordEntity FromXElemnt(XElement element)
	{
		TableBookWordEntity tableBookWordEntity = new TableBookWordEntity();
		tableBookWordEntity.English = element.Element("E").Value;
		tableBookWordEntity.BookId = int.Parse(element.Element("B").Value);
		return tableBookWordEntity;
	}

	public static TableBookWordEntity FromXElemnt(XElement element, int bookId)
	{
		TableBookWordEntity tableBookWordEntity = new TableBookWordEntity();
		tableBookWordEntity.English = element.Value;
		tableBookWordEntity.BookId = bookId;
		return tableBookWordEntity;
	}
}
