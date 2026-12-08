using System;
using System.Data.Linq.Mapping;

namespace EbbinghausWord.Entities;

[Table]
public class TableUserWordEntity : BaseTableEntity
{
	private string _english;

	private int _rememberLevel;

	private DateTime? _startRemeberingDateTime;

	private bool _isInTheWordBook;

	private int _rememberCounter;

	private int _notRememberCounter;

	private int _rememberTimes;

	private DateTime? _lastRemeberingDateTime;

	private string _orderRandom;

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

	[Column]
	public int RememberLevel
	{
		get
		{
			return _rememberLevel;
		}
		set
		{
			if (_rememberLevel != value)
			{
				NotifyPropertyChanging("RememberLevel");
				_rememberLevel = value;
				NotifyPropertyChanged("RememberLevel");
			}
		}
	}

	[Column]
	public DateTime? StartRemeberingDateTime
	{
		get
		{
			return _startRemeberingDateTime;
		}
		set
		{
			if (!(_startRemeberingDateTime == value))
			{
				NotifyPropertyChanging("StartRemeberingDateTime");
				_startRemeberingDateTime = value;
				NotifyPropertyChanged("StartRemeberingDateTime");
			}
		}
	}

	[Column]
	public bool IsInTheWordBook
	{
		get
		{
			return _isInTheWordBook;
		}
		set
		{
			if (_isInTheWordBook != value)
			{
				NotifyPropertyChanging("IsInTheWordBook");
				_isInTheWordBook = value;
				NotifyPropertyChanged("IsInTheWordBook");
			}
		}
	}

	[Column]
	public int RememberCounter
	{
		get
		{
			return _rememberCounter;
		}
		set
		{
			if (_rememberCounter != value)
			{
				NotifyPropertyChanging("RememberCounter");
				_rememberCounter = value;
				NotifyPropertyChanged("RememberCounter");
			}
		}
	}

	[Column]
	public int NotRememberCounter
	{
		get
		{
			return _notRememberCounter;
		}
		set
		{
			if (_notRememberCounter != value)
			{
				NotifyPropertyChanging("NotRememberCounter");
				_notRememberCounter = value;
				NotifyPropertyChanged("NotRememberCounter");
			}
		}
	}

	[Column]
	public int RememberTimes
	{
		get
		{
			return _rememberTimes;
		}
		set
		{
			if (_rememberTimes != value)
			{
				NotifyPropertyChanging("RememberTimes");
				_rememberTimes = value;
				NotifyPropertyChanged("RememberTimes");
			}
		}
	}

	[Column]
	public DateTime? LastRemeberingDateTime
	{
		get
		{
			return _lastRemeberingDateTime;
		}
		set
		{
			if (!(_lastRemeberingDateTime == value))
			{
				NotifyPropertyChanging("LastRemeberingDateTime");
				_lastRemeberingDateTime = value;
				NotifyPropertyChanged("LastRemeberingDateTime");
			}
		}
	}

	[Column]
	public string OrderRandom
	{
		get
		{
			return _orderRandom;
		}
		set
		{
			if (!(_orderRandom == value))
			{
				NotifyPropertyChanging("OrderRandom");
				_orderRandom = value;
				NotifyPropertyChanged("OrderRandom");
			}
		}
	}
}
