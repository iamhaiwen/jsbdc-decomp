using System;
using System.ComponentModel;

namespace Coding4Fun.Phone.Controls;

public class MetroFlowData : INotifyPropertyChanged
{
	private Uri _imageUri;

	private string _title;

	public Uri ImageUri
	{
		get
		{
			return _imageUri;
		}
		set
		{
			_imageUri = value;
			RaisePropertyChanged("ImageUri");
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
			RaisePropertyChanged("Title");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void RaisePropertyChanged(string propertyName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
