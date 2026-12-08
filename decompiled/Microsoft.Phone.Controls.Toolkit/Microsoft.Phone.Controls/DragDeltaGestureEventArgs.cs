using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Phone.Controls;

public class DragDeltaGestureEventArgs : GestureEventArgs
{
	public double HorizontalChange { get; private set; }

	public double VerticalChange { get; private set; }

	public Orientation Direction { get; private set; }

	internal DragDeltaGestureEventArgs(Point gestureOrigin, Point currentPosition, Point change, Orientation direction)
		: base(gestureOrigin, currentPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		HorizontalChange = ((Point)(ref change)).X;
		VerticalChange = ((Point)(ref change)).Y;
		Direction = direction;
	}
}
