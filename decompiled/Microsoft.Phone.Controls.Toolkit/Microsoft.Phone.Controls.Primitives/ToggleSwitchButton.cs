using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Microsoft.Phone.Controls.Primitives;

[TemplateVisualState(Name = "Checked", GroupName = "CheckStates")]
[TemplatePart(Name = "SwitchThumb", Type = typeof(FrameworkElement))]
[TemplateVisualState(Name = "Normal", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Dragging", GroupName = "CheckStates")]
[TemplateVisualState(Name = "Unchecked", GroupName = "CheckStates")]
[TemplatePart(Name = "SwitchRoot", Type = typeof(Grid))]
[TemplatePart(Name = "SwitchBackground", Type = typeof(UIElement))]
[TemplatePart(Name = "SwitchTrack", Type = typeof(Grid))]
public class ToggleSwitchButton : ToggleButton
{
	private const string CommonStates = "CommonStates";

	private const string NormalState = "Normal";

	private const string DisabledState = "Disabled";

	private const string CheckStates = "CheckStates";

	private const string CheckedState = "Checked";

	private const string DraggingState = "Dragging";

	private const string UncheckedState = "Unchecked";

	private const string SwitchRootPart = "SwitchRoot";

	private const string SwitchBackgroundPart = "SwitchBackground";

	private const string SwitchTrackPart = "SwitchTrack";

	private const string SwitchThumbPart = "SwitchThumb";

	private const double _uncheckedTranslation = 0.0;

	public static readonly DependencyProperty SwitchForegroundProperty = DependencyProperty.Register("SwitchForeground", typeof(Brush), typeof(ToggleSwitchButton), new PropertyMetadata((PropertyChangedCallback)null));

	private TranslateTransform _backgroundTranslation;

	private TranslateTransform _thumbTranslation;

	private Grid _root;

	private Grid _track;

	private FrameworkElement _thumb;

	private double _checkedTranslation;

	private double _dragTranslation;

	private bool _wasDragged;

	private bool _isDragging;

	public Brush SwitchForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(SwitchForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SwitchForegroundProperty, (object)value);
		}
	}

	private double Translation
	{
		get
		{
			if (_backgroundTranslation != null)
			{
				return _backgroundTranslation.X;
			}
			return _thumbTranslation.X;
		}
		set
		{
			if (_backgroundTranslation != null)
			{
				_backgroundTranslation.X = value;
			}
			if (_thumbTranslation != null)
			{
				_thumbTranslation.X = value;
			}
		}
	}

	public ToggleSwitchButton()
	{
		((Control)this).DefaultStyleKey = typeof(ToggleSwitchButton);
	}

	private void ChangeVisualState(bool useTransitions)
	{
		if (((Control)this).IsEnabled)
		{
			VisualStateManager.GoToState((Control)(object)this, "Normal", useTransitions);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Disabled", useTransitions);
		}
		if (_isDragging)
		{
			VisualStateManager.GoToState((Control)(object)this, "Dragging", useTransitions);
		}
		else if (((ToggleButton)this).IsChecked ?? false)
		{
			VisualStateManager.GoToState((Control)(object)this, "Checked", useTransitions);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Unchecked", useTransitions);
		}
	}

	protected override void OnToggle()
	{
		((ToggleButton)this).IsChecked = !(((ToggleButton)this).IsChecked ?? false);
		ChangeVisualState(useTransitions: true);
	}

	public override void OnApplyTemplate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected O, but got Unknown
		if (_track != null)
		{
			((FrameworkElement)_track).SizeChanged -= new SizeChangedEventHandler(OnSizeChanged);
		}
		if (_thumb != null)
		{
			_thumb.SizeChanged -= new SizeChangedEventHandler(OnSizeChanged);
		}
		if (_root != null)
		{
			((UIElement)_root).ManipulationStarted -= OnManipulationStarted;
			((UIElement)_root).ManipulationDelta -= OnManipulationDelta;
			((UIElement)_root).ManipulationCompleted -= OnManipulationCompleted;
		}
		((ToggleButton)this).OnApplyTemplate();
		ref Grid root = ref _root;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("SwitchRoot");
		root = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("SwitchBackground");
		UIElement val = (UIElement)(object)((templateChild2 is UIElement) ? templateChild2 : null);
		_backgroundTranslation = (TranslateTransform)((val == null) ? null : /*isinst with value type is only supported in some contexts*/);
		ref Grid track = ref _track;
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("SwitchTrack");
		track = (Grid)(object)((templateChild3 is Grid) ? templateChild3 : null);
		ref FrameworkElement thumb = ref _thumb;
		DependencyObject templateChild4 = ((Control)this).GetTemplateChild("SwitchThumb");
		thumb = (FrameworkElement)(object)((templateChild4 is Border) ? templateChild4 : null);
		_thumbTranslation = (TranslateTransform)((_thumb == null) ? null : /*isinst with value type is only supported in some contexts*/);
		if (_root != null && _track != null && _thumb != null && (_backgroundTranslation != null || _thumbTranslation != null))
		{
			((UIElement)_root).ManipulationStarted += OnManipulationStarted;
			((UIElement)_root).ManipulationDelta += OnManipulationDelta;
			((UIElement)_root).ManipulationCompleted += OnManipulationCompleted;
			((FrameworkElement)_track).SizeChanged += new SizeChangedEventHandler(OnSizeChanged);
			_thumb.SizeChanged += new SizeChangedEventHandler(OnSizeChanged);
		}
		ChangeVisualState(useTransitions: false);
	}

	private void OnManipulationStarted(object sender, ManipulationStartedEventArgs e)
	{
		e.Handled = true;
		_isDragging = true;
		_dragTranslation = Translation;
		ChangeVisualState(useTransitions: true);
		Translation = _dragTranslation;
	}

	private void OnManipulationDelta(object sender, ManipulationDeltaEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		e.Handled = true;
		Point translation = e.DeltaManipulation.Translation;
		double x = ((Point)(ref translation)).X;
		double num = Math.Abs(x);
		Point translation2 = e.DeltaManipulation.Translation;
		Orientation val = (Orientation)((num >= Math.Abs(((Point)(ref translation2)).Y)) ? 1 : 0);
		if ((int)val == 1 && x != 0.0)
		{
			_wasDragged = true;
			_dragTranslation += x;
			Translation = Math.Max(0.0, Math.Min(_checkedTranslation, _dragTranslation));
		}
	}

	private void OnManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
	{
		e.Handled = true;
		_isDragging = false;
		bool flag = false;
		if (_wasDragged)
		{
			double num = ((((ToggleButton)this).IsChecked ?? false) ? _checkedTranslation : 0.0);
			if (Translation != num)
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			((ButtonBase)this).OnClick();
		}
		_wasDragged = false;
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Grid track = _track;
		RectangleGeometry val = new RectangleGeometry();
		val.Rect = new Rect(0.0, 0.0, ((FrameworkElement)_track).ActualWidth, ((FrameworkElement)_track).ActualHeight);
		((UIElement)track).Clip = (Geometry)(object)val;
		double num = ((FrameworkElement)_track).ActualWidth - _thumb.ActualWidth;
		Thickness margin = _thumb.Margin;
		double num2 = num - ((Thickness)(ref margin)).Left;
		Thickness margin2 = _thumb.Margin;
		_checkedTranslation = num2 - ((Thickness)(ref margin2)).Right;
	}
}
