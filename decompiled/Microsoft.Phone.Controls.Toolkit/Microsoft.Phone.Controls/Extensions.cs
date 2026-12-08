using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Microsoft.Phone.Controls;

internal static class Extensions
{
	private const string ExternalAddress = "app://external/";

	public static bool Invert(this Matrix m, out Matrix outputMatrix)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		double num = ((Matrix)(ref m)).M11 * ((Matrix)(ref m)).M22 - ((Matrix)(ref m)).M12 * ((Matrix)(ref m)).M21;
		if (num == 0.0)
		{
			outputMatrix = m;
			return false;
		}
		Matrix val = m;
		((Matrix)(ref m)).M11 = ((Matrix)(ref val)).M22 / num;
		((Matrix)(ref m)).M12 = -1.0 * ((Matrix)(ref val)).M12 / num;
		((Matrix)(ref m)).M21 = -1.0 * ((Matrix)(ref val)).M21 / num;
		((Matrix)(ref m)).M22 = ((Matrix)(ref val)).M11 / num;
		((Matrix)(ref m)).OffsetX = (((Matrix)(ref val)).OffsetY * ((Matrix)(ref val)).M21 - ((Matrix)(ref val)).OffsetX * ((Matrix)(ref val)).M22) / num;
		((Matrix)(ref m)).OffsetY = (((Matrix)(ref val)).OffsetX * ((Matrix)(ref val)).M12 - ((Matrix)(ref val)).OffsetY * ((Matrix)(ref val)).M11) / num;
		outputMatrix = m;
		return true;
	}

	public static bool Contains(this string s, string value, StringComparison comparison)
	{
		return s.IndexOf(value, comparison) >= 0;
	}

	public static bool IsPortrait(this PageOrientation orientation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between I4 and Unknown
		return 1 == (1 & orientation);
	}

	public static bool IsDarkThemeActive(this ResourceDictionary resources)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		return (int)(Visibility)resources[(object)"PhoneDarkThemeVisibility"] == 0;
	}

	public static bool IsExternalNavigation(this Uri uri)
	{
		return "app://external/" == uri.ToString();
	}

	public static void RegisterNotification(this FrameworkElement element, string propertyName, PropertyChangedCallback callback)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		DependencyProperty val = DependencyProperty.RegisterAttached("Notification" + propertyName, typeof(object), typeof(FrameworkElement), new PropertyMetadata(callback));
		Binding val2 = new Binding(propertyName);
		val2.Source = element;
		element.SetBinding(val, val2);
	}
}
