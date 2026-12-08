using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Coding4Fun.Phone.Controls.Helpers;

namespace Coding4Fun.Phone.Controls;

public class ColorSlider : ColorBaseControl
{
	private const double HueSelectorSize = 24.0;

	private const string BodyName = "Body";

	private const string SelectedColorName = "SelectedColor";

	private const string SliderName = "Slider";

	private bool _fromSliderChange;

	protected Grid Body;

	protected Rectangle SelectedColor;

	protected SuperSlider Slider;

	public static readonly DependencyProperty ThumbProperty = DependencyProperty.Register("Thumb", typeof(object), typeof(ColorSlider), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty IsColorVisibleProperty = DependencyProperty.Register("IsColorVisible", typeof(bool), typeof(ColorSlider), new PropertyMetadata((object)true, new PropertyChangedCallback(OnIsColorVisibleChanged)));

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(ColorSlider), new PropertyMetadata((object)(Orientation)0, new PropertyChangedCallback(OnOrientationPropertyChanged)));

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

	public bool IsColorVisible
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsColorVisibleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsColorVisibleProperty, (object)value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(OrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OrientationProperty, (object)value);
		}
	}

	public ColorSlider()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(ColorSlider);
		((Control)this).IsEnabledChanged += new DependencyPropertyChangedEventHandler(SuperSlider_IsEnabledChanged);
		((FrameworkElement)this).Loaded += new RoutedEventHandler(ColorSlider_Loaded);
	}

	private void ColorSlider_Loaded(object sender, RoutedEventArgs e)
	{
		IsEnabledVisualStateUpdate();
	}

	public override void OnApplyTemplate()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)this).OnApplyTemplate();
		ref Grid body = ref Body;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("Body");
		body = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		Slider = ((Control)this).GetTemplateChild("Slider") as SuperSlider;
		if (Thumb == null)
		{
			Thumb = new ColorSliderThumb();
		}
		ref Rectangle selectedColor = ref SelectedColor;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("SelectedColor");
		selectedColor = (Rectangle)(object)((templateChild2 is Rectangle) ? templateChild2 : null);
		((FrameworkElement)this).SizeChanged += new SizeChangedEventHandler(UserControl_SizeChanged);
		if (Slider == null)
		{
			return;
		}
		Slider.ValueChanged += Slider_ValueChanged;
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
						base.Color = Color.FromArgb(byte.MaxValue, (byte)6, byte.MaxValue, (byte)0);
						return;
					}
				}
			}
		}
		UpdateLayoutBasedOnColor();
	}

	private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		SetColorFromSlider(e.NewValue);
	}

	private void SetColorFromSlider(double value)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		_fromSliderChange = true;
		ColorChanging(ColorSpace.GetColorFromHueValue((int)value % 360));
		_fromSliderChange = false;
	}

	private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		AdjustLayoutBasedOnOrientation();
	}

	private void SuperSlider_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		IsEnabledVisualStateUpdate();
	}

	private static void OnIsColorVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ColorSlider colorSlider)
		{
			colorSlider.AdjustLayoutBasedOnOrientation();
		}
	}

	private static void OnOrientationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ColorSlider colorSlider)
		{
			colorSlider.AdjustLayoutBasedOnOrientation();
		}
	}

	private void AdjustLayoutBasedOnOrientation()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		if (Body != null && Slider != null && SelectedColor != null)
		{
			bool flag = (int)Orientation == 0;
			((Control)Slider).Background = (Brush)(object)(((Control)this).IsEnabled ? ColorSpace.GetColorGradientBrush(Orientation) : ColorSpace.GetBlackAndWhiteGradientBrush(Orientation));
			((PresentationFrameworkCollection<RowDefinition>)(object)Body.RowDefinitions).Clear();
			((PresentationFrameworkCollection<ColumnDefinition>)(object)Body.ColumnDefinitions).Clear();
			if (flag)
			{
				((PresentationFrameworkCollection<RowDefinition>)(object)Body.RowDefinitions).Add(new RowDefinition());
				((PresentationFrameworkCollection<RowDefinition>)(object)Body.RowDefinitions).Add(new RowDefinition());
			}
			else
			{
				((PresentationFrameworkCollection<ColumnDefinition>)(object)Body.ColumnDefinitions).Add(new ColumnDefinition());
				((PresentationFrameworkCollection<ColumnDefinition>)(object)Body.ColumnDefinitions).Add(new ColumnDefinition());
			}
			FrameworkElement val = (FrameworkElement)Slider.Thumb;
			if (val != null)
			{
				val.Height = (flag ? 24.0 : double.NaN);
				val.Width = (flag ? double.NaN : 24.0);
			}
			((DependencyObject)SelectedColor).SetValue(Grid.RowProperty, (object)(flag ? 1 : 0));
			((DependencyObject)SelectedColor).SetValue(Grid.ColumnProperty, (object)((!flag) ? 1 : 0));
			double actualWidth = ((FrameworkElement)Slider).ActualWidth;
			double actualHeight = ((FrameworkElement)Slider).ActualHeight;
			double num = (flag ? actualWidth : actualHeight);
			Rectangle selectedColor = SelectedColor;
			double height = (((FrameworkElement)SelectedColor).Width = num);
			((FrameworkElement)selectedColor).Height = height;
			if (flag)
			{
				((PresentationFrameworkCollection<RowDefinition>)(object)Body.RowDefinitions)[0].Height = new GridLength(1.0, (GridUnitType)2);
				((PresentationFrameworkCollection<RowDefinition>)(object)Body.RowDefinitions)[1].Height = new GridLength(1.0, (GridUnitType)0);
			}
			else
			{
				((PresentationFrameworkCollection<ColumnDefinition>)(object)Body.ColumnDefinitions)[0].Width = new GridLength(1.0, (GridUnitType)2);
				((PresentationFrameworkCollection<ColumnDefinition>)(object)Body.ColumnDefinitions)[1].Width = new GridLength(1.0, (GridUnitType)0);
			}
			((UIElement)SelectedColor).Visibility = (Visibility)(!IsColorVisible);
		}
	}

	protected internal override void UpdateLayoutBasedOnColor()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!_fromSliderChange)
		{
			base.UpdateLayoutBasedOnColor();
			if (Slider != null)
			{
				Slider.Value = base.Color.GetHue();
			}
		}
	}

	private void IsEnabledVisualStateUpdate()
	{
		VisualStateManager.GoToState((Control)(object)this, ((Control)this).IsEnabled ? "Normal" : "Disabled", true);
	}
}
