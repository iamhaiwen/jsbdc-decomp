using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

namespace Microsoft.Phone.Controls;

[TemplateVisualState(Name = "InvalidFocused", GroupName = "ValidationStates")]
[TemplateVisualState(Name = "Valid", GroupName = "ValidationStates")]
[TemplateVisualState(Name = "Unfocused", GroupName = "FocusStates")]
[ContentProperty("ItemsSource")]
[TemplatePart(Name = "Selector", Type = typeof(Selector))]
[TemplatePart(Name = "Text", Type = typeof(TextBox))]
[TemplatePart(Name = "Popup", Type = typeof(Popup))]
[StyleTypedProperty(Property = "TextBoxStyle", StyleTargetType = typeof(TextBox))]
[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(ListBox))]
[TemplateVisualState(Name = "Normal", GroupName = "CommonStates")]
[TemplateVisualState(Name = "MouseOver", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Pressed", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Focused", GroupName = "FocusStates")]
[TemplatePart(Name = "SelectionAdapter", Type = typeof(ISelectionAdapter))]
[TemplateVisualState(Name = "PopupClosed", GroupName = "PopupStates")]
[TemplateVisualState(Name = "PopupOpened", GroupName = "PopupStates")]
[TemplateVisualState(Name = "InvalidUnfocused", GroupName = "ValidationStates")]
public class AutoCompleteBox : Control, IUpdateVisualState
{
	private const string ElementSelectionAdapter = "SelectionAdapter";

	private const string ElementSelector = "Selector";

	private const string ElementPopup = "Popup";

	private const string ElementTextBox = "Text";

	private const string ElementTextBoxStyle = "TextBoxStyle";

	private const string ElementItemContainerStyle = "ItemContainerStyle";

	private List<object> _items;

	private ObservableCollection<object> _view;

	private int _ignoreTextPropertyChange;

	private bool _ignorePropertyChange;

	private bool _ignoreTextSelectionChange;

	private bool _skipSelectedItemTextUpdate;

	private int _textSelectionStart;

	private bool _inputtingText;

	private bool _userCalledPopulate;

	private bool _popupHasOpened;

	private DispatcherTimer _delayTimer;

	private bool _allowWrite;

	private BindingEvaluator<string> _valueBindingEvaluator;

	private WeakEventListener<AutoCompleteBox, object, NotifyCollectionChangedEventArgs> _collectionChangedWeakEventListener;

	public static readonly DependencyProperty MinimumPrefixLengthProperty = DependencyProperty.Register("MinimumPrefixLength", typeof(int), typeof(AutoCompleteBox), new PropertyMetadata((object)1, new PropertyChangedCallback(OnMinimumPrefixLengthPropertyChanged)));

	public static readonly DependencyProperty MinimumPopulateDelayProperty = DependencyProperty.Register("MinimumPopulateDelay", typeof(int), typeof(AutoCompleteBox), new PropertyMetadata(new PropertyChangedCallback(OnMinimumPopulateDelayPropertyChanged)));

	public static readonly DependencyProperty IsTextCompletionEnabledProperty = DependencyProperty.Register("IsTextCompletionEnabled", typeof(bool), typeof(AutoCompleteBox), new PropertyMetadata((object)false, (PropertyChangedCallback)null));

	public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(AutoCompleteBox), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty ItemContainerStyleProperty = DependencyProperty.Register("ItemContainerStyle", typeof(Style), typeof(AutoCompleteBox), new PropertyMetadata((object)null, (PropertyChangedCallback)null));

