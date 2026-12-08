using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Coding4Fun.Phone.Controls.Helpers;

namespace Coding4Fun.Phone.Controls;

public class ColorHexagonPicker : ColorBaseControl
{
	private Rectangle _focusedRectangle;

	private bool _isLoaded;

	private bool _raisedFromRectangleFocusMethod;

	private readonly List<Rectangle> _rectangles = new List<Rectangle>();

	public static readonly DependencyProperty SelectedStrokeColorProperty = DependencyProperty.Register("SelectedStrokeColor", typeof(Color), typeof(ColorHexagonPicker), new PropertyMetadata((object)Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)));

	public static readonly DependencyProperty ColorDarknessStepsProperty = DependencyProperty.Register("ColorDarknessSteps", typeof(int), typeof(ColorHexagonPicker), new PropertyMetadata((object)2, new PropertyChangedCallback(OnLayoutDependentPropertyChanged)));

	public static readonly DependencyProperty ColorBrightnessStepsProperty = DependencyProperty.Register("ColorBrightnessSteps", typeof(int), typeof(ColorHexagonPicker), new PropertyMetadata((object)4, new PropertyChangedCallback(OnLayoutDependentPropertyChanged)));

	public static readonly DependencyProperty GreyScaleStepsProperty = DependencyProperty.Register("GreyScaleSteps", typeof(int), typeof(ColorHexagonPicker), new PropertyMetadata((object)20, new PropertyChangedCallback(OnLayoutDependentPropertyChanged)));

	public static readonly DependencyProperty ColorSizeProperty = DependencyProperty.Register("ColorSize", typeof(double), typeof(ColorHexagonPicker), new PropertyMetadata((object)24.0, new PropertyChangedCallback(OnLayoutDependentPropertyChanged)));

	public static readonly DependencyProperty ColorBodyProperty = DependencyProperty.Register("ColorBody", typeof(object), typeof(ColorHexagonPicker), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty GreyScaleBodyProperty = DependencyProperty.Register("GreyScaleBody", typeof(object), typeof(ColorHexagonPicker), new PropertyMetadata((PropertyChangedCallback)null));

	public Color SelectedStrokeColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(SelectedStrokeColorProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(SelectedStrokeColorProperty, (object)value);
		}
	}

	public int ColorDarknessSteps
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ColorDarknessStepsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColorDarknessStepsProperty, (object)value);
		}
	}

	public int ColorBrightnessSteps
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ColorBrightnessStepsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColorBrightnessStepsProperty, (object)value);
		}
	}

	public int GreyScaleSteps
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(GreyScaleStepsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GreyScaleStepsProperty, (object)value);
		}
	}

	public double ColorSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ColorSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColorSizeProperty, (object)value);
		}
	}

	public object ColorBody
	{
		get
		{
			return ((DependencyObject)this).GetValue(ColorBodyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColorBodyProperty, value);
		}
	}

	public object GreyScaleBody
	{
		get
		{
			return ((DependencyObject)this).GetValue(GreyScaleBodyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GreyScaleBodyProperty, value);
		}
	}

	public ColorHexagonPicker()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(ColorHexagonPicker);
		((FrameworkElement)this).Loaded += new RoutedEventHandler(ColorHexagonPicker_Loaded);
	}

	private void ColorHexagonPicker_Loaded(object sender, RoutedEventArgs e)
	{
		_isLoaded = true;
		GenerateLayout();
	}

	protected internal override void UpdateLayoutBasedOnColor()
	{
		if (!_raisedFromRectangleFocusMethod)
		{
			base.UpdateLayoutBasedOnColor();
			SetFocusedRectangle(_rectangles.Where((Rectangle r) => ((SolidColorBrush)((Shape)r).Fill).Color == base.Color).SingleOrDefault());
		}
	}

	public void GenerateLayout()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		if (!_isLoaded)
		{
			return;
		}
		int num = ColorBrightnessSteps + ColorDarknessSteps;
		GreyScaleBody = null;
		ColorBody = null;
		_rectangles.Clear();
		if (num > 0)
		{
			StackPanel val = new StackPanel();
			for (int i = 0; i < num; i++)
			{
				int items = num + i + 1;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)CreateChildren(items, CalculateOffsetForY(num, i)));
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)CreateChildren(num * 2 + 1, 0.0));
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				int items2 = num + num2 + 1;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)CreateChildren(items2, 0.0 - CalculateOffsetForY(num, num2)));
			}
			ColorBody = val;
		}
		if (GreyScaleSteps <= 0)
		{
			return;
		}
		StackPanel val2 = new StackPanel();
		((FrameworkElement)val2).Margin = new Thickness(0.0, ColorSize, 0.0, 0.0);
		StackPanel val3 = CreateHorizontalStackPanel();
		StackPanel val4 = CreateHorizontalStackPanel();
		int num3 = GreyScaleSteps + 2;
		double num4 = 255.0 / (double)num3;
		for (int j = 0; j <= num3; j++)
		{
			byte b = (byte)(num4 * (double)j);
			Rectangle val5 = CreateRectangle(Color.FromArgb(byte.MaxValue, b, b, b));
			if (j % 2 == 0)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val3).Children).Add((UIElement)(object)val5);
			}
			else
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val5);
			}
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children).Add((UIElement)(object)val3);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children).Add((UIElement)(object)val4);
		GreyScaleBody = val2;
	}

	private double CalculateOffsetForY(int totalSteps, int i)
	{
		return ColorSize * (double)(totalSteps - i - 1);
	}

	private static double CalculateDistance(double x1, double y1)
	{
		return Math.Sqrt(Math.Pow(x1, 2.0) + Math.Pow(y1, 2.0));
	}

	private static double CalculateAngle(double x1, double y1)
	{
		double num = Math.Atan2(y1, x1) * (180.0 / Math.PI);
		if (!(num > 0.0))
		{
			return num + 360.0;
		}
		return num;
	}

	private static StackPanel CreateHorizontalStackPanel()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		StackPanel val = new StackPanel();
		((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)1;
		val.Orientation = (Orientation)1;
		return val;
	}

	private float CalculateStep(int steps, double distance)
	{
		return (float)(distance / ((double)steps * ColorSize));
	}

	private StackPanel CreateChildren(int items, double yOffset)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		StackPanel val = CreateHorizontalStackPanel();
		float num = (float)items / 2f;
		for (int i = 1; i <= items; i++)
		{
			double x = ((double)((float)i - num) - 0.5) * ColorSize;
			double num2 = CalculateDistance(x, yOffset);
			float hue = (float)CalculateAngle(x, yOffset);
			Color color;
			if (ColorSize * (double)ColorBrightnessSteps >= num2)
			{
				color = ColorSpace.ConvertHsvToRgb(hue, CalculateStep(ColorBrightnessSteps, num2), 1f);
			}
			else
			{
				double num3 = (double)(ColorBrightnessSteps + ColorDarknessSteps + 1) * ColorSize;
				num2 = num3 - num2;
				color = ColorSpace.ConvertHsvToRgb(hue, 1f, CalculateStep(ColorDarknessSteps + 1, num2));
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)CreateRectangle(color));
		}
		return val;
	}

	private Rectangle CreateRectangle(Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Rectangle val = new Rectangle();
		((FrameworkElement)val).Width = ColorSize;
		((FrameworkElement)val).Height = ColorSize;
		((Shape)val).StrokeThickness = 3.0;
		((Shape)val).Stroke = (Brush)new SolidColorBrush(color);
		((Shape)val).Fill = (Brush)new SolidColorBrush(color);
		Rectangle val2 = val;
		((UIElement)val2).MouseEnter += new MouseEventHandler(Rectangle_MouseEnter);
		if (base.Color == color)
		{
			SetFocusedRectangle(val2);
		}
		_rectangles.Add(val2);
		return val2;
	}

	private void Rectangle_MouseEnter(object sender, MouseEventArgs e)
	{
		Rectangle val = (Rectangle)((sender is Rectangle) ? sender : null);
		if (val != null)
		{
			SetFocusedRectangle(val);
		}
	}

	private void SetFocusedRectangle(Rectangle rect)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (rect != null)
		{
			((Shape)rect).Stroke = (Brush)new SolidColorBrush(SelectedStrokeColor);
			if (_focusedRectangle != null && _focusedRectangle != rect)
			{
				((Shape)_focusedRectangle).Stroke = ((Shape)_focusedRectangle).Fill;
			}
			_focusedRectangle = rect;
			_raisedFromRectangleFocusMethod = true;
			ColorChanging(((SolidColorBrush)((Shape)rect).Fill).Color);
			_raisedFromRectangleFocusMethod = false;
		}
	}

	private static void OnLayoutDependentPropertyChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		if (o is ColorHexagonPicker colorHexagonPicker && ((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			colorHexagonPicker.GenerateLayout();
		}
	}
}
