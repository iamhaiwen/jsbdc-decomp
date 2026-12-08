using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Phone.Controls;

public class DragStartedGestureEventArgs : GestureEventArgs
{
	public Orientation Direction { get; private set; }

	internal DragStartedGestureEventArgs(Point gestureOrigin, Orientation direction)
		: base(gestureOrigin, gestureOrigin)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Direction = direction;
	}
}
