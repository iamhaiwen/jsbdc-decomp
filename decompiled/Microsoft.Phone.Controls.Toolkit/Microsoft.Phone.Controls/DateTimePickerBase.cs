using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Navigation;
using Microsoft.Phone.Controls.Primitives;

namespace Microsoft.Phone.Controls;

[TemplatePart(Name = "DateTimeButton", Type = typeof(ButtonBase))]
public class DateTimePickerBase : Control
{
	private const string ButtonPartName = "DateTimeButton";

	private ButtonBase _dateButtonPart;

	private PhoneApplicationFrame _frame;

	private object _frameContentWhenOpened;

	private NavigationInTransition _savedNavigationInTransition;

	private NavigationOutTransition _savedNavigationOutTransition;

	private IDateTimePickerPage _dateTimePickerPage;

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(DateTime?), typeof(DateTimePickerBase), new PropertyMetadata((object)null, new PropertyChangedCallback(OnValueChanged)));

	public static readonly DependencyProperty ValueStringProperty = DependencyProperty.Register("ValueString", typeof(string), typeof(DateTimePickerBase), (PropertyMetadata)null);

	public static readonly DependencyProperty ValueStringFormatProperty = DependencyProperty.Register("ValueStringFormat", typeof(string), typeof(DateTimePickerBase), new PropertyMetadata((object)null, new PropertyChangedCallback(OnValueStringFormatChanged)));

	public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register("Header", typeof(object), typeof(DateTimePickerBase), (PropertyMetadata)null);

	public static readonly DependencyProperty HeaderTemplateProperty = DependencyProperty.Register("HeaderTemplate", typeof(DataTemplate), typeof(DateTimePickerBase), (PropertyMetadata)null);

	public static readonly DependencyProperty PickerPageUriProperty = DependencyProperty.Register("PickerPageUri", typeof(Uri), typeof(DateTimePickerBase), (PropertyMetadata)null);

	[TypeConverter(typeof(TimeTypeConverter))]
	public DateTime? Value
	{
		get
		{
			return (DateTime?)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	public string ValueString
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ValueStringProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ValueStringProperty, (object)value);
		}
	}

	public string ValueStringFormat
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ValueStringFormatProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueStringFormatProperty, (object)value);
		}
	}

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

	public Uri PickerPageUri
	{
		get
		{
			return (Uri)((DependencyObject)this).GetValue(PickerPageUriProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PickerPageUriProperty, (object)value);
		}
	}

	protected virtual string ValueStringFormatFallback => "{0}";

	public event EventHandler<DateTimeValueChangedEventArgs> ValueChanged;

	private static void OnValueChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((DateTimePickerBase)(object)o).OnValueChanged((DateTime?)((DependencyPropertyChangedEventArgs)(ref e)).OldValue, (DateTime?)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnValueChanged(DateTime? oldValue, DateTime? newValue)
	{
		UpdateValueString();
		OnValueChanged(new DateTimeValueChangedEventArgs(oldValue, newValue));
	}

	protected virtual void OnValueChanged(DateTimeValueChangedEventArgs e)
	{
		this.ValueChanged?.Invoke(this, e);
	}

	private static void OnValueStringFormatChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((DateTimePickerBase)(object)o).OnValueStringFormatChanged();
	}

	private void OnValueStringFormatChanged()
	{
		UpdateValueString();
	}

	public override void OnApplyTemplate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		if (_dateButtonPart != null)
		{
			_dateButtonPart.Click -= new RoutedEventHandler(OnDateButtonClick);
		}
		((FrameworkElement)this).OnApplyTemplate();
		ref ButtonBase dateButtonPart = ref _dateButtonPart;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("DateTimeButton");
		dateButtonPart = (ButtonBase)(object)((templateChild is ButtonBase) ? templateChild : null);
		if (_dateButtonPart != null)
		{
			_dateButtonPart.Click += new RoutedEventHandler(OnDateButtonClick);
		}
	}

	private void OnDateButtonClick(object sender, RoutedEventArgs e)
	{
		OpenPickerPage();
	}

	private void UpdateValueString()
	{
		ValueString = string.Format(CultureInfo.CurrentCulture, ValueStringFormat ?? ValueStringFormatFallback, new object[1] { Value });
	}

	private void OpenPickerPage()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		if (null == PickerPageUri)
		{
			throw new ArgumentException("PickerPageUri property must not be null.");
		}
		if (_frame != null)
		{
			return;
		}
		ref PhoneApplicationFrame frame = ref _frame;
		UIElement rootVisual = Application.Current.RootVisual;
		frame = (PhoneApplicationFrame)(object)((rootVisual is PhoneApplicationFrame) ? rootVisual : null);
		if (_frame != null)
		{
			_frameContentWhenOpened = ((ContentControl)_frame).Content;
			object frameContentWhenOpened = _frameContentWhenOpened;
			UIElement val = (UIElement)((frameContentWhenOpened is UIElement) ? frameContentWhenOpened : null);
			if (val != null)
			{
				_savedNavigationInTransition = TransitionService.GetNavigationInTransition(val);
				TransitionService.SetNavigationInTransition(val, null);
				_savedNavigationOutTransition = TransitionService.GetNavigationOutTransition(val);
				TransitionService.SetNavigationOutTransition(val, null);
			}
			((Frame)_frame).Navigated += new NavigatedEventHandler(OnFrameNavigated);
			((Frame)_frame).NavigationStopped += new NavigationStoppedEventHandler(OnFrameNavigationStoppedOrFailed);
			((Frame)_frame).NavigationFailed += new NavigationFailedEventHandler(OnFrameNavigationStoppedOrFailed);
			((Frame)_frame).Navigate(PickerPageUri);
		}
	}

	private void ClosePickerPage()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (_frame != null)
		{
			((Frame)_frame).Navigated -= new NavigatedEventHandler(OnFrameNavigated);
			((Frame)_frame).NavigationStopped -= new NavigationStoppedEventHandler(OnFrameNavigationStoppedOrFailed);
			((Frame)_frame).NavigationFailed -= new NavigationFailedEventHandler(OnFrameNavigationStoppedOrFailed);
			object frameContentWhenOpened = _frameContentWhenOpened;
			UIElement val = (UIElement)((frameContentWhenOpened is UIElement) ? frameContentWhenOpened : null);
			if (val != null)
			{
				TransitionService.SetNavigationInTransition(val, _savedNavigationInTransition);
				_savedNavigationInTransition = null;
				TransitionService.SetNavigationOutTransition(val, _savedNavigationOutTransition);
				_savedNavigationOutTransition = null;
			}
			_frame = null;
			_frameContentWhenOpened = null;
		}
		if (_dateTimePickerPage != null)
		{
			if (_dateTimePickerPage.Value.HasValue)
			{
				Value = _dateTimePickerPage.Value.Value;
			}
			_dateTimePickerPage = null;
		}
	}

	private void OnFrameNavigated(object sender, NavigationEventArgs e)
	{
		if (e.Content == _frameContentWhenOpened)
		{
			ClosePickerPage();
		}
		else if (_dateTimePickerPage == null)
		{
			_dateTimePickerPage = e.Content as IDateTimePickerPage;
			if (_dateTimePickerPage != null)
			{
				_dateTimePickerPage.Value = Value.GetValueOrDefault(DateTime.Now);
			}
		}
	}

	private void OnFrameNavigationStoppedOrFailed(object sender, EventArgs e)
	{
		ClosePickerPage();
	}
}
