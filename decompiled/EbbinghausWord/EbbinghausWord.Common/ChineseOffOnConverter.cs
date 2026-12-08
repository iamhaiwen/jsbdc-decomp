using System;
using System.Globalization;
using System.Windows.Data;

namespace EbbinghausWord.Common;

public class ChineseOffOnConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((object)targetType == null)
		{
			throw new ArgumentNullException("targetType");
		}
		if ((object)targetType != typeof(object))
		{
			throw new ArgumentException("targetType");
		}
		if (value is bool? || value == null)
		{
			if ((bool?)value != true)
			{
				return "关";
			}
			return "开";
		}
		throw new ArgumentException("value");
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
