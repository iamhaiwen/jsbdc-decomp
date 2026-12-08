using System.Windows.Media;

namespace System.Windows.Controls;

internal sealed class ItemsControlHelper
{
	private Panel _itemsHost;

	private ScrollViewer _scrollHost;

	private ItemsControl ItemsControl { get; set; }

	internal Panel ItemsHost
	{
		get
		{
			if (_itemsHost == null && ItemsControl != null && ItemsControl.ItemContainerGenerator != null)
			{
				DependencyObject val = ItemsControl.ItemContainerGenerator.ContainerFromIndex(0);
				if (val != null)
				{
					ref Panel itemsHost = ref _itemsHost;
					DependencyObject parent = VisualTreeHelper.GetParent(val);
					itemsHost = (Panel)(object)((parent is Panel) ? parent : null);
				}
			}
			return _itemsHost;
		}
	}

	internal ScrollViewer ScrollHost
	{
		get
		{
			if (_scrollHost == null)
			{
				Panel itemsHost = ItemsHost;
				if (itemsHost != null)
				{
					DependencyObject val = (DependencyObject)(object)itemsHost;
					while ((object)val != ItemsControl && val != null)
					{
						ScrollViewer val2 = (ScrollViewer)(object)((val is ScrollViewer) ? val : null);
						if (val2 != null)
						{
							_scrollHost = val2;
							break;
						}
						val = VisualTreeHelper.GetParent(val);
					}
				}
			}
			return _scrollHost;
		}
	}

	internal ItemsControlHelper(ItemsControl control)
	{
		ItemsControl = control;
	}

	internal void OnApplyTemplate()
	{
		_itemsHost = null;
		_scrollHost = null;
	}

	internal static void PrepareContainerForItemOverride(DependencyObject element, Style parentItemContainerStyle)
	{
		Control val = (Control)(object)((element is Control) ? element : null);
		if (parentItemContainerStyle != null && val != null && ((FrameworkElement)val).Style == null)
		{
			((DependencyObject)val).SetValue(FrameworkElement.StyleProperty, (object)parentItemContainerStyle);
		}
	}

	internal void UpdateItemContainerStyle(Style itemContainerStyle)
	{
		if (itemContainerStyle == null)
		{
			return;
		}
		Panel itemsHost = ItemsHost;
		if (itemsHost == null || itemsHost.Children == null)
		{
			return;
		}
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)itemsHost.Children)
		{
			FrameworkElement val = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
			if (val.Style == null)
			{
				val.Style = itemContainerStyle;
			}
		}
	}

	internal void ScrollIntoView(FrameworkElement element)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ScrollViewer scrollHost = ScrollHost;
		if (scrollHost != null)
		{
			GeneralTransform val = null;
			try
			{
				val = ((UIElement)element).TransformToVisual((UIElement)(object)scrollHost);
			}
			catch (ArgumentException)
			{
				return;
			}
			Rect val2 = default(Rect);
			((Rect)(ref val2))._002Ector(val.Transform(default(Point)), val.Transform(new Point(element.ActualWidth, element.ActualHeight)));
			double num = scrollHost.VerticalOffset;
			double num2 = 0.0;
			double viewportHeight = scrollHost.ViewportHeight;
			double bottom = ((Rect)(ref val2)).Bottom;
			if (viewportHeight < bottom)
			{
				num2 = bottom - viewportHeight;
				num += num2;
			}
			double top = ((Rect)(ref val2)).Top;
			if (top - num2 < 0.0)
			{
				num -= num2 - top;
			}
			scrollHost.ScrollToVerticalOffset(num);
			double num3 = scrollHost.HorizontalOffset;
			double num4 = 0.0;
			double viewportWidth = scrollHost.ViewportWidth;
			double right = ((Rect)(ref val2)).Right;
			if (viewportWidth < right)
			{
				num4 = right - viewportWidth;
				num3 += num4;
			}
			double left = ((Rect)(ref val2)).Left;
			if (left - num4 < 0.0)
			{
				num3 -= num4 - left;
			}
			scrollHost.ScrollToHorizontalOffset(num3);
		}
	}
}
