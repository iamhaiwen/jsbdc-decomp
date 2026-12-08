using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Coding4Fun.Phone.Controls.Helpers;

public class ColorSpace
{
	private const byte MinValue = 0;

	private const byte MaxValue = byte.MaxValue;

	private const byte DefaultAlphaValue = byte.MaxValue;

	private static readonly Color[] ColorGradients = (Color[])(object)new Color[6]
	{
		Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)0, (byte)0),
		Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)0),
		Color.FromArgb(byte.MaxValue, (byte)0, byte.MaxValue, (byte)0),
		Color.FromArgb(byte.MaxValue, (byte)0, byte.MaxValue, byte.MaxValue),
		Color.FromArgb(byte.MaxValue, (byte)0, (byte)0, byte.MaxValue),
		Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)0, byte.MaxValue)
	};

	private static readonly Color[] BlackAndWhiteGradients = (Color[])(object)new Color[6]
	{
		Color.FromArgb(byte.MaxValue, (byte)76, (byte)76, (byte)76),
		Color.FromArgb(byte.MaxValue, (byte)225, (byte)225, (byte)225),
		Color.FromArgb(byte.MaxValue, (byte)149, (byte)149, (byte)149),
		Color.FromArgb(byte.MaxValue, (byte)178, (byte)178, (byte)178),
		Color.FromArgb(byte.MaxValue, (byte)29, (byte)29, (byte)29),
		Color.FromArgb(byte.MaxValue, (byte)105, (byte)105, (byte)105)
	};

	public static LinearGradientBrush GetColorGradientBrush(Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return CreateGradientBrush(orientation, ColorGradients);
	}

	public static LinearGradientBrush GetBlackAndWhiteGradientBrush(Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return CreateGradientBrush(orientation, BlackAndWhiteGradients);
	}

	private static LinearGradientBrush CreateGradientBrush(Orientation orientation, params Color[] colors)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		LinearGradientBrush val = new LinearGradientBrush();
		float num = 1f / (float)colors.Length;
		for (int i = 0; i < colors.Length; i++)
		{
			GradientStopCollection gradientStops = ((GradientBrush)val).GradientStops;
			GradientStop val2 = new GradientStop();
			val2.Offset = num * (float)i;
			val2.Color = colors[i];
			((PresentationFrameworkCollection<GradientStop>)(object)gradientStops).Add(val2);
		}
		GradientStopCollection gradientStops2 = ((GradientBrush)val).GradientStops;
		GradientStop val3 = new GradientStop();
		val3.Offset = num * (float)colors.Length;
		val3.Color = colors[0];
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops2).Add(val3);
		if ((int)orientation == 0)
		{
			val.StartPoint = new Point(0.0, 1.0);
			val.EndPoint = default(Point);
		}
		else
		{
			val.EndPoint = new Point(1.0, 0.0);
		}
		return val;
	}

	public static Color GetColorFromHueValue(float position)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		position /= 360f;
		position *= (float)(ColorGradients.Length * 255);
		byte b = (byte)(position % 255f);
		byte b2 = (byte)(255 - b);
		return (Color)(((int)position / 255) switch
		{
			0 => Color.FromArgb(byte.MaxValue, byte.MaxValue, b, (byte)0), 
			1 => Color.FromArgb(byte.MaxValue, b2, byte.MaxValue, (byte)0), 
			2 => Color.FromArgb(byte.MaxValue, (byte)0, byte.MaxValue, b), 
			3 => Color.FromArgb(byte.MaxValue, (byte)0, b2, byte.MaxValue), 
			4 => Color.FromArgb(byte.MaxValue, b, (byte)0, byte.MaxValue), 
			5 => Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)0, b2), 
			_ => Colors.Black, 
		});
	}

	public static string GetHexCode(Color c)
	{
		return string.Format("#{0}{1}{2}", ((Color)(ref c)).R.ToString("X2"), ((Color)(ref c)).G.ToString("X2"), ((Color)(ref c)).B.ToString("X2"));
	}

	public static Color ConvertHsvToRgb(float hue, float saturation, float value)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		hue /= 360f;
		if (saturation > 0f)
		{
			if (hue >= 1f)
			{
				hue = 0f;
			}
			hue = 6f * hue;
			int num = (int)Math.Floor(hue);
			byte b = (byte)Math.Round((double)(255f * value) * (1.0 - (double)saturation));
			byte b2 = (byte)Math.Round((double)(255f * value) * (1.0 - (double)(saturation * (hue - (float)num))));
			byte b3 = (byte)Math.Round((double)(255f * value) * (1.0 - (double)saturation * (1.0 - (double)(hue - (float)num))));
			byte b4 = (byte)Math.Round(255f * value);
			return (Color)(num switch
			{
				0 => Color.FromArgb(byte.MaxValue, b4, b3, b), 
				1 => Color.FromArgb(byte.MaxValue, b2, b4, b), 
				2 => Color.FromArgb(byte.MaxValue, b, b4, b3), 
				3 => Color.FromArgb(byte.MaxValue, b, b2, b4), 
				4 => Color.FromArgb(byte.MaxValue, b3, b, b4), 
				5 => Color.FromArgb(byte.MaxValue, b4, b, b2), 
				_ => Color.FromArgb((byte)0, (byte)0, (byte)0, (byte)0), 
			});
		}
		byte b5 = (byte)(value * 255f);
		return Color.FromArgb(byte.MaxValue, b5, b5, b5);
	}
}
