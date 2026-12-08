using System;
using System.Windows;

namespace Microsoft.Phone.Controls;

public class MultiTouchGestureEventArgs : GestureEventArgs
{
	protected Point GestureOrigin2 { get; private set; }

	protected Point TouchPosition2 { get; private set; }

	internal MultiTouchGestureEventArgs(Point gestureOrigin, Point gestureOrigin2, Point position, Point position2)
		: base(gestureOrigin, position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		GestureOrigin2 = gestureOrigin2;
		TouchPosition2 = position2;
	}

	public Point GetPosition(UIElement relativeTo, int index)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return (Point)(index switch
		{
			0 => GetPosition(relativeTo), 
			1 => GestureEventArgs.GetPosition(relativeTo, TouchPosition2), 
			_ => throw new ArgumentOutOfRangeException("index"), 
		});
	}
}
