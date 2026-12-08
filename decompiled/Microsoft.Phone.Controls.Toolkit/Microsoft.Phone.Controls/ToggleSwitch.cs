using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using Microsoft.Phone.Controls.Primitives;

namespace Microsoft.Phone.Controls;

[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Normal", GroupName = "CommonStates")]
[TemplatePart(Name = "Switch", Type = typeof(ToggleSwitchButton))]
public class ToggleSwitch : ContentControl
{
	private const string CommonStates = "CommonStates";

	private const string NormalState = "Normal";

	private const string DisabledState = "Disabled";

	private const string SwitchPart = "Switch";

	public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register("Header", typeof(object), typeof(ToggleSwitch), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty HeaderTemplateProperty = DependencyProperty.Register("HeaderTemplate", typeof(DataTemplate), typeof(ToggleSwitch), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty SwitchForegroundProperty = DependencyProperty.Register("SwitchForeground", typeof(Brush), typeof(ToggleSwitch), (PropertyMetadata)null);

	public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool?), typeof(ToggleSwitch), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsCheckedChanged)));

	private ToggleSwitchButton _toggleButton;

	private bool _wasContentSet;

	public object Header
	{
		get
		{
			return ((DependencyObject)this).GetValue(HeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderProperty, value);
		}
	}

	public DataTemplate HeaderTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(HeaderTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderTemplateProperty, (object)value);
		}
	}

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

	[TypeConverter(typeof(NullableBoolConverter))]
	public bool? IsChecked
	{
		get
		{
			return (bool?)((DependencyObject)this).GetValue(IsCheckedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsCheckedProperty, (object)value);
		}
	}

	public event EventHandler<RoutedEventArgs> Checked;

	public event EventHandler<RoutedEventArgs> Unchecked;

	public event EventHandler<RoutedEventArgs> Indeterminate;

	public event EventHandler<RoutedEventArgs> Click;

	private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ToggleSwitch toggleSwitch = (ToggleSwitch)(object)d;
		if (toggleSwitch._toggleButton != null)
		{
			((ToggleButton)toggleSwitch._toggleButton).IsChecked = (bool?)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		}
	}

	public ToggleSwitch()
	{
		((Control)this).DefaultStyleKey = typeof(ToggleSwitch);
	}

	private void SetDefaultContent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		Binding val = new Binding("IsChecked");
		val.Source = this;
		val.Converter = (IValueConverter)(object)new OffOnConverter();
		Binding val2 = val;
		((FrameworkElement)this).SetBinding(ContentControl.ContentProperty, val2);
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
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		((ContentControl)this).OnContentChanged(oldContent, newContent);
		_wasContentSet = true;
		if (DesignerProperties.IsInDesignTool && newContent == null && ((FrameworkElement)this).GetBindingExpression(ContentControl.ContentProperty) == null)
		{
			SetDefaultContent();
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		((FrameworkElement)this).OnApplyTemplate();
		if (!_wasContentSet && ((FrameworkElement)this).GetBindingExpression(ContentControl.ContentProperty) == null)
		{
			SetDefaultContent();
		}
		if (_toggleButton != null)
		{
			((ToggleButton)_toggleButton).Checked -= new RoutedEventHandler(OnChecked);
			((ToggleButton)_toggleButton).Unchecked -= new RoutedEventHandler(OnUnchecked);
			((ToggleButton)_toggleButton).Indeterminate -= new RoutedEventHandler(OnIndeterminate);
			((ButtonBase)_toggleButton).Click -= new RoutedEventHandler(OnClick);
		}
		_toggleButton = ((Control)this).GetTemplateChild("Switch") as ToggleSwitchButton;
		if (_toggleButton != null)
		{
			((ToggleButton)_toggleButton).Checked += new RoutedEventHandler(OnChecked);
			((ToggleButton)_toggleButton).Unchecked += new RoutedEventHandler(OnUnchecked);
			((ToggleButton)_toggleButton).Indeterminate += new RoutedEventHandler(OnIndeterminate);
			((ButtonBase)_toggleButton).Click += new RoutedEventHandler(OnClick);
			((ToggleButton)_toggleButton).IsChecked = IsChecked;
		}
		((Control)this).IsEnabledChanged += (DependencyPropertyChangedEventHandler)delegate
		{
			ChangeVisualState(useTransitions: true);
		};
		ChangeVisualState(useTransitions: false);
	}

	private void OnChecked(object sender, RoutedEventArgs e)
	{
		IsChecked = true;
		Microsoft.Phone.Controls.SafeRaise.Raise<RoutedEventArgs>(this.Checked, (object)this, e);
	}

	private void OnUnchecked(object sender, RoutedEventArgs e)
	{
		IsChecked = false;
		Microsoft.Phone.Controls.SafeRaise.Raise<RoutedEventArgs>(this.Unchecked, (object)this, e);
	}

	private void OnIndeterminate(object sender, RoutedEventArgs e)
	{
		IsChecked = null;
		Microsoft.Phone.Controls.SafeRaise.Raise<RoutedEventArgs>(this.Indeterminate, (object)this, e);
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		Microsoft.Phone.Controls.SafeRaise.Raise<RoutedEventArgs>(this.Click, (object)this, e);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{{ToggleSwitch IsChecked={0}, Content={1}}}", new object[2]
		{
			IsChecked,
			((ContentControl)this).Content
		});
	}
}
