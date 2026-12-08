using System;
using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Phone.Controls;

public class FlickGestureEventArgs : GestureEventArgs
{
	private Point _velocity;

	public double HorizontalVelocity => ((Point)(ref _velocity)).X;

	public double VerticalVelocity => ((Point)(ref _velocity)).Y;

	public double Angle => MathHelpers.GetAngle(((Point)(ref _velocity)).X, ((Point)(ref _velocity)).Y);

	public Orientation Direction
	{
		get
		{
			if (Math.Abs(((Point)(ref _velocity)).X) >= Math.Abs(((Point)(ref _velocity)).Y))
			{
				return (Orientation)1;
			}
			return (Orientation)0;
		}
	}

	internal FlickGestureEventArgs(Point hostOrigin, Point velocity)
		: base(hostOrigin, hostOrigin)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		_velocity = velocity;
	}
}
