using System.Windows;

namespace Microsoft.Phone.Controls;

public class PinchStartedGestureEventArgs : MultiTouchGestureEventArgs
{
	public double Distance => MathHelpers.GetDistance(base.TouchPosition, base.TouchPosition2);

	public double Angle
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			Point touchPosition = base.TouchPosition2;
			double x = ((Point)(ref touchPosition)).X;
			Point touchPosition2 = base.TouchPosition;
			double deltaX = x - ((Point)(ref touchPosition2)).X;
			Point touchPosition3 = base.TouchPosition2;
			double y = ((Point)(ref touchPosition3)).Y;
			Point touchPosition4 = base.TouchPosition;
			return MathHelpers.GetAngle(deltaX, y - ((Point)(ref touchPosition4)).Y);
		}
	}

	internal PinchStartedGestureEventArgs(Point gestureOrigin, Point gestureOrigin2, Point pinch, Point pinch2)
		: base(gestureOrigin, gestureOrigin2, pinch, pinch2)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	//IL_0003: Unknown result type (might be due to invalid IL or missing references)
	//IL_0004: Unknown result type (might be due to invalid IL or missing references)

}
