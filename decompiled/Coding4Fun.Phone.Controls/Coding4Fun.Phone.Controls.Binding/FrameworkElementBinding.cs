using System.Windows;
using System.Windows.Media;

namespace Coding4Fun.Phone.Controls.Binding;

public class FrameworkElementBinding
{
	public static readonly DependencyProperty ClipToBoundsProperty = DependencyProperty.RegisterAttached("ClipToBounds", typeof(bool), typeof(FrameworkElementBinding), new PropertyMetadata((object)false, new PropertyChangedCallback(OnClipToBoundsPropertyChanged)));

	public static bool GetClipToBounds(DependencyObject obj)
	{
		return (bool)obj.GetValue(ClipToBoundsProperty);
	}

	public static void SetClipToBounds(DependencyObject obj, bool value)
	{
		obj.SetValue(ClipToBoundsProperty, (object)value);
	}

	private static void OnClipToBoundsPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		if (((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			HandleClipToBoundsEventAppend(obj, (bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
	}

	private static void HandleClipToBoundsEventAppend(object sender, bool value)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val != null)
		{
			SetClippingBound(val, value);
			if (value)
			{
				val.Loaded += new RoutedEventHandler(ClipToBoundsPropertyChanged);
				val.SizeChanged += new SizeChangedEventHandler(ClipToBoundsPropertyChanged);
			}
			else
			{
				val.Loaded -= new RoutedEventHandler(ClipToBoundsPropertyChanged);
				val.SizeChanged -= new SizeChangedEventHandler(ClipToBoundsPropertyChanged);
			}
		}
	}

	private static void ClipToBoundsPropertyChanged(object sender, RoutedEventArgs e)
	{
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val != null)
		{
			SetClippingBound(val, GetClipToBounds((DependencyObject)(object)val));
		}
	}

	private static void SetClippingBound(FrameworkElement element, bool setClippingBound)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (setClippingBound)
		{
			RectangleGeometry val = new RectangleGeometry();
			val.Rect = new Rect(0.0, 0.0, element.ActualWidth, element.ActualHeight);
			((UIElement)element).Clip = (Geometry)(object)val;
		}
		else
		{
			((UIElement)element).Clip = null;
		}
	}
}
