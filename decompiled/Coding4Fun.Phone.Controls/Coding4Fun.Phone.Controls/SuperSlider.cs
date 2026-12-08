using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Coding4Fun.Phone.Controls.Helpers;

namespace Coding4Fun.Phone.Controls;

[TemplateVisualState(Name = "Normal", GroupName = "GroupCommon")]
[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
public class SuperSlider : Control
{
	private const string BackgroundRectangleName = "BackgroundRectangle";

	private const string ProgressRectangleName = "ProgressRectangle";

	private const string BodyName = "Body";

	private const string BarBodyName = "BarBody";

	private bool _isLayoutInit;

	private RoutedPropertyChangedEventHandler<double> m_ValueChanged;

	protected Rectangle BackgroundRectangle;

	protected Rectangle ProgressRectangle;

	private MovementMonitor _monitor;

	public static readonly DependencyProperty BarHeightProperty = DependencyProperty.Register("BarHeight", typeof(double), typeof(SuperSlider), new PropertyMetadata((object)24.0, new PropertyChangedCallback(OnLayoutChanged)));

	public static readonly DependencyProperty BarWidthProperty = DependencyProperty.Register("BarWidth", typeof(double), typeof(SuperSlider), new PropertyMetadata((object)24.0, new PropertyChangedCallback(OnLayoutChanged)));

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(SuperSlider), new PropertyMetadata((object)""));

	public static readonly DependencyProperty ThumbProperty = DependencyProperty.Register("Thumb", typeof(object), typeof(SuperSlider), new PropertyMetadata(new PropertyChangedCallback(OnLayoutChanged)));

	public static readonly DependencyProperty BackgroundSizeProperty = DependencyProperty.Register("BackgroundSize", typeof(double), typeof(SuperSlider), new PropertyMetadata((object)double.NaN, new PropertyChangedCallback(OnLayoutChanged)));

	public static readonly DependencyProperty ProgressSizeProperty = DependencyProperty.Register("ProgressSize", typeof(double), typeof(SuperSlider), new PropertyMetadata((object)double.NaN, new PropertyChangedCallback(OnLayoutChanged)));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(SuperSlider), new PropertyMetadata((object)0.0, new PropertyChangedCallback(OnValueChanged)));

	public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register("Minimum", typeof(double), typeof(SuperSlider), new PropertyMetadata((object)0.0));

	public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register("Maximum", typeof(double), typeof(SuperSlider), new PropertyMetadata((object)10.0));

	public static readonly DependencyProperty StepProperty = DependencyProperty.Register("Step", typeof(double), typeof(SuperSlider), new PropertyMetadata((object)0.0));

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(SuperSlider), new PropertyMetadata((object)(Orientation)1, new PropertyChangedCallback(OnLayoutChanged)));

	public static readonly DependencyProperty FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(SuperSlider), new PropertyMetadata((PropertyChangedCallback)null));

	public double BarHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BarHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BarHeightProperty, (object)value);
		}
	}

	public double BarWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BarWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BarWidthProperty, (object)value);
		}
	}

	public string Title
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TitleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TitleProperty, (object)value);
		}
	}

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

	public double BackgroundSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BackgroundSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BackgroundSizeProperty, (object)value);
		}
	}

	public double ProgressSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ProgressSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ProgressSizeProperty, (object)value);
		}
	}

	public double Value
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	public double Minimum
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MinimumProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimumProperty, (object)value);
		}
	}

	public double Maximum
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MaximumProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaximumProperty, (object)value);
		}
	}

	public double Step
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StepProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StepProperty, (object)value);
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

	public Brush Fill
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillProperty, (object)value);
		}
	}

	public event RoutedPropertyChangedEventHandler<double> ValueChanged
	{
		add
		{
			RoutedPropertyChangedEventHandler<double> val = this.m_ValueChanged;
			RoutedPropertyChangedEventHandler<double> val2;
			do
			{
				val2 = val;
				RoutedPropertyChangedEventHandler<double> value2 = (RoutedPropertyChangedEventHandler<double>)(object)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_ValueChanged, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			RoutedPropertyChangedEventHandler<double> val = this.m_ValueChanged;
			RoutedPropertyChangedEventHandler<double> val2;
			do
			{
				val2 = val;
				RoutedPropertyChangedEventHandler<double> value2 = (RoutedPropertyChangedEventHandler<double>)(object)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_ValueChanged, value2, val2);
			}
			while (val != val2);
		}
	}

	public SuperSlider()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(SuperSlider);
		((Control)this).IsEnabledChanged += new DependencyPropertyChangedEventHandler(SuperSlider_IsEnabledChanged);
		((FrameworkElement)this).Loaded += new RoutedEventHandler(SuperSlider_Loaded);
		((FrameworkElement)this).SizeChanged += new SizeChangedEventHandler(SuperSlider_SizeChanged);
	}

	private void SuperSlider_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		IsEnabledVisualStateUpdate();
	}

	private void SuperSlider_Loaded(object sender, RoutedEventArgs e)
	{
		_isLayoutInit = true;
		AdjustAndUpdateLayout();
		IsEnabledVisualStateUpdate();
	}

	private void SuperSlider_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		AdjustAndUpdateLayout();
	}

	public override void OnApplyTemplate()
	{
		((FrameworkElement)this).OnApplyTemplate();
		ref Rectangle backgroundRectangle = ref BackgroundRectangle;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("BackgroundRectangle");
		backgroundRectangle = (Rectangle)(object)((templateChild is Rectangle) ? templateChild : null);
		ref Rectangle progressRectangle = ref ProgressRectangle;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("ProgressRectangle");
		progressRectangle = (Rectangle)(object)((templateChild2 is Rectangle) ? templateChild2 : null);
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("Body");
		Grid val = (Grid)(object)((templateChild3 is Grid) ? templateChild3 : null);
		if (val != null)
		{
			_monitor = new MovementMonitor();
			_monitor.Movement += _monitor_Movement;
			_monitor.MonitorControl((Panel)(object)val);
		}
		AdjustLayout();
	}

	private void _monitor_Movement(object sender, MovementMonitorEventArgs e)
	{
		UpdateSampleBasedOnManipulation(e.X, e.Y);
	}

	private static void OnValueChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		if (o is SuperSlider superSlider && ((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			superSlider.SyncValueAndPosition((double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue, (double)((DependencyPropertyChangedEventArgs)(ref e)).OldValue);
		}
	}

	private static void OnLayoutChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		if (o is SuperSlider superSlider && ((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			superSlider.AdjustAndUpdateLayout();
		}
	}

	private void UpdateSampleBasedOnManipulation(double x, double y)
	{
		double controlMax = GetControlMax();
		double value = (IsVertical() ? (controlMax - y) : x);
		double num = ControlHelper.CheckBound(value, controlMax);
		double num2 = Minimum;
		if (controlMax != 0.0)
		{
			num2 += (Maximum - Minimum) * (num / controlMax);
		}
		SyncValueAndPosition(num2, Value);
	}

	private double GetControlMax()
	{
		if (!IsVertical())
		{
			return ((FrameworkElement)this).ActualWidth;
		}
		return ((FrameworkElement)this).ActualHeight;
	}

	private void SyncValueAndPosition(double newValue, double oldValue)
	{
		if (!_isLayoutInit)
		{
			return;
		}
		_isLayoutInit = true;
		if (Step > 0.0)
		{
			double num = newValue % Step;
			double num2 = Math.Floor(newValue - num);
			newValue = ((num < Step / 2.0) ? num2 : (num2 + Step));
		}
		newValue = ControlHelper.CheckBound(newValue, Minimum, Maximum);
		if (oldValue != newValue)
		{
			Value = newValue;
			UpdateUserInterface();
			if (this.ValueChanged != null)
			{
				this.ValueChanged.Invoke((object)this, new RoutedPropertyChangedEventArgs<double>(oldValue, Value));
			}
		}
	}

	private void UpdateUserInterface()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		double controlMax = GetControlMax();
		double num = (Value - Minimum) / (Maximum - Minimum) * controlMax;
		bool flag = IsVertical();
		SetSizeBasedOnOrientation((FrameworkElement)(object)ProgressRectangle, flag, num);
		object thumb = Thumb;
		FrameworkElement val = (FrameworkElement)((thumb is FrameworkElement) ? thumb : null);
		if (val != null)
		{
			double num2 = (flag ? val.ActualHeight : val.ActualWidth);
			double num3 = ControlHelper.CheckBound(num - num2 / 2.0, 0.0, controlMax - num2);
			val.Margin = (flag ? new Thickness(0.0, 0.0, 0.0, num3) : new Thickness(num3, 0.0, 0.0, 0.0));
		}
	}

	private void AdjustAndUpdateLayout()
	{
		AdjustLayout();
		UpdateUserInterface();
	}

	private void AdjustLayout()
	{
		if (ProgressRectangle == null || BackgroundRectangle == null)
		{
			return;
		}
		bool flag = IsVertical();
		DependencyObject templateChild = ((Control)this).GetTemplateChild("BarBody");
		Grid val = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		if (val != null)
		{
			if (flag)
			{
				((FrameworkElement)val).Width = BarWidth;
				((FrameworkElement)val).Height = double.NaN;
			}
			else
			{
				((FrameworkElement)val).Width = double.NaN;
				((FrameworkElement)val).Height = BarHeight;
			}
		}
		SetAlignment((FrameworkElement)(object)ProgressRectangle, flag);
		((FrameworkElement)ProgressRectangle).Width = double.NaN;
		((FrameworkElement)ProgressRectangle).Height = double.NaN;
		((FrameworkElement)BackgroundRectangle).Width = double.NaN;
		((FrameworkElement)BackgroundRectangle).Height = double.NaN;
		if (ProgressSize > 0.0)
		{
			SetSizeBasedOnOrientation((FrameworkElement)(object)ProgressRectangle, !flag, ProgressSize);
		}
		if (BackgroundSize > 0.0)
		{
			SetSizeBasedOnOrientation((FrameworkElement)(object)BackgroundRectangle, !flag, BackgroundSize);
		}
		if (Thumb != null)
		{
			object thumb = Thumb;
			SetAlignment((FrameworkElement)((thumb is FrameworkElement) ? thumb : null), flag);
		}
	}

	private void IsEnabledVisualStateUpdate()
	{
		VisualStateManager.GoToState((Control)(object)this, ((Control)this).IsEnabled ? "Normal" : "Disabled", true);
	}

	private static void SetSizeBasedOnOrientation(FrameworkElement control, bool isVert, double offset)
	{
		if (control != null)
		{
			if (isVert)
			{
				control.Height = offset;
			}
			else
			{
				control.Width = offset;
			}
		}
	}

	private bool IsVertical()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Orientation == 0;
	}

	private static void SetAlignment(FrameworkElement control, bool isVert)
	{
		if (control != null)
		{
			control.HorizontalAlignment = (HorizontalAlignment)(isVert ? 3 : 0);
			control.VerticalAlignment = (VerticalAlignment)(isVert ? 2 : 3);
		}
	}
}
