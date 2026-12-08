using System.Windows;
using System.Windows.Media;

namespace Microsoft.Phone.Controls.Primitives;

public class ClipToBounds : DependencyObject
{
	public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(ClipToBounds), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsEnabledPropertyChanged)));

	public static bool GetIsEnabled(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsEnabledProperty);
	}

	public static void SetIsEnabled(DependencyObject obj, bool value)
	{
		obj.SetValue(IsEnabledProperty, (object)value);
	}

	private static void OnIsEnabledPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		FrameworkElement val = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		if (val != null)
		{
			if ((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue)
			{
				val.SizeChanged += new SizeChangedEventHandler(OnSizeChanged);
			}
			else
			{
				val.SizeChanged -= new SizeChangedEventHandler(OnSizeChanged);
			}
		}
	}

	private static void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val != null)
		{
			RectangleGeometry val2 = new RectangleGeometry();
			val2.Rect = new Rect(0.0, 0.0, val.ActualWidth, val.ActualHeight);
			((UIElement)val).Clip = (Geometry)(object)val2;
		}
	}
}
