using System;
using System.Windows;

namespace Microsoft.Phone.Controls;

public static class ContextMenuService
{
	public static readonly DependencyProperty ContextMenuProperty = DependencyProperty.RegisterAttached("ContextMenu", typeof(ContextMenu), typeof(ContextMenuService), new PropertyMetadata((object)null, new PropertyChangedCallback(OnContextMenuChanged)));

	public static ContextMenu GetContextMenu(DependencyObject element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (ContextMenu)element.GetValue(ContextMenuProperty);
	}

	public static void SetContextMenu(DependencyObject element, ContextMenu value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		element.SetValue(ContextMenuProperty, (object)value);
	}

	private static void OnContextMenuChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		FrameworkElement val = (FrameworkElement)(object)((o is FrameworkElement) ? o : null);
		if (val != null)
		{
			if (((DependencyPropertyChangedEventArgs)(ref e)).OldValue is ContextMenu contextMenu)
			{
				contextMenu.Owner = null;
			}
			if (((DependencyPropertyChangedEventArgs)(ref e)).NewValue is ContextMenu contextMenu2)
			{
				contextMenu2.Owner = (DependencyObject)(object)val;
			}
		}
	}
}
