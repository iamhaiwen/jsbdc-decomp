using System;
using System.Windows;
using System.Windows.Media;

namespace Microsoft.Phone.Controls;

public class GestureEventArgs : EventArgs
{
	protected Point GestureOrigin { get; private set; }

	protected Point TouchPosition { get; private set; }

	public object OriginalSource { get; internal set; }

	public bool Handled { get; set; }

	internal GestureEventArgs(Point gestureOrigin, Point position)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		GestureOrigin = gestureOrigin;
		TouchPosition = position;
	}

	public Point GetPosition(UIElement relativeTo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetPosition(relativeTo, TouchPosition);
	}

	protected static Point GetPosition(UIElement relativeTo, Point point)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (relativeTo == null)
		{
			relativeTo = Application.Current.RootVisual;
		}
		if (relativeTo != null)
		{
			GeneralTransform inverse = relativeTo.TransformToVisual((UIElement)null).Inverse;
			return inverse.Transform(point);
		}
		return point;
	}
}
