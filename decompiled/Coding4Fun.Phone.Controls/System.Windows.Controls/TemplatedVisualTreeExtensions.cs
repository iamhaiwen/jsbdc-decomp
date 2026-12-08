using System.Collections.Generic;
using System.Linq;

namespace System.Windows.Controls;

public static class TemplatedVisualTreeExtensions
{
	internal static T GetFirstLogicalChildByType<T>(this FrameworkElement parent, bool applyTemplates) where T : FrameworkElement
	{
		Queue<FrameworkElement> queue = new Queue<FrameworkElement>();
		queue.Enqueue(parent);
		while (queue.Count > 0)
		{
			FrameworkElement val = queue.Dequeue();
			Control val2 = (Control)(object)((val is Control) ? val : null);
			if (applyTemplates && val2 != null)
			{
				val2.ApplyTemplate();
			}
			if (val is T && val != parent)
			{
				return (T)(object)val;
			}
			foreach (FrameworkElement item in ((DependencyObject)(object)val).GetVisualChildren().OfType<FrameworkElement>())
			{
				queue.Enqueue(item);
			}
		}
		return default(T);
	}

	internal static IEnumerable<T> GetLogicalChildrenByType<T>(this FrameworkElement parent, bool applyTemplates) where T : FrameworkElement
	{
		if (applyTemplates && parent is Control)
		{
			((Control)parent).ApplyTemplate();
		}
		Queue<FrameworkElement> queue = new Queue<FrameworkElement>(((DependencyObject)(object)parent).GetVisualChildren().OfType<FrameworkElement>());
		while (queue.Count > 0)
		{
			FrameworkElement element = queue.Dequeue();
			if (applyTemplates && element is Control)
			{
				((Control)element).ApplyTemplate();
			}
			if (element is T)
			{
				yield return (T)(object)element;
			}
			foreach (FrameworkElement item in ((DependencyObject)(object)element).GetVisualChildren().OfType<FrameworkElement>())
			{
				queue.Enqueue(item);
			}
		}
	}
}
