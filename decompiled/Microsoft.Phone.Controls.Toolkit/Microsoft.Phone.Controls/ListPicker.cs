using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using Microsoft.Phone.Controls.Properties;

namespace Microsoft.Phone.Controls;

[TemplateVisualState(GroupName = "PickerStates", Name = "Normal")]
[TemplateVisualState(GroupName = "PickerStates", Name = "Highlighted")]
[TemplateVisualState(GroupName = "PickerStates", Name = "Disabled")]
[TemplatePart(Name = "MultipleSelectionModeSummary", Type = typeof(TextBlock))]
[TemplatePart(Name = "ItemsPresenter", Type = typeof(ItemsPresenter))]
[TemplatePart(Name = "ItemsPresenterTranslateTransform", Type = typeof(TranslateTransform))]
[TemplatePart(Name = "ItemsPresenterHost", Type = typeof(Canvas))]
public class ListPicker : ItemsControl
{
	private const string ItemsPresenterPartName = "ItemsPresenter";

	private const string ItemsPresenterTranslateTransformPartName = "ItemsPresenterTranslateTransform";

	private const string ItemsPresenterHostPartName = "ItemsPresenterHost";

	private const string MultipleSelectionModeSummaryPartName = "MultipleSelectionModeSummary";

	private const string BorderPartName = "Border";

	private const string PickerStatesGroupName = "PickerStates";

	private const string PickerStatesNormalStateName = "Normal";

	private const string PickerStatesHighlightedStateName = "Highlighted";

	private const string PickerStatesDisabledStateName = "Disabled";

	private const double NormalModeOffset = 4.0;

	private readonly DoubleAnimation _heightAnimation = new DoubleAnimation();

	private readonly DoubleAnimation _translateAnimation = new DoubleAnimation();

	private readonly Storyboard _storyboard = new Storyboard();

	private PhoneApplicationFrame _frame;

	private PhoneApplicationPage _page;

	private FrameworkElement _itemsPresenterHostParent;

	private Canvas _itemsPresenterHostPart;

	private ItemsPresenter _itemsPresenterPart;

	private TranslateTransform _itemsPresenterTranslateTransformPart;

	private bool _updatingSelection;

	private int _deferredSelectedIndex = -1;

	private object _deferredSelectedItem;

	private object _frameContentWhenOpened;

	private NavigationInTransition _savedNavigationInTransition;

	private NavigationOutTransition _savedNavigationOutTransition;

	private ListPickerPage _listPickerPage;

	private TextBlock _multipleSelectionModeSummary;

	private Border _border;

	private bool _hasPickerPageOpen;

	private SelectionChangedEventHandler m_SelectionChanged;

	public static readonly DependencyProperty SummaryForSelectedItemsDelegateProperty = DependencyProperty.Register("SummaryForSelectedItemsDelegate", typeof(Func<IList, string>), typeof(ListPicker), (PropertyMetadata)null);

	public static readonly DependencyProperty ListPickerModeProperty = DependencyProperty.Register("ListPickerMode", typeof(ListPickerMode), typeof(ListPicker), new PropertyMetadata((object)ListPickerMode.Normal, new PropertyChangedCallback(OnListPickerModeChanged)));

