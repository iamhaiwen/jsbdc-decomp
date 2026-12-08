using System;
using System.Windows.Media;

namespace Coding4Fun.Phone.Controls.Helpers;

public static class ColorExtentions
{
	private static float Max(float val1, float val2, float val3)
	{
		return Math.Max(Math.Max(val1, val2), val3);
	}

	private static float Min(float val1, float val2, float val3)
	{
		return Math.Min(Math.Min(val1, val2), val3);
	}

	public static float GetHue(this Color color)
	{
		if (((Color)(ref color)).R == ((Color)(ref color)).G && ((Color)(ref color)).G == ((Color)(ref color)).B)
		{
			return 0f;
		}
		float num = (float)(int)((Color)(ref color)).R / 255f;
		float num2 = (float)(int)((Color)(ref color)).G / 255f;
		float num3 = (float)(int)((Color)(ref color)).B / 255f;
		float num4 = Min(num, num2, num3);
		float num5 = Max(num, num2, num3);
		float num6 = num5 - num4;
		float num7 = ((num == num5) ? ((num2 - num3) / num6) : ((num2 != num5) ? (4f + (num - num2) / num6) : (2f + (num3 - num) / num6)));
		num7 *= 60f;
		if (num7 < 0f)
		{
			num7 += 360f;
		}
		return num7;
	}

	public static HSV GetHSV(this Color color)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		return new HSV
		{
			Hue = color.GetHue(),
			Saturation = color.GetSaturation(),
			Value = color.GetValue()
		};
	}

	public static float GetSaturation(this Color color)
	{
		float val = (float)(int)((Color)(ref color)).R / 255f;
		float val2 = (float)(int)((Color)(ref color)).G / 255f;
		float val3 = (float)(int)((Color)(ref color)).B / 255f;
		float num = Min(val, val2, val3);
		float num2 = Max(val, val2, val3);
		if (num2 == num)
		{
			return 0f;
		}
		if (num2 != 0f)
		{
			return 1f - 1f * num / num2;
		}
		return 0f;
	}

	public static float GetValue(this Color color)
	{
		float val = (float)(int)((Color)(ref color)).R / 255f;
		float val2 = (float)(int)((Color)(ref color)).G / 255f;
		float val3 = (float)(int)((Color)(ref color)).B / 255f;
		return Max(val, val2, val3);
	}
}
