using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Microsoft.Phone.Controls;

internal static class ItemsControlExtensions
{
	public static T GetParentItemsControl<T>(DependencyObject element) where T : ItemsControl
	{
		DependencyObject parent = VisualTreeHelper.GetParent(element);
		while (!(parent is T) && parent != null)
		{
			parent = VisualTreeHelper.GetParent(parent);
		}
		return (T)(object)parent;
	}

	public static IList<WeakReference> GetItemsInViewPort(ItemsControl list)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		IList<WeakReference> list2 = new List<WeakReference>();
		DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)list, 0);
		ScrollViewer val = (ScrollViewer)(object)((child is ScrollViewer) ? child : null);
		((UIElement)list).UpdateLayout();
		if (val == null)
		{
			return list2;
		}
		int i;
		Rect val4 = default(Rect);
		for (i = 0; i < ((PresentationFrameworkCollection<object>)(object)list.Items).Count; i++)
		{
			FrameworkElement val2 = (FrameworkElement)list.ItemContainerGenerator.ContainerFromIndex(i);
			if (val2 != null)
			{
				GeneralTransform val3 = null;
				try
				{
					val3 = ((UIElement)val2).TransformToVisual((UIElement)(object)val);
				}
				catch (ArgumentException)
				{
					return list2;
				}
				((Rect)(ref val4))._002Ector(val3.Transform(default(Point)), val3.Transform(new Point(val2.ActualWidth, val2.ActualHeight)));
				if (((Rect)(ref val4)).Bottom > 0.0)
				{
					list2.Add(new WeakReference(val2));
					i++;
					break;
				}
			}
		}
		for (; i < ((PresentationFrameworkCollection<object>)(object)list.Items).Count; i++)
		{
			FrameworkElement val2 = (FrameworkElement)list.ItemContainerGenerator.ContainerFromIndex(i);
			GeneralTransform val3 = null;
			try
			{
				val3 = ((UIElement)val2).TransformToVisual((UIElement)(object)val);
			}
			catch (ArgumentException)
			{
				return list2;
			}
			((Rect)(ref val4))._002Ector(val3.Transform(default(Point)), val3.Transform(new Point(val2.ActualWidth, val2.ActualHeight)));
			if (!(((Rect)(ref val4)).Top < ((FrameworkElement)val).ActualHeight))
			{
				break;
			}
			list2.Add(new WeakReference(val2));
		}
		return list2;
	}
}
