using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace Microsoft.Phone.Controls;

internal static class PhysicsConstants
{
	internal static double GetStopTime(Point initialVelocity)
	{
		double num = Math.Min(Math.Sqrt(((Point)(ref initialVelocity)).X * ((Point)(ref initialVelocity)).X + ((Point)(ref initialVelocity)).Y * ((Point)(ref initialVelocity)).Y), MotionParameters.MaximumSpeed);
		if (MotionParameters.ParkingSpeed >= num)
		{
			return 0.0;
		}
		return Math.Log(MotionParameters.ParkingSpeed / num) / Math.Log(MotionParameters.Friction);
	}

	internal static Point GetStopPoint(Point initialVelocity)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Sqrt(((Point)(ref initialVelocity)).X * ((Point)(ref initialVelocity)).X + ((Point)(ref initialVelocity)).Y * ((Point)(ref initialVelocity)).Y);
		Point initialVelocity2 = initialVelocity;
		if (num > MotionParameters.MaximumSpeed && num > 0.0)
		{
			((Point)(ref initialVelocity2)).X = ((Point)(ref initialVelocity2)).X * (MotionParameters.MaximumSpeed / num);
			((Point)(ref initialVelocity2)).Y = ((Point)(ref initialVelocity2)).Y * (MotionParameters.MaximumSpeed / num);
		}
		double num2 = (Math.Pow(MotionParameters.Friction, GetStopTime(initialVelocity2)) - 1.0) / Math.Log(MotionParameters.Friction);
		return new Point(((Point)(ref initialVelocity2)).X * num2, ((Point)(ref initialVelocity2)).Y * num2);
	}

	internal static IEasingFunction GetEasingFunction(double stopTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ExponentialEase val = new ExponentialEase();
		val.Exponent = stopTime * Math.Log(MotionParameters.Friction);
		((EasingFunctionBase)val).EasingMode = (EasingMode)1;
		return (IEasingFunction)(object)val;
	}
}
