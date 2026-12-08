using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Microsoft.Phone.Controls;

[TemplatePart(Name = "LengthIndicator", Type = typeof(TextBlock))]
[TemplateVisualState(Name = "LengthIndicatorVisible", GroupName = "LengthIndicatorStates")]
[TemplateVisualState(Name = "LengthIndicatorHidden", GroupName = "LengthIndicatorStates")]
[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplateVisualState(Name = "ReadOnly", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Focused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Unfocused", GroupName = "FocusStates")]
[TemplatePart(Name = "Text", Type = typeof(TextBox))]
[TemplatePart(Name = "HintContent", Type = typeof(ContentControl))]
public class PhoneTextBox : TextBox
{
	private const string RootGridName = "RootGrid";

	private const string TextBoxName = "Text";

	private const string HintContentName = "HintContent";

	private const string HintBorderName = "HintBorder";

	private const string LengthIndicatorName = "LengthIndicator";

	private const string ActionIconCanvasName = "ActionIconCanvas";

	private const string MeasurementTextBlockName = "MeasurementTextBlock";

	private const string ActionIconBorderName = "ActionIconBorder";

	private const string LengthIndicatorStates = "LengthIndicatorStates";

	private const string LengthIndicatorVisibleState = "LengthIndicatorVisible";

	private const string LengthIndicatorHiddenState = "LengthIndicatorHidden";

	private const string CommonStates = "CommonStates";

	private const string DisabledState = "Disabled";

	private const string ReadOnlyState = "ReadOnly";

	private const string FocusStates = "FocusStates";

	private const string FocusedState = "Focused";

	private const string UnfocusedState = "Unfocused";

	private Grid RootGrid;

	private TextBox TextBox;

	private TextBlock MeasurementTextBlock;

	private Brush ForegroundBrushInactive = (Brush)Application.Current.Resources[(object)"PhoneTextBoxReadOnlyBrush"];

	private Brush ForegroundBrushEdit;

	private ContentControl HintContent;

	private Border HintBorder;

	private TextBlock LengthIndicator;

	private Border ActionIconBorder;

	private bool _ignorePropertyChange;

	private bool _ignoreFocus;

	public static readonly DependencyProperty HintProperty = DependencyProperty.Register("Hint", typeof(string), typeof(PhoneTextBox), new PropertyMetadata(new PropertyChangedCallback(OnHintPropertyChanged)));

	public static readonly DependencyProperty HintStyleProperty = DependencyProperty.Register("HintStyle", typeof(Style), typeof(PhoneTextBox), (PropertyMetadata)null);

	public static readonly DependencyProperty ActualHintVisibilityProperty = DependencyProperty.Register("ActualHintVisibility", typeof(Visibility), typeof(PhoneTextBox), (PropertyMetadata)null);

	public static readonly DependencyProperty LengthIndicatorVisibleProperty = DependencyProperty.Register("LengthIndicatorVisible", typeof(bool), typeof(PhoneTextBox), (PropertyMetadata)null);

	public static readonly DependencyProperty LengthIndicatorThresholdProperty = DependencyProperty.Register("LengthIndicatorThreshold", typeof(int), typeof(PhoneTextBox), new PropertyMetadata(new PropertyChangedCallback(OnLengthIndicatorThresholdChanged)));

	public static readonly DependencyProperty DisplayedMaxLengthProperty = DependencyProperty.Register("DisplayedMaxLength", typeof(int), typeof(PhoneTextBox), new PropertyMetadata(new PropertyChangedCallback(DisplayedMaxLengthChanged)));

	public static readonly DependencyProperty ActionIconProperty = DependencyProperty.Register("ActionIcon", typeof(ImageSource), typeof(PhoneTextBox), new PropertyMetadata(new PropertyChangedCallback(OnActionIconChanged)));

	public static readonly DependencyProperty HidesActionItemWhenEmptyProperty = DependencyProperty.Register("HidesActionItemWhenEmpty", typeof(bool), typeof(PhoneTextBox), new PropertyMetadata((object)false, new PropertyChangedCallback(OnActionIconChanged)));

	public string Hint
	{
		get
		{
			return ((DependencyObject)this).GetValue(HintProperty) as string;
		}
		set
		{
			((DependencyObject)this).SetValue(HintProperty, (object)value);
		}
	}

	public Style HintStyle
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(HintStyleProperty);
			return (Style)((value is Style) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(HintStyleProperty, (object)value);
		}
	}

	public Visibility ActualHintVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ActualHintVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ActualHintVisibilityProperty, (object)value);
		}
	}

	public bool LengthIndicatorVisible
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(LengthIndicatorVisibleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LengthIndicatorVisibleProperty, (object)value);
		}
	}

	public int LengthIndicatorThreshold
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(LengthIndicatorThresholdProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LengthIndicatorThresholdProperty, (object)value);
		}
	}

	public int DisplayedMaxLength
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(DisplayedMaxLengthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DisplayedMaxLengthProperty, (object)value);
		}
	}

	public ImageSource ActionIcon
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(ActionIconProperty);
			return (ImageSource)((value is ImageSource) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(ActionIconProperty, (object)value);
		}
	}

	public bool HidesActionItemWhenEmpty
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(HidesActionItemWhenEmptyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HidesActionItemWhenEmptyProperty, (object)value);
		}
	}

	public event EventHandler ActionIconTapped;

	private static void OnHintPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		if (sender is PhoneTextBox { HintContent: not null } phoneTextBox)
		{
			phoneTextBox.UpdateHintVisibility();
		}
	}

	private void UpdateHintVisibility()
	{
		if (HintContent != null)
		{
			if (string.IsNullOrEmpty(((TextBox)this).Text))
			{
				ActualHintVisibility = (Visibility)0;
				((Control)this).Foreground = ForegroundBrushInactive;
			}
			else
			{
				ActualHintVisibility = (Visibility)1;
			}
		}
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		UpdateHintVisibility();
		((TextBox)this).OnLostFocus(e);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		if (_ignoreFocus)
		{
			_ignoreFocus = false;
			UIElement rootVisual = Application.Current.RootVisual;
			Frame val = (Frame)(object)((rootVisual is Frame) ? rootVisual : null);
			((Control)val).Focus();
			return;
		}
		((Control)this).Foreground = ForegroundBrushEdit;
		if (HintContent != null)
		{
			ActualHintVisibility = (Visibility)1;
		}
		((TextBox)this).OnGotFocus(e);
	}

	private static void OnLengthIndicatorThresholdChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		PhoneTextBox phoneTextBox = sender as PhoneTextBox;
		if (phoneTextBox._ignorePropertyChange)
		{
			phoneTextBox._ignorePropertyChange = false;
		}
		else if (phoneTextBox.LengthIndicatorThreshold < 0)
		{
			phoneTextBox._ignorePropertyChange = true;
			((DependencyObject)phoneTextBox).SetValue(LengthIndicatorThresholdProperty, ((DependencyPropertyChangedEventArgs)(ref args)).OldValue);
			throw new ArgumentOutOfRangeException("LengthIndicatorThreshold", "The length indicator visibility threshold must be greater than zero.");
		}
	}

	private static void DisplayedMaxLengthChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		PhoneTextBox phoneTextBox = sender as PhoneTextBox;
		if (phoneTextBox.DisplayedMaxLength > ((TextBox)phoneTextBox).MaxLength && ((TextBox)phoneTextBox).MaxLength > 0)
		{
			throw new ArgumentOutOfRangeException("DisplayedMaxLength", "The displayed maximum length cannot be greater than the MaxLength.");
		}
	}

	private void UpdateLengthIndicatorVisibility()
	{
		if (RootGrid == null || LengthIndicator == null)
		{
			return;
		}
		bool flag = true;
		if (LengthIndicatorVisible)
		{
			LengthIndicator.Text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
			{
				((TextBox)this).Text.Length,
				(DisplayedMaxLength > 0) ? DisplayedMaxLength : ((TextBox)this).MaxLength
			});
			if (((TextBox)this).Text.Length >= LengthIndicatorThreshold)
			{
				flag = false;
			}
		}
		VisualStateManager.GoToState((Control)(object)this, flag ? "LengthIndicatorHidden" : "LengthIndicatorVisible", false);
	}

	private static void OnActionIconChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		if (sender is PhoneTextBox phoneTextBox)
		{
			phoneTextBox.UpdateActionIconVisibility();
		}
	}

	private void UpdateActionIconVisibility()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (ActionIconBorder == null)
		{
			return;
		}
		if (ActionIcon == null || (HidesActionItemWhenEmpty && string.IsNullOrEmpty(((TextBox)this).Text)))
		{
			((UIElement)ActionIconBorder).Visibility = (Visibility)1;
			HintBorder.Padding = new Thickness(0.0);
			return;
		}
		((UIElement)ActionIconBorder).Visibility = (Visibility)0;
		if ((int)((TextBox)this).TextWrapping != 2)
		{
			HintBorder.Padding = new Thickness(0.0, 0.0, 48.0, 0.0);
		}
	}

	private void OnActionIconTapped(object sender, RoutedEventArgs e)
	{
		_ignoreFocus = true;
		this.ActionIconTapped?.Invoke(sender, (EventArgs)(object)e);
	}

	private void ResizeTextBox()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (ActionIcon != null && (int)((TextBox)this).TextWrapping == 2)
		{
			((FrameworkElement)MeasurementTextBlock).Width = ((FrameworkElement)this).ActualWidth;
			if (((FrameworkElement)MeasurementTextBlock).ActualHeight > ((FrameworkElement)this).ActualHeight - 72.0)
			{
				((FrameworkElement)this).Height = ((FrameworkElement)this).ActualHeight + 72.0;
			}
			else if (((FrameworkElement)this).ActualHeight > ((FrameworkElement)MeasurementTextBlock).ActualHeight + 144.0)
			{
				((FrameworkElement)this).Height = ((FrameworkElement)this).ActualHeight - 72.0;
			}
		}
	}

	public PhoneTextBox()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(PhoneTextBox);
	}

	public override void OnApplyTemplate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		((FrameworkElement)this).OnApplyTemplate();
		if (TextBox != null)
		{
			TextBox.TextChanged -= new TextChangedEventHandler(OnTextChanged);
		}
		if (ActionIconBorder != null)
		{
			((UIElement)ActionIconBorder).MouseLeftButtonDown -= new MouseButtonEventHandler(OnActionIconTapped);
		}
		ref Grid rootGrid = ref RootGrid;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("RootGrid");
		rootGrid = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		ref TextBox textBox = ref TextBox;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("Text");
		textBox = (TextBox)(object)((templateChild2 is TextBox) ? templateChild2 : null);
		ForegroundBrushEdit = ((Control)this).Foreground;
		ref ContentControl hintContent = ref HintContent;
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("HintContent");
		hintContent = (ContentControl)(object)((templateChild3 is ContentControl) ? templateChild3 : null);
		ref Border hintBorder = ref HintBorder;
		DependencyObject templateChild4 = ((Control)this).GetTemplateChild("HintBorder");
		hintBorder = (Border)(object)((templateChild4 is Border) ? templateChild4 : null);
		if (HintContent != null)
		{
			UpdateHintVisibility();
		}
		ref TextBlock lengthIndicator = ref LengthIndicator;
		DependencyObject templateChild5 = ((Control)this).GetTemplateChild("LengthIndicator");
		lengthIndicator = (TextBlock)(object)((templateChild5 is TextBlock) ? templateChild5 : null);
		ref Border actionIconBorder = ref ActionIconBorder;
		DependencyObject templateChild6 = ((Control)this).GetTemplateChild("ActionIconBorder");
		actionIconBorder = (Border)(object)((templateChild6 is Border) ? templateChild6 : null);
		if (RootGrid != null && LengthIndicator != null)
		{
			UpdateLengthIndicatorVisibility();
		}
		if (TextBox != null)
		{
			TextBox.TextChanged += new TextChangedEventHandler(OnTextChanged);
		}
		if (ActionIconBorder != null)
		{
			((UIElement)ActionIconBorder).MouseLeftButtonDown += new MouseButtonEventHandler(OnActionIconTapped);
			UpdateActionIconVisibility();
		}
		ref TextBlock measurementTextBlock = ref MeasurementTextBlock;
		DependencyObject templateChild7 = ((Control)this).GetTemplateChild("MeasurementTextBlock");
		measurementTextBlock = (TextBlock)(object)((templateChild7 is TextBlock) ? templateChild7 : null);
	}

	private void OnTextChanged(object sender, RoutedEventArgs e)
	{
		UpdateLengthIndicatorVisibility();
		UpdateActionIconVisibility();
		UpdateHintVisibility();
		ResizeTextBox();
	}
}