	public static readonly DependencyProperty TextBoxStyleProperty = DependencyProperty.Register("TextBoxStyle", typeof(Style), typeof(AutoCompleteBox), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MaxDropDownHeightProperty = DependencyProperty.Register("MaxDropDownHeight", typeof(double), typeof(AutoCompleteBox), new PropertyMetadata((object)double.PositiveInfinity, new PropertyChangedCallback(OnMaxDropDownHeightPropertyChanged)));

	public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register("IsDropDownOpen", typeof(bool), typeof(AutoCompleteBox), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsDropDownOpenPropertyChanged)));

	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(IEnumerable), typeof(AutoCompleteBox), new PropertyMetadata(new PropertyChangedCallback(OnItemsSourcePropertyChanged)));

	public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(AutoCompleteBox), new PropertyMetadata(new PropertyChangedCallback(OnSelectedItemPropertyChanged)));

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(AutoCompleteBox), new PropertyMetadata((object)string.Empty, new PropertyChangedCallback(OnTextPropertyChanged)));

	public static readonly DependencyProperty SearchTextProperty = DependencyProperty.Register("SearchText", typeof(string), typeof(AutoCompleteBox), new PropertyMetadata((object)string.Empty, new PropertyChangedCallback(OnSearchTextPropertyChanged)));

	public static readonly DependencyProperty FilterModeProperty = DependencyProperty.Register("FilterMode", typeof(AutoCompleteFilterMode), typeof(AutoCompleteBox), new PropertyMetadata((object)AutoCompleteFilterMode.StartsWith, new PropertyChangedCallback(OnFilterModePropertyChanged)));

	public static readonly DependencyProperty ItemFilterProperty = DependencyProperty.Register("ItemFilter", typeof(AutoCompleteFilterPredicate<object>), typeof(AutoCompleteBox), new PropertyMetadata(new PropertyChangedCallback(OnItemFilterPropertyChanged)));

	public static readonly DependencyProperty TextFilterProperty = DependencyProperty.Register("TextFilter", typeof(AutoCompleteFilterPredicate<string>), typeof(AutoCompleteBox), new PropertyMetadata((object)AutoCompleteSearch.GetFilter(AutoCompleteFilterMode.StartsWith)));

	public static readonly DependencyProperty InputScopeProperty = DependencyProperty.Register("InputScope", typeof(InputScope), typeof(AutoCompleteBox), (PropertyMetadata)null);

	private TextBox _text;

	private ISelectionAdapter _adapter;

	private RoutedEventHandler m_TextChanged;

	private RoutedPropertyChangedEventHandler<bool> m_DropDownOpened;

	private RoutedPropertyChangedEventHandler<bool> m_DropDownClosed;

	private SelectionChangedEventHandler m_SelectionChanged;

	internal InteractionHelper Interaction { get; set; }

	public int MinimumPrefixLength
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(MinimumPrefixLengthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimumPrefixLengthProperty, (object)value);
		}
	}

	public int MinimumPopulateDelay
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(MinimumPopulateDelayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimumPopulateDelayProperty, (object)value);
		}
	}

	public bool IsTextCompletionEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsTextCompletionEnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsTextCompletionEnabledProperty, (object)value);
		}
	}

	public DataTemplate ItemTemplate
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(ItemTemplateProperty);
			return (DataTemplate)((value is DataTemplate) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemTemplateProperty, (object)value);
		}
	}

	public Style ItemContainerStyle
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(ItemContainerStyleProperty);
			return (Style)((value is Style) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemContainerStyleProperty, (object)value);
		}
	}

	public Style TextBoxStyle
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(TextBoxStyleProperty);
			return (Style)((value is Style) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(TextBoxStyleProperty, (object)value);
		}
	}

	public double MaxDropDownHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MaxDropDownHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaxDropDownHeightProperty, (object)value);
		}
	}

	public bool IsDropDownOpen
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsDropDownOpenProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsDropDownOpenProperty, (object)value);
		}
	}

	public IEnumerable ItemsSource
	{
		get
		{
			return ((DependencyObject)this).GetValue(ItemsSourceProperty) as IEnumerable;
		}
		set
		{
			((DependencyObject)this).SetValue(ItemsSourceProperty, (object)value);
		}
	}

	public object SelectedItem
	{
		get
		{
			return ((DependencyObject)this).GetValue(SelectedItemProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedItemProperty, value);
		}
	}

	public string Text
	{
		get
		{
			return ((DependencyObject)this).GetValue(TextProperty) as string;
		}
		set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
		}
	}

	public string SearchText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(SearchTextProperty);
		}
		private set
		{
			try
			{
				_allowWrite = true;
				((DependencyObject)this).SetValue(SearchTextProperty, (object)value);
			}
			finally
			{
				_allowWrite = false;
			}
		}
	}

	public AutoCompleteFilterMode FilterMode
	{
		get
		{
			return (AutoCompleteFilterMode)((DependencyObject)this).GetValue(FilterModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FilterModeProperty, (object)value);
		}
	}

	public AutoCompleteFilterPredicate<object> ItemFilter
	{
		get
		{
			return ((DependencyObject)this).GetValue(ItemFilterProperty) as AutoCompleteFilterPredicate<object>;
		}
		set
		{
			((DependencyObject)this).SetValue(ItemFilterProperty, (object)value);
		}
	}

	public AutoCompleteFilterPredicate<string> TextFilter
	{
		get
		{
			return ((DependencyObject)this).GetValue(TextFilterProperty) as AutoCompleteFilterPredicate<string>;
		}
		set
		{
			((DependencyObject)this).SetValue(TextFilterProperty, (object)value);
		}
	}

	public InputScope InputScope
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (InputScope)((DependencyObject)this).GetValue(InputScopeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InputScopeProperty, (object)value);
		}
	}

	private PopupHelper DropDownPopup { get; set; }

	private static bool IsCompletionEnabled
	{
		get
		{
			if (PhoneHelper.TryGetPhoneApplicationFrame(out var phoneApplicationFrame))
			{
				return phoneApplicationFrame.IsPortrait();
			}
			return false;
		}
	}

	internal TextBox TextBox
	{
		get
		{
			return _text;
		}
		set
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected O, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected O, but got Unknown
			if (_text != null)
			{
				_text.SelectionChanged -= new RoutedEventHandler(OnTextBoxSelectionChanged);
				_text.TextChanged -= new TextChangedEventHandler(OnTextBoxTextChanged);
			}
			_text = value;
			if (_text != null)
			{
				_text.SelectionChanged += new RoutedEventHandler(OnTextBoxSelectionChanged);
				_text.TextChanged += new TextChangedEventHandler(OnTextBoxTextChanged);
				if (Text != null)
				{
					UpdateTextValue(Text);
				}
			}
		}
	}

	protected internal ISelectionAdapter SelectionAdapter
	{
		get
		{
			return _adapter;
		}
		set
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected O, but got Unknown
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected O, but got Unknown
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Expected O, but got Unknown
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Expected O, but got Unknown
			if (_adapter != null)
			{
				_adapter.SelectionChanged -= new SelectionChangedEventHandler(OnAdapterSelectionChanged);
				_adapter.Commit -= new RoutedEventHandler(OnAdapterSelectionComplete);
				_adapter.Cancel -= new RoutedEventHandler(OnAdapterSelectionCanceled);
				_adapter.Cancel -= new RoutedEventHandler(OnAdapterSelectionComplete);
				_adapter.ItemsSource = null;
			}
			_adapter = value;
			if (_adapter != null)
			{
				_adapter.SelectionChanged += new SelectionChangedEventHandler(OnAdapterSelectionChanged);
				_adapter.Commit += new RoutedEventHandler(OnAdapterSelectionComplete);
				_adapter.Cancel += new RoutedEventHandler(OnAdapterSelectionCanceled);
				_adapter.Cancel += new RoutedEventHandler(OnAdapterSelectionComplete);
				_adapter.ItemsSource = _view;
			}
		}
	}

	public Binding ValueMemberBinding
	{
		get
		{
			if (_valueBindingEvaluator == null)
			{
				return null;
			}
			return _valueBindingEvaluator.ValueBinding;
		}
		set
		{
			_valueBindingEvaluator = new BindingEvaluator<string>(value);
		}
	}

	public string ValueMemberPath
	{
		get
		{
			if (ValueMemberBinding == null)
			{
				return null;
			}
			return ValueMemberBinding.Path.Path;
		}
		set
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			ValueMemberBinding = ((value == null) ? ((Binding)null) : new Binding(value));
		}
	}

	public event RoutedEventHandler TextChanged
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_TextChanged;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_TextChanged, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_TextChanged;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_TextChanged, value2, val2);
			}
			while (val != val2);
		}
	}

	public event PopulatingEventHandler Populating;

	public event PopulatedEventHandler Populated;

	public event RoutedPropertyChangingEventHandler<bool> DropDownOpening;

	public event RoutedPropertyChangedEventHandler<bool> DropDownOpened
	{
		add
		{
			RoutedPropertyChangedEventHandler<bool> val = this.m_DropDownOpened;
			RoutedPropertyChangedEventHandler<bool> val2;
			do
			{
				val2 = val;
				RoutedPropertyChangedEventHandler<bool> value2 = (RoutedPropertyChangedEventHandler<bool>)(object)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DropDownOpened, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			RoutedPropertyChangedEventHandler<bool> val = this.m_DropDownOpened;
			RoutedPropertyChangedEventHandler<bool> val2;
			do
			{
				val2 = val;
				RoutedPropertyChangedEventHandler<bool> value2 = (RoutedPropertyChangedEventHandler<bool>)(object)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DropDownOpened, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedPropertyChangingEventHandler<bool> DropDownClosing;

	public event RoutedPropertyChangedEventHandler<bool> DropDownClosed
	{
		add
		{
			RoutedPropertyChangedEventHandler<bool> val = this.m_DropDownClosed;
			RoutedPropertyChangedEventHandler<bool> val2;
			do
			{
				val2 = val;
				RoutedPropertyChangedEventHandler<bool> value2 = (RoutedPropertyChangedEventHandler<bool>)(object)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DropDownClosed, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			RoutedPropertyChangedEventHandler<bool> val = this.m_DropDownClosed;
			RoutedPropertyChangedEventHandler<bool> val2;
			do
			{
				val2 = val;
				RoutedPropertyChangedEventHandler<bool> value2 = (RoutedPropertyChangedEventHandler<bool>)(object)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DropDownClosed, value2, val2);
			}
			while (val != val2);
		}
	}

	public event SelectionChangedEventHandler SelectionChanged
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SelectionChangedEventHandler val = this.m_SelectionChanged;
			SelectionChangedEventHandler val2;
			do
			{
				val2 = val;
				SelectionChangedEventHandler value2 = (SelectionChangedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_SelectionChanged, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SelectionChangedEventHandler val = this.m_SelectionChanged;
			SelectionChangedEventHandler val2;
			do
			{
				val2 = val;
				SelectionChangedEventHandler value2 = (SelectionChangedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_SelectionChanged, value2, val2);
			}
			while (val != val2);
		}
	}

	private static void OnMinimumPrefixLengthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		int num = (int)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		if (num < 0 && num != -1)
		{
			throw new ArgumentOutOfRangeException("MinimumPrefixLength");
		}
	}

	private static void OnMinimumPopulateDelayPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		AutoCompleteBox autoCompleteBox = d as AutoCompleteBox;
		if (autoCompleteBox._ignorePropertyChange)
		{
			autoCompleteBox._ignorePropertyChange = false;
			return;
		}
		int num = (int)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		if (num < 0)
		{
			autoCompleteBox._ignorePropertyChange = true;
			d.SetValue(((DependencyPropertyChangedEventArgs)(ref e)).Property, ((DependencyPropertyChangedEventArgs)(ref e)).OldValue);
		}
		if (autoCompleteBox._delayTimer != null)
		{
			autoCompleteBox._delayTimer.Stop();
			if (num == 0)
			{
				autoCompleteBox._delayTimer = null;
			}
		}
		if (num > 0 && autoCompleteBox._delayTimer == null)
		{
			autoCompleteBox._delayTimer = new DispatcherTimer();
			autoCompleteBox._delayTimer.Tick += autoCompleteBox.PopulateDropDown;
		}
		if (num > 0 && autoCompleteBox._delayTimer != null)
		{
			autoCompleteBox._delayTimer.Interval = TimeSpan.FromMilliseconds(num);
		}
	}

	private static void OnMaxDropDownHeightPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AutoCompleteBox autoCompleteBox = d as AutoCompleteBox;
		if (autoCompleteBox._ignorePropertyChange)
		{
			autoCompleteBox._ignorePropertyChange = false;
			return;
		}
		double num = (double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		if (num < 0.0)
		{
			autoCompleteBox._ignorePropertyChange = true;
			((DependencyObject)autoCompleteBox).SetValue(((DependencyPropertyChangedEventArgs)(ref e)).Property, ((DependencyPropertyChangedEventArgs)(ref e)).OldValue);
		}
		autoCompleteBox.OnMaxDropDownHeightChanged(num);
	}

	private static void OnIsDropDownOpenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AutoCompleteBox autoCompleteBox = d as AutoCompleteBox;
		if (autoCompleteBox._ignorePropertyChange)
		{
			autoCompleteBox._ignorePropertyChange = false;
			return;
		}
		bool oldValue = (bool)((DependencyPropertyChangedEventArgs)(ref e)).OldValue;
		if ((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue)
		{
			autoCompleteBox.TextUpdated(autoCompleteBox.Text, userInitiated: true);
		}
		else
		{
			autoCompleteBox.ClosingDropDown(oldValue);
		}
		autoCompleteBox.UpdateVisualState(useTransitions: true);
	}

	private static void OnItemsSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AutoCompleteBox autoCompleteBox = d as AutoCompleteBox;
		autoCompleteBox.OnItemsSourceChanged((IEnumerable)((DependencyPropertyChangedEventArgs)(ref e)).OldValue, (IEnumerable)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private static void OnSelectedItemPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		AutoCompleteBox autoCompleteBox = d as AutoCompleteBox;
		if (autoCompleteBox._ignorePropertyChange)
		{
			autoCompleteBox._ignorePropertyChange = false;
			return;
		}
		if (autoCompleteBox._skipSelectedItemTextUpdate)
		{
			autoCompleteBox._skipSelectedItemTextUpdate = false;
		}
		else
		{
			autoCompleteBox.OnSelectedItemChanged(((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
		List<object> list = new List<object>();
		if (((DependencyPropertyChangedEventArgs)(ref e)).OldValue != null)
		{
			list.Add(((DependencyPropertyChangedEventArgs)(ref e)).OldValue);
		}
		List<object> list2 = new List<object>();
		if (((DependencyPropertyChangedEventArgs)(ref e)).NewValue != null)
		{
			list2.Add(((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
		autoCompleteBox.OnSelectionChanged(new SelectionChangedEventArgs((IList)list, (IList)list2));
	}

	private void OnSelectedItemChanged(object newItem)
	{
		string value = ((newItem != null) ? FormatValue(newItem, clearDataContext: true) : SearchText);
		UpdateTextValue(value);
		if (TextBox != null && Text != null)
		{
			TextBox.SelectionStart = Text.Length;
		}
	}

	private static void OnTextPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AutoCompleteBox autoCompleteBox = d as AutoCompleteBox;
		autoCompleteBox.TextUpdated((string)((DependencyPropertyChangedEventArgs)(ref e)).NewValue, userInitiated: false);
	}

	private static void OnSearchTextPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AutoCompleteBox autoCompleteBox = d as AutoCompleteBox;
		if (autoCompleteBox._ignorePropertyChange)
		{
			autoCompleteBox._ignorePropertyChange = false;
		}
		else if (!autoCompleteBox._allowWrite)
		{
			autoCompleteBox._ignorePropertyChange = true;
			((DependencyObject)autoCompleteBox).SetValue(((DependencyPropertyChangedEventArgs)(ref e)).Property, ((DependencyPropertyChangedEventArgs)(ref e)).OldValue);
		}
	}

	private static void OnFilterModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AutoCompleteBox autoCompleteBox = d as AutoCompleteBox;
		AutoCompleteFilterMode autoCompleteFilterMode = (AutoCompleteFilterMode)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		if (autoCompleteFilterMode != AutoCompleteFilterMode.Contains && autoCompleteFilterMode != AutoCompleteFilterMode.ContainsCaseSensitive && autoCompleteFilterMode != AutoCompleteFilterMode.ContainsOrdinal && autoCompleteFilterMode != AutoCompleteFilterMode.ContainsOrdinalCaseSensitive && autoCompleteFilterMode != AutoCompleteFilterMode.Custom && autoCompleteFilterMode != AutoCompleteFilterMode.Equals && autoCompleteFilterMode != AutoCompleteFilterMode.EqualsCaseSensitive && autoCompleteFilterMode != AutoCompleteFilterMode.EqualsOrdinal && autoCompleteFilterMode != AutoCompleteFilterMode.EqualsOrdinalCaseSensitive && autoCompleteFilterMode != AutoCompleteFilterMode.None && autoCompleteFilterMode != AutoCompleteFilterMode.StartsWith && autoCompleteFilterMode != AutoCompleteFilterMode.StartsWithCaseSensitive && autoCompleteFilterMode != AutoCompleteFilterMode.StartsWithOrdinal && autoCompleteFilterMode != AutoCompleteFilterMode.StartsWithOrdinalCaseSensitive)
		{
			((DependencyObject)autoCompleteBox).SetValue(((DependencyPropertyChangedEventArgs)(ref e)).Property, ((DependencyPropertyChangedEventArgs)(ref e)).OldValue);
		}
		AutoCompleteFilterMode filterMode = (AutoCompleteFilterMode)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		autoCompleteBox.TextFilter = AutoCompleteSearch.GetFilter(filterMode);
	}

	private static void OnItemFilterPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AutoCompleteBox autoCompleteBox = d as AutoCompleteBox;
		if (!(((DependencyPropertyChangedEventArgs)(ref e)).NewValue is AutoCompleteFilterPredicate<object>))
		{
			autoCompleteBox.FilterMode = AutoCompleteFilterMode.None;
			return;
		}
		autoCompleteBox.FilterMode = AutoCompleteFilterMode.Custom;
		autoCompleteBox.TextFilter = null;
	}

	public AutoCompleteBox()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		RoutedEventHandler val = null;
		RoutedEventHandler val2 = null;
		((Control)this)._002Ector();
		((Control)this).DefaultStyleKey = typeof(AutoCompleteBox);
		if (val == null)
		{
			val = (RoutedEventHandler)delegate
			{
				((Control)this).ApplyTemplate();
			};
		}
		((FrameworkElement)this).Loaded += val;
		if (val2 == null)
		{
			val2 = (RoutedEventHandler)delegate
			{
				if (PhoneHelper.TryGetPhoneApplicationFrame(out var phoneApplicationFrame))
				{
					phoneApplicationFrame.OrientationChanged += delegate
					{
						IsDropDownOpen = false;
					};
				}
			};
		}
		((FrameworkElement)this).Loaded += val2;
		((Control)this).IsEnabledChanged += new DependencyPropertyChangedEventHandler(ControlIsEnabledChanged);
		Interaction = new InteractionHelper((Control)(object)this);
		ClearView();
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Size result = ((FrameworkElement)this).ArrangeOverride(finalSize);
		if (DropDownPopup != null)
		{
			DropDownPopup.Arrange(finalSize);
		}
		return result;
	}

	public override void OnApplyTemplate()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected O, but got Unknown
		if (TextBox != null)
		{
			((UIElement)TextBox).RemoveHandler(UIElement.KeyDownEvent, (Delegate)new KeyEventHandler(OnUIElementKeyDown));
			((UIElement)TextBox).RemoveHandler(UIElement.KeyUpEvent, (Delegate)new KeyEventHandler(OnUIElementKeyUp));
		}
		if (DropDownPopup != null)
		{
			DropDownPopup.Closed -= DropDownPopup_Closed;
			DropDownPopup.FocusChanged -= OnDropDownFocusChanged;
			DropDownPopup.UpdateVisualStates -= OnDropDownPopupUpdateVisualStates;
			DropDownPopup.BeforeOnApplyTemplate();
			DropDownPopup = null;
		}
		((FrameworkElement)this).OnApplyTemplate();
		DependencyObject templateChild = ((Control)this).GetTemplateChild("Popup");
		Popup val = (Popup)(object)((templateChild is Popup) ? templateChild : null);
		if (val != null)
		{
			DropDownPopup = new PopupHelper((Control)(object)this, val);
			DropDownPopup.MaxDropDownHeight = MaxDropDownHeight;
			DropDownPopup.AfterOnApplyTemplate();
			DropDownPopup.Closed += DropDownPopup_Closed;
			DropDownPopup.FocusChanged += OnDropDownFocusChanged;
			DropDownPopup.UpdateVisualStates += OnDropDownPopupUpdateVisualStates;
		}
		SelectionAdapter = GetSelectionAdapterPart();
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("Text");
		TextBox = (TextBox)(object)((templateChild2 is TextBox) ? templateChild2 : null);
		if (TextBox != null)
		{
			((UIElement)TextBox).AddHandler(UIElement.KeyDownEvent, (Delegate)new KeyEventHandler(OnUIElementKeyDown), true);
			((UIElement)TextBox).AddHandler(UIElement.KeyUpEvent, (Delegate)new KeyEventHandler(OnUIElementKeyUp), true);
		}
		Interaction.OnApplyTemplateBase();
		if (IsDropDownOpen && DropDownPopup != null && !DropDownPopup.IsOpen)
		{
			OpeningDropDown(oldValue: false);
		}
	}

	private void OnDropDownPopupUpdateVisualStates(object sender, EventArgs e)
	{
		UpdateVisualState(useTransitions: true);
	}

	private void OnDropDownFocusChanged(object sender, EventArgs e)
	{
		FocusChanged(HasFocus());
	}

	private void ClosingDropDown(bool oldValue)
	{
		bool flag = false;
		if (DropDownPopup != null)
		{
			flag = DropDownPopup.UsesClosingVisualState;
		}
		RoutedPropertyChangingEventArgs<bool> e = new RoutedPropertyChangingEventArgs<bool>(IsDropDownOpenProperty, oldValue, newValue: false, isCancelable: true);
		OnDropDownClosing(e);
		if (_view == null || _view.Count == 0)
		{
			flag = false;
		}
		if (e.Cancel)
		{
			_ignorePropertyChange = true;
			((DependencyObject)this).SetValue(IsDropDownOpenProperty, (object)oldValue);
		}
		else if (!flag)
		{
			CloseDropDown(oldValue, newValue: false);
		}
		UpdateVisualState(useTransitions: true);
	}

	private void OpeningDropDown(bool oldValue)
	{
		if (IsCompletionEnabled)
		{
			RoutedPropertyChangingEventArgs<bool> e = new RoutedPropertyChangingEventArgs<bool>(IsDropDownOpenProperty, oldValue, newValue: true, isCancelable: true);
			OnDropDownOpening(e);
			if (e.Cancel)
			{
				_ignorePropertyChange = true;
				((DependencyObject)this).SetValue(IsDropDownOpenProperty, (object)oldValue);
			}
			else
			{
				OpenDropDown(oldValue, newValue: true);
			}
			UpdateVisualState(useTransitions: true);
		}
	}

	private void DropDownPopup_Closed(object sender, EventArgs e)
	{
		if (IsDropDownOpen)
		{
			IsDropDownOpen = false;
		}
		if (_popupHasOpened)
		{
			OnDropDownClosed(new RoutedPropertyChangedEventArgs<bool>(true, false));
		}
	}

	private void FocusChanged(bool hasFocus)
	{
		if (hasFocus)
		{
			if (TextBox != null && TextBox.SelectionLength == 0)
			{
				((Control)TextBox).Focus();
			}
		}
		else
		{
			IsDropDownOpen = false;
			_userCalledPopulate = false;
		}
	}

	protected bool HasFocus()
	{
		object focusedElement = FocusManager.GetFocusedElement();
		DependencyObject val = (DependencyObject)((focusedElement is DependencyObject) ? focusedElement : null);
		while (val != null)
		{
			if (object.ReferenceEquals(val, this))
			{
				return true;
			}
			DependencyObject parent = VisualTreeHelper.GetParent(val);
			if (parent == null)
			{
				FrameworkElement val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
				if (val2 != null)
				{
					parent = val2.Parent;
				}
			}
			val = parent;
		}
		return false;
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		((Control)this).OnGotFocus(e);
		FocusChanged(HasFocus());
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		((Control)this).OnLostFocus(e);
		FocusChanged(HasFocus());
	}

	private void ControlIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!(bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue)
		{
			IsDropDownOpen = false;
		}
	}

	protected virtual ISelectionAdapter GetSelectionAdapterPart()
	{
		ISelectionAdapter selectionAdapter = null;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("Selector");
		Selector val = (Selector)(object)((templateChild is Selector) ? templateChild : null);
		if (val != null)
		{
			selectionAdapter = val as ISelectionAdapter;
			if (selectionAdapter == null)
			{
				selectionAdapter = new SelectorSelectionAdapter(val);
			}
		}
		if (selectionAdapter == null)
		{
			selectionAdapter = ((Control)this).GetTemplateChild("SelectionAdapter") as ISelectionAdapter;
		}
		return selectionAdapter;
	}

	private void PopulateDropDown(object sender, EventArgs e)
	{
		if (_delayTimer != null)
		{
			_delayTimer.Stop();
		}
		SearchText = Text;
		PopulatingEventArgs e2 = new PopulatingEventArgs(SearchText);
		OnPopulating(e2);
		if (!e2.Cancel)
		{
			PopulateComplete();
		}
	}

	protected virtual void OnPopulating(PopulatingEventArgs e)
	{
		this.Populating?.Invoke(this, e);
	}

	protected virtual void OnPopulated(PopulatedEventArgs e)
	{
		this.Populated?.Invoke(this, e);
	}

	protected virtual void OnSelectionChanged(SelectionChangedEventArgs e)
	{
		SelectionChangedEventHandler selectionChanged = this.SelectionChanged;
		if (selectionChanged != null)
		{
			selectionChanged.Invoke((object)this, e);
		}
	}

	protected virtual void OnDropDownOpening(RoutedPropertyChangingEventArgs<bool> e)
	{
		this.DropDownOpening?.Invoke(this, e);
	}

	protected virtual void OnDropDownOpened(RoutedPropertyChangedEventArgs<bool> e)
	{
		this.DropDownOpened?.Invoke((object)this, e);
	}

	protected virtual void OnDropDownClosing(RoutedPropertyChangingEventArgs<bool> e)
	{
		this.DropDownClosing?.Invoke(this, e);
	}

	protected virtual void OnDropDownClosed(RoutedPropertyChangedEventArgs<bool> e)
	{
		this.DropDownClosed?.Invoke((object)this, e);
	}

	private string FormatValue(object value, bool clearDataContext)
	{
		string result = FormatValue(value);
		if (clearDataContext && _valueBindingEvaluator != null)
		{
			_valueBindingEvaluator.ClearDataContext();
		}
		return result;
	}

	protected virtual string FormatValue(object value)
	{
		if (_valueBindingEvaluator != null)
		{
			return _valueBindingEvaluator.GetDynamicValue(value) ?? string.Empty;
		}
		if (value != null)
		{
			return value.ToString();
		}
		return string.Empty;
	}

	protected virtual void OnTextChanged(RoutedEventArgs e)
	{
		RoutedEventHandler textChanged = this.TextChanged;
		if (textChanged != null)
		{
			textChanged.Invoke((object)this, e);
		}
	}

	private void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
	{
		TextUpdated(_text.Text, userInitiated: true);
	}

	private void OnTextBoxSelectionChanged(object sender, RoutedEventArgs e)
	{
		if (!_ignoreTextSelectionChange && !_inputtingText)
		{
			_textSelectionStart = _text.SelectionStart;
		}
	}

	private void OnUIElementKeyDown(object sender, KeyEventArgs e)
	{
		_inputtingText = true;
	}

	private void OnUIElementKeyUp(object sender, KeyEventArgs e)
	{
		_inputtingText = false;
	}

	private void UpdateTextValue(string value)
	{
		UpdateTextValue(value, null);
	}

	private void UpdateTextValue(string value, bool? userInitiated)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		if ((!userInitiated.HasValue || userInitiated == true) && Text != value)
		{
			_ignoreTextPropertyChange++;
			Text = value;
			OnTextChanged(new RoutedEventArgs());
		}
		if ((!userInitiated.HasValue || userInitiated == false) && TextBox != null && TextBox.Text != value)
		{
			_ignoreTextPropertyChange++;
			TextBox.Text = value ?? string.Empty;
			if (Text == value || Text == null)
			{
				OnTextChanged(new RoutedEventArgs());
			}
		}
	}

	private void TextUpdated(string newText, bool userInitiated)
	{
		if (_ignoreTextPropertyChange > 0)
		{
			_ignoreTextPropertyChange--;
			return;
		}
		if (newText == null)
		{
			newText = string.Empty;
		}
		if (IsTextCompletionEnabled && TextBox != null && TextBox.SelectionLength > 0 && TextBox.SelectionStart != TextBox.Text.Length)
		{
			return;
		}
		bool flag = newText.Length >= MinimumPrefixLength && MinimumPrefixLength >= 0;
		_userCalledPopulate = flag && userInitiated;
		UpdateTextValue(newText, userInitiated);
		if (flag)
		{
			_ignoreTextSelectionChange = true;
			if (_delayTimer != null)
			{
				_delayTimer.Start();
			}
			else
			{
				PopulateDropDown(this, EventArgs.Empty);
			}
			return;
		}
		SearchText = string.Empty;
		if (SelectedItem != null)
		{
			_skipSelectedItemTextUpdate = true;
		}
		SelectedItem = null;
		if (IsDropDownOpen)
		{
			IsDropDownOpen = false;
		}
	}

	public void PopulateComplete()
	{
		RefreshView();
		PopulatedEventArgs e = new PopulatedEventArgs(new ReadOnlyCollection<object>(_view));
		OnPopulated(e);
		if (SelectionAdapter != null && SelectionAdapter.ItemsSource != _view)
		{
			SelectionAdapter.ItemsSource = _view;
		}
		bool flag = _userCalledPopulate && _view.Count > 0;
		if (flag != IsDropDownOpen)
		{
			_ignorePropertyChange = true;
			IsDropDownOpen = flag;
		}
		if (IsDropDownOpen)
		{
			OpeningDropDown(oldValue: false);
			if (DropDownPopup != null)
			{
				DropDownPopup.Arrange(null);
			}
		}
		else
		{
			ClosingDropDown(oldValue: true);
		}
		UpdateTextCompletion(_userCalledPopulate);
	}

	private void UpdateTextCompletion(bool userInitiated)
	{
		object obj = null;
		string text = Text;
		if (_view.Count > 0)
		{
			if (IsTextCompletionEnabled && TextBox != null && userInitiated)
			{
				int length = TextBox.Text.Length;
				int selectionStart = TextBox.SelectionStart;
				if (selectionStart == text.Length && selectionStart > _textSelectionStart)
				{
					object obj2 = ((FilterMode == AutoCompleteFilterMode.StartsWith || FilterMode == AutoCompleteFilterMode.StartsWithCaseSensitive) ? _view[0] : TryGetMatch(text, _view, AutoCompleteSearch.GetFilter(AutoCompleteFilterMode.StartsWith)));
					if (obj2 != null)
					{
						obj = obj2;
						string text2 = FormatValue(obj2, clearDataContext: true);
						int length2 = Math.Min(text2.Length, Text.Length);
						if (AutoCompleteSearch.Equals(Text.Substring(0, length2), text2.Substring(0, length2)))
						{
							UpdateTextValue(text2);
							TextBox.SelectionStart = length;
							TextBox.SelectionLength = text2.Length - length;
						}
					}
				}
			}
			else
			{
				obj = TryGetMatch(text, _view, AutoCompleteSearch.GetFilter(AutoCompleteFilterMode.EqualsCaseSensitive));
			}
		}
		if (SelectedItem != obj)
		{
			_skipSelectedItemTextUpdate = true;
		}
		SelectedItem = obj;
		if (_ignoreTextSelectionChange)
		{
			_ignoreTextSelectionChange = false;
			if (TextBox != null && !_inputtingText)
			{
				_textSelectionStart = TextBox.SelectionStart;
			}
		}
	}

	private object TryGetMatch(string searchText, ObservableCollection<object> view, AutoCompleteFilterPredicate<string> predicate)
	{
		if (view != null && view.Count > 0)
		{
			foreach (object item in view)
			{
				if (predicate(searchText, FormatValue(item)))
				{
					return item;
				}
			}
		}
		return null;
	}

	private void ClearView()
	{
		if (_view == null)
		{
			_view = new ObservableCollection<object>();
		}
		else
		{
			_view.Clear();
		}
	}

	private void RefreshView()
	{
		if (_items == null)
		{
			ClearView();
			return;
		}
		string search = Text ?? string.Empty;
		bool flag = TextFilter != null;
		bool flag2 = FilterMode == AutoCompleteFilterMode.Custom && TextFilter == null;
		int num = 0;
		int num2 = _view.Count;
		List<object> items = _items;
		foreach (object item in items)
		{
			bool flag3 = !flag && !flag2;
			if (!flag3)
			{
				flag3 = (flag ? TextFilter(search, FormatValue(item)) : ItemFilter(search, item));
			}
			if (num2 > num && flag3 && _view[num] == item)
			{
				num++;
			}
			else if (flag3)
			{
				if (num2 > num && _view[num] != item)
				{
					_view.RemoveAt(num);
					_view.Insert(num, item);
					num++;
					continue;
				}
				if (num == num2)
				{
					_view.Add(item);
				}
				else
				{
					_view.Insert(num, item);
				}
				num++;
				num2++;
			}
			else if (num2 > num && _view[num] == item)
			{
				_view.RemoveAt(num);
				num2--;
			}
		}
		if (_valueBindingEvaluator != null)
		{
			_valueBindingEvaluator.ClearDataContext();
		}
	}

	private void OnItemsSourceChanged(IEnumerable oldValue, IEnumerable newValue)
	{
		if (oldValue is INotifyCollectionChanged && _collectionChangedWeakEventListener != null)
		{
			_collectionChangedWeakEventListener.Detach();
			_collectionChangedWeakEventListener = null;
		}
		INotifyCollectionChanged newValueINotifyCollectionChanged = newValue as INotifyCollectionChanged;
		if (newValueINotifyCollectionChanged != null)
		{
			_collectionChangedWeakEventListener = new WeakEventListener<AutoCompleteBox, object, NotifyCollectionChangedEventArgs>(this);
			_collectionChangedWeakEventListener.OnEventAction = delegate(AutoCompleteBox instance, object source, NotifyCollectionChangedEventArgs eventArgs)
			{
				instance.ItemsSourceCollectionChanged(source, eventArgs);
			};
			_collectionChangedWeakEventListener.OnDetachAction = delegate(WeakEventListener<AutoCompleteBox, object, NotifyCollectionChangedEventArgs> weakEventListener)
			{
				newValueINotifyCollectionChanged.CollectionChanged -= weakEventListener.OnEvent;
			};
			newValueINotifyCollectionChanged.CollectionChanged += _collectionChangedWeakEventListener.OnEvent;
		}
		_items = ((newValue == null) ? null : new List<object>(newValue.Cast<object>().ToList()));
		ClearView();
		if (SelectionAdapter != null && SelectionAdapter.ItemsSource != _view)
		{
			SelectionAdapter.ItemsSource = _view;
		}
		if (IsDropDownOpen)
		{
			RefreshView();
		}
	}

	private void ItemsSourceCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Remove && e.OldItems != null)
		{
			for (int i = 0; i < e.OldItems.Count; i++)
			{
				_items.RemoveAt(e.OldStartingIndex);
			}
		}
		if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems != null && _items.Count >= e.NewStartingIndex)
		{
			for (int j = 0; j < e.NewItems.Count; j++)
			{
				_items.Insert(e.NewStartingIndex + j, e.NewItems[j]);
			}
		}
		if (e.Action == NotifyCollectionChangedAction.Replace && e.NewItems != null && e.OldItems != null)
		{
			for (int k = 0; k < e.NewItems.Count; k++)
			{
				_items[e.NewStartingIndex] = e.NewItems[k];
			}
		}
		if (e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Replace)
		{
			for (int l = 0; l < e.OldItems.Count; l++)
			{
				_view.Remove(e.OldItems[l]);
			}
		}
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			ClearView();
			if (ItemsSource != null)
			{
				_items = new List<object>(ItemsSource.Cast<object>().ToList());
			}
		}
		RefreshView();
	}

	private void OnAdapterSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		SelectedItem = _adapter.SelectedItem;
	}

	private void OnAdapterSelectionComplete(object sender, RoutedEventArgs e)
	{
		IsDropDownOpen = false;
		UpdateTextCompletion(userInitiated: false);
		if (TextBox != null)
		{
			TextBox.Select(TextBox.Text.Length, 0);
			((Control)TextBox).Focus();
		}
	}

	private void OnAdapterSelectionCanceled(object sender, RoutedEventArgs e)
	{
		UpdateTextValue(SearchText);
		UpdateTextCompletion(userInitiated: false);
	}

	private void OnMaxDropDownHeightChanged(double newValue)
	{
		if (DropDownPopup != null)
		{
			DropDownPopup.MaxDropDownHeight = newValue;
			DropDownPopup.Arrange(null);
		}
		UpdateVisualState(useTransitions: true);
	}

	private void OpenDropDown(bool oldValue, bool newValue)
	{
		if (DropDownPopup != null)
		{
			DropDownPopup.IsOpen = true;
		}
		_popupHasOpened = true;
		OnDropDownOpened(new RoutedPropertyChangedEventArgs<bool>(oldValue, newValue));
	}

	private void CloseDropDown(bool oldValue, bool newValue)
	{
		if (_popupHasOpened)
		{
			if (SelectionAdapter != null)
			{
				SelectionAdapter.SelectedItem = null;
			}
			if (DropDownPopup != null)
			{
				DropDownPopup.IsOpen = false;
			}
			OnDropDownClosed(new RoutedPropertyChangedEventArgs<bool>(oldValue, newValue));
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Control)this).OnKeyDown(e);
		if (e.Handled || !((Control)this).IsEnabled)
		{
			return;
		}
		if (IsDropDownOpen)
		{
			if (SelectionAdapter != null)
			{
				SelectionAdapter.HandleKeyDown(e);
				if (e.Handled)
				{
					return;
				}
			}
			if ((int)e.Key == 8)
			{
				OnAdapterSelectionCanceled(this, new RoutedEventArgs());
				e.Handled = true;
			}
		}
		else if ((int)e.Key == 17)
		{
			IsDropDownOpen = true;
			e.Handled = true;
		}
		Key key = e.Key;
		if ((int)key != 3)
		{
			if ((int)key == 59)
			{
				IsDropDownOpen = !IsDropDownOpen;
				e.Handled = true;
			}
		}
		else
		{
			OnAdapterSelectionComplete(this, new RoutedEventArgs());
			e.Handled = true;
		}
	}

	void IUpdateVisualState.UpdateVisualState(bool useTransitions)
	{
		UpdateVisualState(useTransitions);
	}

	internal virtual void UpdateVisualState(bool useTransitions)
	{
		VisualStateManager.GoToState((Control)(object)this, IsDropDownOpen ? "PopupOpened" : "PopupClosed", useTransitions);
		Interaction.UpdateVisualStateBase(useTransitions);
	}
}
