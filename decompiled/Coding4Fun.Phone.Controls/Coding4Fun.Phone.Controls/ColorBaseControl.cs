using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Coding4Fun.Phone.Controls;

public abstract class ColorBaseControl : Control
{
	public delegate void ColorChangedHandler(object sender, Color color);

	public static readonly DependencyProperty ColorProperty = DependencyProperty.Register("Color", typeof(Color), typeof(ColorBaseControl), new PropertyMetadata(new PropertyChangedCallback(OnColorChanged)));

	public static readonly DependencyProperty SolidColorBrushProperty = DependencyProperty.Register("SolidColorBrush", typeof(SolidColorBrush), typeof(ColorBaseControl), new PropertyMetadata((PropertyChangedCallback)null));

	public Color Color
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(ColorProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ColorProperty, (object)value);
		}
	}

	public SolidColorBrush SolidColorBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (SolidColorBrush)((DependencyObject)this).GetValue(SolidColorBrushProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(SolidColorBrushProperty, (object)value);
		}
	}

	public event ColorChangedHandler ColorChanged;

	private static void OnColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (d is ColorBaseControl colorBaseControl)
		{
			colorBaseControl.UpdateLayoutBasedOnColor();
			colorBaseControl.SolidColorBrush = new SolidColorBrush((Color)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
	}

	protected internal virtual void UpdateLayoutBasedOnColor()
	{
	}

	protected internal void ColorChanging(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Color = color;
		SolidColorBrush = new SolidColorBrush(Color);
		if (this.ColorChanged != null)
		{
			this.ColorChanged(this, Color);
		}
	}
}