	private static readonly DependencyProperty IsHighlightedProperty = DependencyProperty.Register("IsHighlighted", typeof(bool), typeof(ListPicker), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsHighlightedChanged)));

	public static readonly DependencyProperty SelectedIndexProperty = DependencyProperty.Register("SelectedIndex", typeof(int), typeof(ListPicker), new PropertyMetadata((object)(-1), new PropertyChangedCallback(OnSelectedIndexChanged)));

	public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(ListPicker), new PropertyMetadata((object)null, new PropertyChangedCallback(OnSelectedItemChanged)));

	private static readonly DependencyProperty ShadowItemTemplateProperty = DependencyProperty.Register("ShadowItemTemplate", typeof(DataTemplate), typeof(ListPicker), new PropertyMetadata((object)null, new PropertyChangedCallback(OnShadowOrFullModeItemTemplateChanged)));

	public static readonly DependencyProperty FullModeItemTemplateProperty = DependencyProperty.Register("FullModeItemTemplate", typeof(DataTemplate), typeof(ListPicker), new PropertyMetadata((object)null, new PropertyChangedCallback(OnShadowOrFullModeItemTemplateChanged)));

	private static readonly DependencyProperty ActualFullModeItemTemplateProperty = DependencyProperty.Register("ActualFullModeItemTemplate", typeof(DataTemplate), typeof(ListPicker), (PropertyMetadata)null);

	public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register("Header", typeof(object), typeof(ListPicker), (PropertyMetadata)null);

	public static readonly DependencyProperty HeaderTemplateProperty = DependencyProperty.Register("HeaderTemplate", typeof(DataTemplate), typeof(ListPicker), (PropertyMetadata)null);

	public static readonly DependencyProperty FullModeHeaderProperty = DependencyProperty.Register("FullModeHeader", typeof(object), typeof(ListPicker), (PropertyMetadata)null);

	public static readonly DependencyProperty ItemCountThresholdProperty = DependencyProperty.Register("ItemCountThreshold", typeof(int), typeof(ListPicker), new PropertyMetadata((object)5, new PropertyChangedCallback(OnItemCountThresholdChanged)));

	public static readonly DependencyProperty PickerPageUriProperty = DependencyProperty.Register("PickerPageUri", typeof(Uri), typeof(ListPicker), (PropertyMetadata)null);

	public static readonly DependencyProperty ExpansionModeProperty = DependencyProperty.Register("ExpansionMode", typeof(ExpansionMode), typeof(ListPicker), new PropertyMetadata((object)ExpansionMode.ExpansionAllowed, (PropertyChangedCallback)null));

	public static readonly DependencyProperty SelectionModeProperty = DependencyProperty.Register("SelectionMode", typeof(SelectionMode), typeof(ListPicker), new PropertyMetadata((object)(SelectionMode)0, new PropertyChangedCallback(OnSelectionModeChanged)));

	public static readonly DependencyProperty SelectedItemsProperty = DependencyProperty.Register("SelectedItems", typeof(IList), typeof(ListPicker), new PropertyMetadata(new PropertyChangedCallback(OnSelectedItemsChanged)));

	public Func<IList, string> SummaryForSelectedItemsDelegate
	{
		get
		{
			return (Func<IList, string>)((DependencyObject)this).GetValue(SummaryForSelectedItemsDelegateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SummaryForSelectedItemsDelegateProperty, (object)value);
		}
	}

	public ListPickerMode ListPickerMode
	{
		get
		{
			return (ListPickerMode)((DependencyObject)this).GetValue(ListPickerModeProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ListPickerModeProperty, (object)value);
		}
	}

	private bool IsHighlighted
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsHighlightedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsHighlightedProperty, (object)value);
		}
	}

	public int SelectedIndex
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(SelectedIndexProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedIndexProperty, (object)value);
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

	public DataTemplate FullModeItemTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(FullModeItemTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FullModeItemTemplateProperty, (object)value);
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

	public object FullModeHeader
	{
		get
		{
			return ((DependencyObject)this).GetValue(FullModeHeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FullModeHeaderProperty, value);
		}
	}

	public int ItemCountThreshold
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ItemCountThresholdProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ItemCountThresholdProperty, (object)value);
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

	public ExpansionMode ExpansionMode
	{
		get
		{
			return (ExpansionMode)((DependencyObject)this).GetValue(ExpansionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ExpansionModeProperty, (object)value);
		}
	}

	public SelectionMode SelectionMode
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (SelectionMode)((DependencyObject)this).GetValue(SelectionModeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(SelectionModeProperty, (object)value);
		}
	}

	public IList SelectedItems
	{
		get
		{
			return (IList)((DependencyObject)this).GetValue(SelectedItemsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedItemsProperty, (object)value);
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

	private static void OnListPickerModeChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((ListPicker)(object)o).OnListPickerModeChanged((ListPickerMode)((DependencyPropertyChangedEventArgs)(ref e)).OldValue, (ListPickerMode)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnListPickerModeChanged(ListPickerMode oldValue, ListPickerMode newValue)
	{
		if (ListPickerMode.Expanded == oldValue)
		{
			if (_page != null)
			{
				_page.BackKeyPress -= OnPageBackKeyPress;
				_page = null;
			}
			if (_frame != null)
			{
				((UIElement)_frame).ManipulationStarted -= OnFrameManipulationStarted;
				_frame = null;
			}
		}
		if (ListPickerMode.Expanded == newValue)
		{
			if (_frame == null)
			{
				ref PhoneApplicationFrame frame = ref _frame;
				UIElement rootVisual = Application.Current.RootVisual;
				frame = (PhoneApplicationFrame)(object)((rootVisual is PhoneApplicationFrame) ? rootVisual : null);
				if (_frame != null)
				{
					((UIElement)_frame).AddHandler(UIElement.ManipulationStartedEvent, (Delegate)new EventHandler<ManipulationStartedEventArgs>(OnFrameManipulationStarted), true);
				}
			}
			if (_frame != null)
			{
				ref PhoneApplicationPage page = ref _page;
				object content = ((ContentControl)_frame).Content;
				page = (PhoneApplicationPage)((content is PhoneApplicationPage) ? content : null);
				if (_page != null)
				{
					_page.BackKeyPress += OnPageBackKeyPress;
				}
			}
		}
		if (ListPickerMode.Full == oldValue)
		{
			ClosePickerPage();
		}
		if (ListPickerMode.Full == newValue)
		{
			OpenPickerPage();
		}
		SizeForAppropriateView(ListPickerMode.Full != oldValue);
		IsHighlighted = ListPickerMode.Expanded == newValue;
	}

	private static void OnIsHighlightedChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		(o as ListPicker).OnIsHighlightedChanged();
	}

	private void OnIsHighlightedChanged()
	{
		UpdateVisualStates(useTransitions: true);
	}

	private static void OnIsEnabledChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		(o as ListPicker).OnIsEnabledChanged();
	}

	private void OnIsEnabledChanged()
	{
		UpdateVisualStates(useTransitions: true);
	}

	private static void OnSelectedIndexChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((ListPicker)(object)o).OnSelectedIndexChanged((int)((DependencyPropertyChangedEventArgs)(ref e)).OldValue, (int)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnSelectedIndexChanged(int oldValue, int newValue)
	{
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count <= newValue || (0 < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count && newValue < 0) || (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count == 0 && newValue != -1))
		{
			if (((Control)this).Template == null && 0 <= newValue)
			{
				_deferredSelectedIndex = newValue;
				return;
			}
			throw new InvalidOperationException(Microsoft.Phone.Controls.Properties.Resources.InvalidSelectedIndex);
		}
		if (!_updatingSelection)
		{
			_updatingSelection = true;
			SelectedItem = ((-1 != newValue) ? ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[newValue] : null);
			_updatingSelection = false;
		}
		if (-1 != oldValue)
		{
			ListPickerItem listPickerItem = (ListPickerItem)(object)((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(oldValue);
			if (listPickerItem != null)
			{
				listPickerItem.IsSelected = false;
			}
		}
	}

	private static void OnSelectedItemChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((ListPicker)(object)o).OnSelectedItemChanged(((DependencyPropertyChangedEventArgs)(ref e)).OldValue, ((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnSelectedItemChanged(object oldValue, object newValue)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		if (((ItemsControl)this).Items == null || ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count == 0)
		{
			if (((Control)this).Template == null)
			{
				_deferredSelectedItem = newValue;
				return;
			}
			throw new InvalidOperationException(Microsoft.Phone.Controls.Properties.Resources.InvalidSelectedItem);
		}
		int num = ((newValue != null) ? ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).IndexOf(newValue) : (-1));
		if (-1 == num && 0 < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count)
		{
			throw new InvalidOperationException(Microsoft.Phone.Controls.Properties.Resources.InvalidSelectedItem);
		}
		if (!_updatingSelection)
		{
			_updatingSelection = true;
			SelectedIndex = num;
			_updatingSelection = false;
		}
		if (ListPickerMode != ListPickerMode.Normal)
		{
			ListPickerMode = ListPickerMode.Normal;
		}
		else
		{
			SizeForAppropriateView(animate: false);
		}
		SelectionChangedEventHandler selectionChanged = this.SelectionChanged;
		if (selectionChanged != null)
		{
			IList list = ((oldValue == null) ? new object[0] : new object[1] { oldValue });
			IList list2 = ((newValue == null) ? new object[0] : new object[1] { newValue });
			selectionChanged.Invoke((object)this, new SelectionChangedEventArgs(list, list2));
		}
	}

	private static void OnShadowOrFullModeItemTemplateChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((ListPicker)(object)o).OnShadowOrFullModeItemTemplateChanged();
	}

	private void OnShadowOrFullModeItemTemplateChanged()
	{
		((DependencyObject)this).SetValue(ActualFullModeItemTemplateProperty, (object)(FullModeItemTemplate ?? ((ItemsControl)this).ItemTemplate));
	}

	private static void OnItemCountThresholdChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((ListPicker)(object)o).OnItemCountThresholdChanged((int)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnItemCountThresholdChanged(int newValue)
	{
		if (newValue < 0)
		{
			throw new ArgumentOutOfRangeException("ItemCountThreshold");
		}
	}

	private static void OnSelectionModeChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ListPicker)(object)o).OnSelectionModeChanged((SelectionMode)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnSelectionModeChanged(SelectionMode newValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)newValue == 1 || (int)newValue == 2)
		{
			if (_multipleSelectionModeSummary != null && _itemsPresenterHostPart != null)
			{
				((UIElement)_multipleSelectionModeSummary).Visibility = (Visibility)0;
				((UIElement)_itemsPresenterHostPart).Visibility = (Visibility)1;
			}
		}
		else if (_multipleSelectionModeSummary != null && _itemsPresenterHostPart != null)
		{
			((UIElement)_multipleSelectionModeSummary).Visibility = (Visibility)1;
			((UIElement)_itemsPresenterHostPart).Visibility = (Visibility)0;
		}
	}

	private static void OnSelectedItemsChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((ListPicker)(object)o).OnSelectedItemsChanged((IList)((DependencyPropertyChangedEventArgs)(ref e)).OldValue, (IList)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnSelectedItemsChanged(IList oldValue, IList newValue)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		UpdateSummary(newValue);
		SelectionChangedEventHandler selectionChanged = this.SelectionChanged;
		if (selectionChanged == null)
		{
			return;
		}
		IList list = new List<object>();
		if (oldValue != null)
		{
			foreach (object item in oldValue)
			{
				if (newValue == null || !newValue.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		IList list2 = new List<object>();
		if (newValue != null)
		{
			foreach (object item2 in newValue)
			{
				if (oldValue == null || !oldValue.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		selectionChanged.Invoke((object)this, new SelectionChangedEventArgs(list, list2));
	}

	public ListPicker()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(ListPicker);
		Storyboard.SetTargetProperty((Timeline)(object)_heightAnimation, new PropertyPath((object)FrameworkElement.HeightProperty));
		Storyboard.SetTargetProperty((Timeline)(object)_translateAnimation, new PropertyPath((object)TranslateTransform.YProperty));
		Duration duration = Duration.op_Implicit(TimeSpan.FromSeconds(0.2));
		((Timeline)_heightAnimation).Duration = duration;
		((Timeline)_translateAnimation).Duration = duration;
		ExponentialEase val = new ExponentialEase();
		((EasingFunctionBase)val).EasingMode = (EasingMode)2;
		val.Exponent = 4.0;
		IEasingFunction easingFunction = (IEasingFunction)(object)val;
		_heightAnimation.EasingFunction = easingFunction;
		_translateAnimation.EasingFunction = easingFunction;
		((FrameworkElement)(object)this).RegisterNotification("IsEnabled", new PropertyChangedCallback(OnIsEnabledChanged));
		((FrameworkElement)this).Loaded += new RoutedEventHandler(OnLoaded);
		((FrameworkElement)this).Unloaded += new RoutedEventHandler(OnUnloaded);
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		UpdateVisualStates(useTransitions: true);
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		if (_frame != null)
		{
			((UIElement)_frame).ManipulationStarted -= OnFrameManipulationStarted;
			_frame = null;
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		if (_itemsPresenterHostParent != null)
		{
			_itemsPresenterHostParent.SizeChanged -= new SizeChangedEventHandler(OnItemsPresenterHostParentSizeChanged);
		}
		_storyboard.Stop();
		((FrameworkElement)this).OnApplyTemplate();
		ref ItemsPresenter itemsPresenterPart = ref _itemsPresenterPart;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("ItemsPresenter");
		itemsPresenterPart = (ItemsPresenter)(object)((templateChild is ItemsPresenter) ? templateChild : null);
		ref TranslateTransform itemsPresenterTranslateTransformPart = ref _itemsPresenterTranslateTransformPart;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("ItemsPresenterTranslateTransform");
		itemsPresenterTranslateTransformPart = (TranslateTransform)(object)((templateChild2 is TranslateTransform) ? templateChild2 : null);
		ref Canvas itemsPresenterHostPart = ref _itemsPresenterHostPart;
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("ItemsPresenterHost");
		itemsPresenterHostPart = (Canvas)(object)((templateChild3 is Canvas) ? templateChild3 : null);
		_itemsPresenterHostParent = (FrameworkElement)((_itemsPresenterHostPart != null) ? /*isinst with value type is only supported in some contexts*/: null);
		ref TextBlock multipleSelectionModeSummary = ref _multipleSelectionModeSummary;
		DependencyObject templateChild4 = ((Control)this).GetTemplateChild("MultipleSelectionModeSummary");
		multipleSelectionModeSummary = (TextBlock)(object)((templateChild4 is TextBlock) ? templateChild4 : null);
		ref Border border = ref _border;
		DependencyObject templateChild5 = ((Control)this).GetTemplateChild("Border");
		border = (Border)(object)((templateChild5 is Border) ? templateChild5 : null);
		if (_itemsPresenterHostParent != null)
		{
			_itemsPresenterHostParent.SizeChanged += new SizeChangedEventHandler(OnItemsPresenterHostParentSizeChanged);
		}
		if (_itemsPresenterHostPart != null)
		{
			Storyboard.SetTarget((Timeline)(object)_heightAnimation, (DependencyObject)(object)_itemsPresenterHostPart);
			if (!((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).Contains((Timeline)(object)_heightAnimation))
			{
				((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).Add((Timeline)(object)_heightAnimation);
			}
		}
		else if (((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).Contains((Timeline)(object)_heightAnimation))
		{
			((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).Remove((Timeline)(object)_heightAnimation);
		}
		if (_itemsPresenterTranslateTransformPart != null)
		{
			Storyboard.SetTarget((Timeline)(object)_translateAnimation, (DependencyObject)(object)_itemsPresenterTranslateTransformPart);
			if (!((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).Contains((Timeline)(object)_translateAnimation))
			{
				((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).Add((Timeline)(object)_translateAnimation);
			}
		}
		else if (((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).Contains((Timeline)(object)_translateAnimation))
		{
			((PresentationFrameworkCollection<Timeline>)(object)_storyboard.Children).Remove((Timeline)(object)_translateAnimation);
		}
		DependencyProperty shadowItemTemplateProperty = ShadowItemTemplateProperty;
		Binding val = new Binding("ItemTemplate");
		val.Source = this;
		((FrameworkElement)this).SetBinding(shadowItemTemplateProperty, val);
		if (-1 != _deferredSelectedIndex)
		{
			SelectedIndex = _deferredSelectedIndex;
			_deferredSelectedIndex = -1;
		}
		if (_deferredSelectedItem != null)
		{
			SelectedItem = _deferredSelectedItem;
			_deferredSelectedItem = null;
		}
		OnSelectionModeChanged(SelectionMode);
		OnSelectedItemsChanged(SelectedItems, SelectedItems);
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is ListPickerItem;
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new ListPickerItem();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		((ItemsControl)this).PrepareContainerForItemOverride(element, item);
		ContentControl val = (ContentControl)element;
		((UIElement)val).Tap += OnContainerTap;
		((FrameworkElement)val).SizeChanged += new SizeChangedEventHandler(OnListPickerItemSizeChanged);
		if (object.Equals(item, SelectedItem))
		{
			SizeForAppropriateView(animate: false);
		}
	}

	protected override void ClearContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		((ItemsControl)this).ClearContainerForItemOverride(element, item);
		ContentControl val = (ContentControl)element;
		((UIElement)val).Tap -= OnContainerTap;
		((FrameworkElement)val).SizeChanged -= new SizeChangedEventHandler(OnListPickerItemSizeChanged);
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		((ItemsControl)this).OnItemsChanged(e);
		if (0 < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count && SelectedItem == null)
		{
			if (((FrameworkElement)this).GetBindingExpression(SelectedIndexProperty) == null && ((FrameworkElement)this).GetBindingExpression(SelectedItemProperty) == null)
			{
				SelectedIndex = 0;
			}
		}
		else if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count == 0)
		{
			SelectedIndex = -1;
			ListPickerMode = ListPickerMode.Normal;
		}
		else if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count <= SelectedIndex)
		{
			SelectedIndex = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count - 1;
		}
		else if (!object.Equals(((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[SelectedIndex], SelectedItem))
		{
			int num = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).IndexOf(SelectedItem);
			if (-1 == num)
			{
				SelectedItem = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[0];
			}
			else
			{
				SelectedIndex = num;
			}
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
		{
			SizeForAppropriateView(animate: false);
		});
	}

	private bool IsValidManipulation(object OriginalSource, Point p)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		for (DependencyObject val = (DependencyObject)((OriginalSource is DependencyObject) ? OriginalSource : null); val != null; val = VisualTreeHelper.GetParent(val))
		{
			if ((object)_itemsPresenterHostPart == val || (object)_multipleSelectionModeSummary == val || (object)_border == val)
			{
				double num = 11.0;
				if (((Point)(ref p)).X > 0.0 && ((Point)(ref p)).Y > 0.0 - num)
				{
					double x = ((Point)(ref p)).X;
					Size renderSize = ((UIElement)_border).RenderSize;
					if (x < ((Size)(ref renderSize)).Width)
					{
						double y = ((Point)(ref p)).Y;
						Size renderSize2 = ((UIElement)_border).RenderSize;
						return y < ((Size)(ref renderSize2)).Height + num;
					}
				}
				return false;
			}
		}
		return false;
	}

	protected override void OnTap(GestureEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (ListPickerMode != ListPickerMode.Normal)
		{
			return;
		}
		if (!((Control)this).IsEnabled)
		{
			e.Handled = true;
			return;
		}
		Point position = e.GetPosition((UIElement)((RoutedEventArgs)e).OriginalSource);
		if (IsValidManipulation(((RoutedEventArgs)e).OriginalSource, position) && Open())
		{
			e.Handled = true;
		}
	}

	protected override void OnManipulationStarted(ManipulationStartedEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Control)this).OnManipulationStarted(e);
		if (ListPickerMode != ListPickerMode.Normal)
		{
			return;
		}
		if (!((Control)this).IsEnabled)
		{
			e.Complete();
			return;
		}
		Point val = e.ManipulationOrigin;
		if (((RoutedEventArgs)e).OriginalSource != e.ManipulationContainer)
		{
			val = e.ManipulationContainer.TransformToVisual((UIElement)((RoutedEventArgs)e).OriginalSource).Transform(val);
		}
		if (IsValidManipulation(((RoutedEventArgs)e).OriginalSource, val))
		{
			IsHighlighted = true;
		}
	}

	protected override void OnManipulationDelta(ManipulationDeltaEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Control)this).OnManipulationDelta(e);
		if (ListPickerMode != ListPickerMode.Normal)
		{
			return;
		}
		if (!((Control)this).IsEnabled)
		{
			e.Complete();
			return;
		}
		Point val = e.ManipulationOrigin;
		if (((RoutedEventArgs)e).OriginalSource != e.ManipulationContainer)
		{
			val = e.ManipulationContainer.TransformToVisual((UIElement)((RoutedEventArgs)e).OriginalSource).Transform(val);
		}
		if (!IsValidManipulation(((RoutedEventArgs)e).OriginalSource, val))
		{
			IsHighlighted = false;
			e.Complete();
		}
	}

	protected override void OnManipulationCompleted(ManipulationCompletedEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Control)this).OnManipulationCompleted(e);
		if (((Control)this).IsEnabled && ListPickerMode == ListPickerMode.Normal)
		{
			IsHighlighted = false;
		}
	}

	public bool Open()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)SelectionMode == 0)
		{
			if (ListPickerMode == ListPickerMode.Normal)
			{
				if (ExpansionMode == ExpansionMode.ExpansionAllowed && ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count <= ItemCountThreshold)
				{
					ListPickerMode = ListPickerMode.Expanded;
				}
				else
				{
					ListPickerMode = ListPickerMode.Full;
				}
				return true;
			}
			return false;
		}
		ListPickerMode = ListPickerMode.Full;
		return true;
	}

	private void OnItemsPresenterHostParentSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (_itemsPresenterPart != null)
		{
			ItemsPresenter itemsPresenterPart = _itemsPresenterPart;
			Size newSize = e.NewSize;
			((FrameworkElement)itemsPresenterPart).Width = ((Size)(ref newSize)).Width;
		}
		FrameworkElement itemsPresenterHostParent = _itemsPresenterHostParent;
		RectangleGeometry val = new RectangleGeometry();
		val.Rect = new Rect(default(Point), e.NewSize);
		((UIElement)itemsPresenterHostParent).Clip = (Geometry)(object)val;
	}

	private void OnListPickerItemSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		ContentControl val = (ContentControl)sender;
		if (object.Equals(((ItemsControl)this).ItemContainerGenerator.ItemFromContainer((DependencyObject)(object)val), SelectedItem))
		{
			SizeForAppropriateView(animate: false);
		}
	}

	private void OnPageBackKeyPress(object sender, CancelEventArgs e)
	{
		ListPickerMode = ListPickerMode.Normal;
		e.Cancel = true;
	}

	private void SizeForAppropriateView(bool animate)
	{
		switch (ListPickerMode)
		{
		case ListPickerMode.Normal:
			SizeForNormalMode(animate);
			break;
		case ListPickerMode.Expanded:
			SizeForExpandedMode();
			break;
		}
		_storyboard.Begin();
		if (!animate)
		{
			_storyboard.SkipToFill();
		}
	}

	private void SizeForNormalMode(bool animate)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		ContentControl val = (ContentControl)((ItemsControl)this).ItemContainerGenerator.ContainerFromItem(SelectedItem);
		if (val != null)
		{
			if (0.0 < ((FrameworkElement)val).ActualHeight)
			{
				double actualHeight = ((FrameworkElement)val).ActualHeight;
				Thickness margin = ((FrameworkElement)val).Margin;
				double num = actualHeight + ((Thickness)(ref margin)).Top;
				Thickness margin2 = ((FrameworkElement)val).Margin;
				SetContentHeight(num + ((Thickness)(ref margin2)).Bottom - 8.0);
			}
			if (_itemsPresenterTranslateTransformPart != null)
			{
				if (!animate)
				{
					_itemsPresenterTranslateTransformPart.Y = -4.0;
				}
				DoubleAnimation translateAnimation = _translateAnimation;
				Thickness margin3 = ((FrameworkElement)val).Margin;
				double top = ((Thickness)(ref margin3)).Top;
				Rect layoutSlot = LayoutInformation.GetLayoutSlot((FrameworkElement)(object)val);
				translateAnimation.To = top - ((Rect)(ref layoutSlot)).Top - 4.0;
				_translateAnimation.From = (animate ? ((double?)null) : _translateAnimation.To);
			}
		}
		else
		{
			SetContentHeight(0.0);
		}
		ListPickerItem listPickerItem = (ListPickerItem)(object)((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(SelectedIndex);
		if (listPickerItem != null)
		{
			listPickerItem.IsSelected = false;
		}
	}

	private void SizeForExpandedMode()
	{
		if (_itemsPresenterPart != null)
		{
			SetContentHeight(((FrameworkElement)_itemsPresenterPart).ActualHeight);
		}
		if (_itemsPresenterTranslateTransformPart != null)
		{
			_translateAnimation.To = 0.0;
		}
		ListPickerItem listPickerItem = (ListPickerItem)(object)((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(SelectedIndex);
		if (listPickerItem != null)
		{
			listPickerItem.IsSelected = true;
		}
	}

	private void SetContentHeight(double height)
	{
		if (_itemsPresenterHostPart != null && !double.IsNaN(height))
		{
			double height2 = ((FrameworkElement)_itemsPresenterHostPart).Height;
			_heightAnimation.From = (double.IsNaN(height2) ? height : height2);
			_heightAnimation.To = height;
		}
	}

	private void OnFrameManipulationStarted(object sender, ManipulationStartedEventArgs e)
	{
		if (ListPickerMode.Expanded != ListPickerMode)
		{
			return;
		}
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null);
		DependencyObject val2 = (DependencyObject)(((object)_itemsPresenterHostPart) ?? ((object)this));
		while (val != null)
		{
			if (val2 == val)
			{
				return;
			}
			val = VisualTreeHelper.GetParent(val);
		}
		ListPickerMode = ListPickerMode.Normal;
	}

	private void OnContainerTap(object sender, GestureEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (ListPickerMode.Expanded == ListPickerMode)
		{
			ContentControl val = (ContentControl)sender;
			SelectedItem = ((ItemsControl)this).ItemContainerGenerator.ItemFromContainer((DependencyObject)(object)val);
			ListPickerMode = ListPickerMode.Normal;
			e.Handled = true;
		}
	}

	private void UpdateVisualStates(bool useTransitions)
	{
		if (!((Control)this).IsEnabled)
		{
			VisualStateManager.GoToState((Control)(object)this, "Disabled", useTransitions);
		}
		else if (IsHighlighted)
		{
			VisualStateManager.GoToState((Control)(object)this, "Highlighted", useTransitions);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Normal", useTransitions);
		}
	}

	private void UpdateSummary(IList newValue)
	{
		string text = null;
		if (SummaryForSelectedItemsDelegate != null)
		{
			text = SummaryForSelectedItemsDelegate(newValue);
		}
		if (text == null)
		{
			text = ((newValue != null && newValue.Count != 0) ? newValue[0].ToString() : " ");
		}
		if (string.IsNullOrEmpty(text))
		{
			text = " ";
		}
		if (_multipleSelectionModeSummary != null)
		{
			_multipleSelectionModeSummary.Text = text;
		}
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
			throw new ArgumentException("PickerPageUri");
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
			_hasPickerPageOpen = true;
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
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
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
		if (_listPickerPage != null)
		{
			if ((int)SelectionMode == 0 && _listPickerPage.SelectedItem != null)
			{
				SelectedItem = _listPickerPage.SelectedItem;
			}
			else if (((int)SelectionMode == 1 || (int)SelectionMode == 2) && _listPickerPage.SelectedItems != null)
			{
				SelectedItems = _listPickerPage.SelectedItems;
			}
			_listPickerPage = null;
		}
	}

	private void OnFrameNavigated(object sender, NavigationEventArgs e)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (e.Content == _frameContentWhenOpened)
		{
			ListPickerMode = ListPickerMode.Normal;
		}
		else
		{
			if (_listPickerPage != null || !_hasPickerPageOpen)
			{
				return;
			}
			_hasPickerPageOpen = false;
			_listPickerPage = e.Content as ListPickerPage;
			if (_listPickerPage == null)
			{
				return;
			}
			if (FullModeHeader != null)
			{
				_listPickerPage.HeaderText = (string)FullModeHeader;
			}
			else
			{
				_listPickerPage.HeaderText = (string)Header;
			}
			_listPickerPage.FullModeItemTemplate = FullModeItemTemplate;
			_listPickerPage.Items.Clear();
			if (((ItemsControl)this).Items != null)
			{
				foreach (object item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)
				{
					_listPickerPage.Items.Add(item);
				}
			}
			_listPickerPage.SelectionMode = SelectionMode;
			if ((int)SelectionMode == 0)
			{
				_listPickerPage.SelectedItem = SelectedItem;
				return;
			}
			_listPickerPage.SelectedItems.Clear();
			if (SelectedItems == null)
			{
				return;
			}
			foreach (object selectedItem in SelectedItems)
			{
				_listPickerPage.SelectedItems.Add(selectedItem);
			}
		}
	}

	private void OnFrameNavigationStoppedOrFailed(object sender, EventArgs e)
	{
		ListPickerMode = ListPickerMode.Normal;
	}
}
