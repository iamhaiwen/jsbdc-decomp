using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;

namespace System.Windows.Controls;

internal static class VisualTreeExtensions
{
	internal static IEnumerable<DependencyObject> GetVisualChildren(this DependencyObject parent)
	{
		int childCount = VisualTreeHelper.GetChildrenCount(parent);
		for (int counter = 0; counter < childCount; counter++)
		{
			yield return VisualTreeHelper.GetChild(parent, counter);
		}
	}

	internal static IEnumerable<FrameworkElement> GetLogicalChildrenBreadthFirst(this FrameworkElement parent)
	{
		Queue<FrameworkElement> queue = new Queue<FrameworkElement>(((DependencyObject)(object)parent).GetVisualChildren().OfType<FrameworkElement>());
		while (queue.Count > 0)
		{
			FrameworkElement element = queue.Dequeue();
			yield return element;
			foreach (FrameworkElement item in ((DependencyObject)(object)element).GetVisualChildren().OfType<FrameworkElement>())
			{
				queue.Enqueue(item);
			}
		}
	}
}
