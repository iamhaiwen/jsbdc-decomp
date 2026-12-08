using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using Coding4Fun.Phone.Controls.Helpers;

namespace Coding4Fun.Phone.Controls;

public class ColorPicker : ColorBaseControl
{
	private const string SampleSelectorName = "SampleSelector";

	private const string SelectedHueColorName = "SelectedHueColor";

	private const string ColorSliderName = "ColorSlider";

	private const string BodyName = "Body";

	private bool _fromSliderChange;

	private Point _position;

	protected Grid SampleSelector;

	protected Rectangle SelectedHueColor;

	protected ColorSlider ColorSlider;

	private MovementMonitor _monitor;

	public static readonly DependencyProperty ThumbProperty = DependencyProperty.Register("Thumb", typeof(object), typeof(ColorPicker), new PropertyMetadata((PropertyChangedCallback)null));

	public object Thumb
	{
		get
		{
			return ((DependencyObject)this).GetValue(ThumbProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ThumbProperty, value);
		}
	}

	public ColorPicker()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(ColorPicker);
		((FrameworkElement)this).SizeChanged += new SizeChangedEventHandler(ColorPicker_SizeChanged);
		((Control)this).IsEnabledChanged += new DependencyPropertyChangedEventHandler(ColorSlider_IsEnabledChanged);
		((FrameworkElement)this).Loaded += new RoutedEventHandler(ColorPicker_Loaded);
	}

	private void ColorPicker_Loaded(object sender, RoutedEventArgs e)
	{
		IsEnabledVisualStateUpdate();
	}

	public override void OnApplyTemplate()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		((FrameworkElement)this).OnApplyTemplate();
		ref Grid sampleSelector = ref SampleSelector;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("SampleSelector");
		sampleSelector = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		ref Rectangle selectedHueColor = ref SelectedHueColor;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("SelectedHueColor");
		selectedHueColor = (Rectangle)(object)((templateChild2 is Rectangle) ? templateChild2 : null);
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("Body");
		Grid val = (Grid)(object)((templateChild3 is Grid) ? templateChild3 : null);
		if (val != null)
		{
			_monitor = new MovementMonitor();
			_monitor.Movement += _monitor_Movement;
			_monitor.MonitorControl((Panel)(object)val);
		}
		ColorSlider = ((Control)this).GetTemplateChild("ColorSlider") as ColorSlider;
		if (ColorSlider != null)
		{
			if (Thumb == null)
			{
				Thumb = new ColorSliderThumb();
			}
			ColorSlider.ColorChanged += ColorSlider_ColorChanged;
			if (SelectedHueColor != null)
			{
				Binding val2 = new Binding();
				val2.Source = ColorSlider;
				val2.Path = new PropertyPath("SolidColorBrush", new object[0]);
				Binding val3 = val2;
				((FrameworkElement)SelectedHueColor).SetBinding(Shape.FillProperty, val3);
			}
		}
	}

	private void ColorSlider_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		IsEnabledVisualStateUpdate();
	}

	private void ColorSlider_ColorChanged(object sender, Color color)
	{
		UpdateSample();
	}

	private void ColorPicker_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Color color = base.Color;
		if (((Color)(ref color)).A == 0)
		{
			Color color2 = base.Color;
			if (((Color)(ref color2)).R == 0)
			{
				Color color3 = base.Color;
				if (((Color)(ref color3)).G == 0)
				{
					Color color4 = base.Color;
					if (((Color)(ref color4)).B == 0)
					{
						base.Color = ColorSlider.Color;
						return;
					}
				}
			}
		}
		UpdateLayoutBasedOnColor();
	}

	private void _monitor_Movement(object sender, MovementMonitorEventArgs e)
	{
		((Point)(ref _position)).X = e.X;
		((Point)(ref _position)).Y = e.Y;
		UpdateSample();
	}

	private void UpdateSample()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		_fromSliderChange = true;
		SetSampleLocation();
		float saturation = (float)(((Point)(ref _position)).X / ((FrameworkElement)SelectedHueColor).ActualWidth);
		float value = (float)(1.0 - ((Point)(ref _position)).Y / ((FrameworkElement)SelectedHueColor).ActualHeight);
		ColorChanging(ColorSpace.ConvertHsvToRgb(ColorSlider.Color.GetHue(), saturation, value));
		_fromSliderChange = false;
	}

	private void SetSampleLocation()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		double actualHeight = ((FrameworkElement)SampleSelector).ActualHeight;
		double actualHeight2 = ((FrameworkElement)SelectedHueColor).ActualHeight;
		double actualWidth = ((FrameworkElement)SelectedHueColor).ActualWidth;
		((Point)(ref _position)).X = ControlHelper.CheckBound(((Point)(ref _position)).X, actualWidth);
		((Point)(ref _position)).Y = ControlHelper.CheckBound(((Point)(ref _position)).Y, actualHeight2);
		double value = ((Point)(ref _position)).X - actualHeight;
		double value2 = ((Point)(ref _position)).Y - actualHeight;
		value = ControlHelper.CheckBound(value, actualWidth);
		value2 = ControlHelper.CheckBound(value2, actualHeight2);
		((FrameworkElement)SampleSelector).Margin = new Thickness(value, value2, 0.0, 0.0);
	}

	protected internal override void UpdateLayoutBasedOnColor()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!_fromSliderChange && SelectedHueColor != null)
		{
			base.UpdateLayoutBasedOnColor();
			HSV hSV = base.Color.GetHSV();
			if (ColorSlider != null)
			{
				ColorSlider.Color = ColorSpace.GetColorFromHueValue((int)hSV.Hue);
			}
			((Point)(ref _position)).X = (double)hSV.Saturation * ((FrameworkElement)SelectedHueColor).ActualWidth;
			((Point)(ref _position)).Y = (double)(1f - hSV.Value) * ((FrameworkElement)SelectedHueColor).ActualHeight;
			SetSampleLocation();
		}
	}

	private void IsEnabledVisualStateUpdate()
	{
		VisualStateManager.GoToState((Control)(object)this, ((Control)this).IsEnabled ? "Normal" : "Disabled", true);
	}
}
