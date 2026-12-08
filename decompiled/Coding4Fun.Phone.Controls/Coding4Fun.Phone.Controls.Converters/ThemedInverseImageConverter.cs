using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Coding4Fun.Phone.Controls.Converters;

public class ThemedInverseImageConverter : IValueConverter
{
	private static readonly Dictionary<string, BitmapImage> ImageCache = new Dictionary<string, BitmapImage>();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		bool flag = Application.Current.Resources.Contains((object)"PhoneDarkThemeVisibility") && (int)(Visibility)Application.Current.Resources[(object)"PhoneDarkThemeVisibility"] == 0;
		BitmapImage value2 = null;
		if (value is string format)
		{
			string text = string.Format(format, flag ? "light" : "dark");
			if (!ImageCache.TryGetValue(text, out value2))
			{
				value2 = new BitmapImage(new Uri(text, UriKind.Relative));
				ImageCache.Add(text, value2);
			}
		}
		return value2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
