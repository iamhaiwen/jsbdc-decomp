using System;
using System.Windows;

namespace Microsoft.Phone.Controls;

public class PinchGestureEventArgs : MultiTouchGestureEventArgs
{
	public double DistanceRatio
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			double num = Math.Max(MathHelpers.GetDistance(base.GestureOrigin, base.GestureOrigin2), 1.0);
			double num2 = Math.Max(MathHelpers.GetDistance(base.TouchPosition, base.TouchPosition2), 1.0);
			return num2 / num;
		}
	}

	public double TotalAngleDelta
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			Point gestureOrigin = base.GestureOrigin2;
			double x = ((Point)(ref gestureOrigin)).X;
			Point gestureOrigin2 = base.GestureOrigin;
			double deltaX = x - ((Point)(ref gestureOrigin2)).X;
			Point gestureOrigin3 = base.GestureOrigin2;
			double y = ((Point)(ref gestureOrigin3)).Y;
			Point gestureOrigin4 = base.GestureOrigin;
			double angle = MathHelpers.GetAngle(deltaX, y - ((Point)(ref gestureOrigin4)).Y);
			Point touchPosition = base.TouchPosition2;
			double x2 = ((Point)(ref touchPosition)).X;
			Point touchPosition2 = base.TouchPosition;
			double deltaX2 = x2 - ((Point)(ref touchPosition2)).X;
			Point touchPosition3 = base.TouchPosition2;
			double y2 = ((Point)(ref touchPosition3)).Y;
			Point touchPosition4 = base.TouchPosition;
			double angle2 = MathHelpers.GetAngle(deltaX2, y2 - ((Point)(ref touchPosition4)).Y);
			return angle2 - angle;
		}
	}

	internal PinchGestureEventArgs(Point gestureOrigin, Point gestureOrigin2, Point position, Point position2)
		: base(gestureOrigin, gestureOrigin2, position, position2)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	//IL_0003: Unknown result type (might be due to invalid IL or missing references)
	//IL_0004: Unknown result type (might be due to invalid IL or missing references)

}
