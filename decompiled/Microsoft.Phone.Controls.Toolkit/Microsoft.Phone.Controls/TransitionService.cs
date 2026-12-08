using System;
using System.Windows;

namespace Microsoft.Phone.Controls;

public static class TransitionService
{
	public static readonly DependencyProperty NavigationInTransitionProperty = DependencyProperty.RegisterAttached("NavigationInTransition", typeof(NavigationInTransition), typeof(TransitionService), (PropertyMetadata)null);

	public static readonly DependencyProperty NavigationOutTransitionProperty = DependencyProperty.RegisterAttached("NavigationOutTransition", typeof(NavigationOutTransition), typeof(TransitionService), (PropertyMetadata)null);

	public static NavigationInTransition GetNavigationInTransition(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (NavigationInTransition)((DependencyObject)element).GetValue(NavigationInTransitionProperty);
	}

	public static NavigationOutTransition GetNavigationOutTransition(UIElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (NavigationOutTransition)((DependencyObject)element).GetValue(NavigationOutTransitionProperty);
	}

	public static void SetNavigationInTransition(UIElement element, NavigationInTransition value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(NavigationInTransitionProperty, (object)value);
	}

	public static void SetNavigationOutTransition(UIElement element, NavigationOutTransition value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(NavigationOutTransitionProperty, (object)value);
	}
}
