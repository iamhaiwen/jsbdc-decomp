using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Phone.Controls.Primitives;
using Microsoft.Phone.Shell;

namespace Microsoft.Phone.Controls;

[TemplatePart(Name = "TemplatedListBox", Type = typeof(TemplatedListBox))]
public class LongListSelector : Control
{
	private class GroupSelectedEventArgs : EventArgs
	{
		public object Group { get; private set; }

		public GroupSelectedEventArgs(object group)
		{
			Group = group;
		}
	}

	private delegate void GroupSelectedEventHandler(object sender, GroupSelectedEventArgs e);

	private class LongListSelectorItemsControl : ItemsControl
	{
		public event GroupSelectedEventHandler GroupSelected;

		protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			((ItemsControl)this).PrepareContainerForItemOverride(element, item);
			((UIElement)element).Tap += LongListSelectorItemsControl_Tap;
		}

		protected override void ClearContainerForItemOverride(DependencyObject element, object item)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			((ItemsControl)this).ClearContainerForItemOverride(element, item);
			((UIElement)element).Tap -= LongListSelectorItemsControl_Tap;
		}

		private void LongListSelectorItemsControl_Tap(object sender, GestureEventArgs e)
		{
			ContentPresenter val = (ContentPresenter)((sender is ContentPresenter) ? sender : null);
			if (val != null)
			{
				GroupSelectedEventHandler groupSelected = this.GroupSelected;
				if (groupSelected != null)
				{
					GroupSelectedEventArgs e2 = new GroupSelectedEventArgs(val.Content);
					groupSelected(this, e2);
				}
			}
		}
	}

	private const string TemplatedListBoxName = "TemplatedListBox";

	private const double BufferSizeDefault = 1.0;

	private const string ScrollingState = "Scrolling";

	private const string NotScrollingState = "NotScrolling";

	private const string CompressionTop = "CompressionTop";

	private const string CompressionBottom = "CompressionBottom";

	private const string NoVerticalCompression = "NoVerticalCompression";

	private const string VerticalCompressionStateName = "VerticalCompression";

	private const string ScrollStatesGroupName = "ScrollStates";

	private TemplatedListBox _listBox;

	private VisualStateGroup _scrollGroup;

	private VisualStateGroup _verticalCompressionGroup;

	private INotifyCollectionChanged _rootCollection;

	private List<INotifyCollectionChanged> _groupCollections = new List<INotifyCollectionChanged>();

	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(IEnumerable), typeof(LongListSelector), new PropertyMetadata((object)null, new PropertyChangedCallback(OnItemsSourceChanged)));

	public static readonly DependencyProperty ListHeaderProperty = DependencyProperty.Register("ListHeader", typeof(object), typeof(LongListSelector), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty ListHeaderTemplateProperty = DependencyProperty.Register("ListHeaderTemplate", typeof(DataTemplate), typeof(LongListSelector), new PropertyMetadata((object)null, new PropertyChangedCallback(OnDataTemplateChanged)));

	public static readonly DependencyProperty ListFooterProperty = DependencyProperty.Register("ListFooter", typeof(object), typeof(LongListSelector), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty ListFooterTemplateProperty = DependencyProperty.Register("ListFooterTemplate", typeof(DataTemplate), typeof(LongListSelector), new PropertyMetadata((object)null, new PropertyChangedCallback(OnDataTemplateChanged)));

	public static readonly DependencyProperty GroupHeaderProperty = DependencyProperty.Register("GroupHeaderTemplate", typeof(DataTemplate), typeof(LongListSelector), new PropertyMetadata((object)null, new PropertyChangedCallback(OnDataTemplateChanged)));

	public static readonly DependencyProperty GroupFooterProperty = DependencyProperty.Register("GroupFooterTemplate", typeof(DataTemplate), typeof(LongListSelector), new PropertyMetadata((object)null, new PropertyChangedCallback(OnDataTemplateChanged)));

	public static readonly DependencyProperty ItemsTemplateProperty = DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(LongListSelector), new PropertyMetadata((object)null, new PropertyChangedCallback(OnDataTemplateChanged)));

	public static readonly DependencyProperty DisplayAllGroupsProperty = DependencyProperty.Register("DisplayAllGroups", typeof(bool), typeof(LongListSelector), new PropertyMetadata((object)false, new PropertyChangedCallback(OnDisplayAllGroupsChanged)));

	public static readonly DependencyProperty GroupItemTemplateProperty = DependencyProperty.Register("GroupItemTemplate", typeof(DataTemplate), typeof(LongListSelector), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty GroupItemsPanelProperty = DependencyProperty.Register("GroupItemsPanel", typeof(ItemsPanelTemplate), typeof(LongListSelector), new PropertyMetadata((PropertyChangedCallback)null));

	[Obsolete("BufferSizeProperty no longer affect items virtualization")]
	public static readonly DependencyProperty BufferSizeProperty = DependencyProperty.Register("BufferSize", typeof(double), typeof(LongListSelector), new PropertyMetadata((object)1.0, new PropertyChangedCallback(OnBufferSizeChanged)));

	[Obsolete("MaximumFlickVelocityProperty is not used anymore.")]
	public static readonly DependencyProperty MaximumFlickVelocityProperty = DependencyProperty.Register("MaximumFlickVelocity", typeof(double), typeof(LongListSelector), new PropertyMetadata((object)MotionParameters.MaximumSpeed));

	public static readonly DependencyProperty ShowListHeaderProperty = DependencyProperty.Register("ShowListHeader", typeof(bool), typeof(LongListSelector), new PropertyMetadata((object)true, new PropertyChangedCallback(OnShowListHeaderChanged)));

	public static readonly DependencyProperty ShowListFooterProperty = DependencyProperty.Register("ShowListFooter", typeof(bool), typeof(LongListSelector), new PropertyMetadata((object)true, new PropertyChangedCallback(OnShowListFooterChanged)));

	private SelectionChangedEventHandler m_SelectionChanged;

	private PhoneApplicationPage _page;

	private bool _systemTrayVisible;

	private bool _applicationBarVisible;

	private Border _border;

	private LongListSelectorItemsControl _itemsControl;

	private Popup _groupSelectorPopup;

	private static readonly double _screenWidth = Application.Current.Host.Content.ActualWidth;

	private static readonly double _screenHeight = Application.Current.Host.Content.ActualHeight;

	public bool IsFlatList { get; set; }

	public object SelectedItem
	{
		get
		{
			if (_listBox != null && ((Selector)_listBox).SelectedItem != null)
			{
				LongListSelectorItem longListSelectorItem = (LongListSelectorItem)((Selector)_listBox).SelectedItem;
				if (longListSelectorItem.ItemType == LongListSelectorItemType.Item)
				{
					return longListSelectorItem.Item;
				}
			}
			return null;
		}
		set
		{
			if (_listBox == null)
			{
				return;
			}
			if (value == null)
			{
				((Selector)_listBox).SelectedItem = null;
				return;
			}
			foreach (LongListSelectorItem item in ((ItemsControl)_listBox).ItemsSource)
			{
				if (item.Item == value)
				{
					((Selector)_listBox).SelectedItem = item;
					break;
				}
			}
		}
	}

	[Obsolete("IsBouncy is always set to true.")]
	public bool IsBouncy
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	private bool HasListHeader
	{
		get
		{
			if (ListHeaderTemplate == null)
			{
				return ListHeader is UIElement;
			}
			return true;
		}
	}

	private bool HasListFooter
	{
		get
		{
			if (ListFooterTemplate == null)
			{
				return ListFooter is UIElement;
			}
			return true;
		}
	}

	public bool IsScrolling { get; private set; }

	public bool IsStretching { get; private set; }

	public IEnumerable ItemsSource
	{
		get
		{
			return (IEnumerable)((DependencyObject)this).GetValue(ItemsSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemsSourceProperty, (object)value);
		}
	}

	public object ListHeader
	{
		get
		{
			return ((DependencyObject)this).GetValue(ListHeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ListHeaderProperty, value);
		}
	}

	public DataTemplate ListHeaderTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ListHeaderTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ListHeaderTemplateProperty, (object)value);
		}
	}

	public object ListFooter
	{
		get
		{
			return ((DependencyObject)this).GetValue(ListFooterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ListFooterProperty, value);
		}
	}

	public DataTemplate ListFooterTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ListFooterTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ListFooterTemplateProperty, (object)value);
		}
	}

	public DataTemplate GroupHeaderTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(GroupHeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GroupHeaderProperty, (object)value);
		}
	}

	public DataTemplate GroupFooterTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(GroupFooterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GroupFooterProperty, (object)value);
		}
	}

	public DataTemplate ItemTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ItemsTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemsTemplateProperty, (object)value);
		}
	}

	public bool DisplayAllGroups
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(DisplayAllGroupsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DisplayAllGroupsProperty, (object)value);
		}
	}

	public DataTemplate GroupItemTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(GroupItemTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GroupItemTemplateProperty, (object)value);
		}
	}

	public ItemsPanelTemplate GroupItemsPanel
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (ItemsPanelTemplate)((DependencyObject)this).GetValue(GroupItemsPanelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GroupItemsPanelProperty, (object)value);
		}
	}

	[Obsolete("BufferSize no longer affect items virtualization")]
	public double BufferSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BufferSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BufferSizeProperty, (object)value);
		}
	}

	[Obsolete("MaximumFlickVelocity is not used anymore.")]
	public double MaximumFlickVelocity
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MaximumFlickVelocityProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaximumFlickVelocityProperty, (object)value);
		}
	}

	public bool ShowListHeader
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowListHeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowListHeaderProperty, (object)value);
		}
	}

	public bool ShowListFooter
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowListFooterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowListFooterProperty, (object)value);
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

	public event EventHandler ScrollingStarted;

	public event EventHandler ScrollingCompleted;

	public event EventHandler<GroupViewOpenedEventArgs> GroupViewOpened;

	public event EventHandler<GroupViewClosingEventArgs> GroupViewClosing;

	public event EventHandler<LinkUnlinkEventArgs> Link;

	public event EventHandler<LinkUnlinkEventArgs> Unlink;

	public event EventHandler StretchingBottom;

	public event EventHandler StretchingCompleted;

	public event EventHandler StretchingTop;

	private static void OnItemsSourceChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		((LongListSelector)(object)obj).OnItemsSourceChanged();
	}

	private static void OnBufferSizeChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		double num = (double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		if (num < 0.0)
		{
			throw new ArgumentOutOfRangeException("BufferSize");
		}
	}

	private static void OnShowListHeaderChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		LongListSelector longListSelector = (LongListSelector)(object)obj;
		if (longListSelector._listBox != null)
		{
			Collection<LongListSelectorItem> tuples = (Collection<LongListSelectorItem>)((ItemsControl)longListSelector._listBox).ItemsSource;
			if (longListSelector.ShowListHeader)
			{
				longListSelector.AddListHeader(tuples);
			}
			else
			{
				RemoveListHeader(tuples);
			}
		}
	}

	private static void OnShowListFooterChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		LongListSelector longListSelector = (LongListSelector)(object)obj;
		if (longListSelector._listBox != null)
		{
			Collection<LongListSelectorItem> tuples = (Collection<LongListSelectorItem>)((ItemsControl)longListSelector._listBox).ItemsSource;
			if (longListSelector.ShowListFooter)
			{
				longListSelector.AddListFooter(tuples);
			}
			else
			{
				RemoveListFooter(tuples);
			}
		}
	}

	public LongListSelector()
	{
		((Control)this).DefaultStyleKey = typeof(LongListSelector);
	}

	public void ScrollTo(object item)
	{
		if (_listBox == null || item == null)
		{
			return;
		}
		ObservableCollection<LongListSelectorItem> observableCollection = (ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource;
		LongListSelectorItem longListSelectorItem = observableCollection[observableCollection.Count - 1];
		((ListBox)_listBox).ScrollIntoView((object)longListSelectorItem);
		((UIElement)this).UpdateLayout();
		foreach (LongListSelectorItem item2 in ((ItemsControl)_listBox).ItemsSource)
		{
			if (item2.Item != null && item2.Item.Equals(item))
			{
				((ListBox)_listBox).ScrollIntoView((object)item2);
				break;
			}
		}
	}

	public void ScrollToGroup(object group)
	{
		ScrollTo(group);
	}

	public void DisplayGroupView()
	{
		if (GroupItemTemplate != null && !IsFlatList)
		{
			OpenPopup();
		}
	}

	public void CloseGroupView()
	{
		ClosePopup(null, raiseEvent: false);
	}

	[Obsolete("AnimateTo(...) call ScrollTo(...) to jump without animation to the given item.")]
	public void AnimateTo(object item)
	{
		ScrollTo(item);
	}

	[Obsolete("GetItemsWithContainers(...) always returns an empty collection of items. Rely on Link/Unlink to know an item get realized or unrealized.")]
	public ICollection<object> GetItemsWithContainers(bool onlyItemsInView, bool getContainers)
	{
		return new Collection<object>();
	}

	[Obsolete("GetItemsInView() always returns an empty collection of items. Rely on Link/Unlink to know an item get realized or unrealized.")]
	public ICollection<object> GetItemsInView()
	{
		return GetItemsWithContainers(onlyItemsInView: true, getContainers: false);
	}

	private void OnItemsSourceChanged()
	{
		LoadDataIntoListBox();
	}

	public override void OnApplyTemplate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		((FrameworkElement)this).OnApplyTemplate();
		if (_listBox != null)
		{
			((Selector)_listBox).SelectionChanged -= new SelectionChangedEventHandler(OnSelectionChanged);
			_listBox.Link -= OnLink;
			_listBox.Unlink -= OnUnlink;
		}
		if (_scrollGroup != null)
		{
			_scrollGroup.CurrentStateChanging -= OnScrollStateChanging;
		}
		_listBox = (((Control)this).GetTemplateChild("TemplatedListBox") as TemplatedListBox) ?? new TemplatedListBox();
		_listBox.ListHeaderTemplate = ListHeaderTemplate;
		_listBox.ListFooterTemplate = ListFooterTemplate;
		_listBox.GroupHeaderTemplate = GroupHeaderTemplate;
		_listBox.GroupFooterTemplate = GroupFooterTemplate;
		((ItemsControl)_listBox).ItemTemplate = ItemTemplate;
		((Selector)_listBox).SelectionChanged += new SelectionChangedEventHandler(OnSelectionChanged);
		_listBox.Link += OnLink;
		_listBox.Unlink += OnUnlink;
		ScrollViewer firstLogicalChildByType = ((FrameworkElement)(object)_listBox).GetFirstLogicalChildByType<ScrollViewer>(applyTemplates: true);
		if (firstLogicalChildByType != null)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)firstLogicalChildByType, 0);
			FrameworkElement val = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
			if (val != null)
			{
				_scrollGroup = VisualStates.TryGetVisualStateGroup((DependencyObject)(object)firstLogicalChildByType, "ScrollStates");
				if (_scrollGroup != null)
				{
					_scrollGroup.CurrentStateChanging += OnScrollStateChanging;
				}
				_verticalCompressionGroup = VisualStates.TryGetVisualStateGroup((DependencyObject)(object)firstLogicalChildByType, "VerticalCompression");
				if (_verticalCompressionGroup != null)
				{
					_verticalCompressionGroup.CurrentStateChanging += OnStretchStateChanging;
				}
			}
		}
		LoadDataIntoListBox();
	}

	private void LoadDataIntoListBox()
	{
		if (_listBox == null)
		{
			return;
		}
		ObservableCollection<LongListSelectorItem> observableCollection = new ObservableCollection<LongListSelectorItem>();
		AddListHeader(observableCollection);
		UnsubscribeFromAllCollections();
		if (IsFlatList)
		{
			if (ItemsSource != null)
			{
				foreach (object item in ItemsSource)
				{
					observableCollection.Add(new LongListSelectorItem
					{
						Item = item,
						ItemType = LongListSelectorItemType.Item
					});
				}
			}
		}
		else
		{
			IEnumerable itemsSource = ItemsSource;
			if (itemsSource != null)
			{
				foreach (object item2 in itemsSource)
				{
					AddGroup(item2, observableCollection);
				}
			}
		}
		AddListFooter(observableCollection);
		_rootCollection = ItemsSource as INotifyCollectionChanged;
		if (_rootCollection != null)
		{
			_rootCollection.CollectionChanged += OnCollectionChanged;
		}
		((ItemsControl)_listBox).ItemsSource = observableCollection;
	}

	private void AddListHeader(IList<LongListSelectorItem> tuples)
	{
		if (HasListHeader && ShowListHeader && (tuples.Count == 0 || tuples[0].ItemType != LongListSelectorItemType.ListHeader))
		{
			tuples.Insert(0, new LongListSelectorItem
			{
				Item = ListHeader,
				ItemType = LongListSelectorItemType.ListHeader
			});
		}
	}

	private void AddListHeader()
	{
		AddListHeader((ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource);
	}

	private static void RemoveListHeader(IList<LongListSelectorItem> tuples)
	{
		if (tuples.Count > 0 && tuples[0].ItemType == LongListSelectorItemType.ListHeader)
		{
			tuples.RemoveAt(0);
		}
	}

	private void RemoveListHeader()
	{
		RemoveListHeader((ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource);
	}

	private void AddListFooter(IList<LongListSelectorItem> tuples)
	{
		if (HasListFooter && ShowListFooter && (tuples.Count == 0 || tuples[tuples.Count - 1].ItemType != LongListSelectorItemType.ListFooter))
		{
			tuples.Add(new LongListSelectorItem
			{
				Item = ListFooter,
				ItemType = LongListSelectorItemType.ListFooter
			});
		}
	}

	private void AddListFooter()
	{
		AddListFooter((ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource);
	}

	private static void RemoveListFooter(IList<LongListSelectorItem> tuples)
	{
		LongListSelectorItem longListSelectorItem = tuples[tuples.Count - 1];
		if (longListSelectorItem != null && longListSelectorItem.ItemType == LongListSelectorItemType.ListFooter)
		{
			tuples.RemoveAt(tuples.Count - 1);
		}
	}

	private void RemoveListFooter()
	{
		RemoveListFooter((ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource);
	}

	private void AddGroup(object groupToAdd, IList tuples)
	{
		if (!(groupToAdd is IEnumerable enumerable))
		{
			return;
		}
		bool flag = false;
		if (GroupHeaderTemplate != null)
		{
			tuples.Add(new LongListSelectorItem
			{
				Item = enumerable,
				ItemType = LongListSelectorItemType.GroupHeader
			});
		}
		foreach (object item in enumerable)
		{
			tuples.Add(new LongListSelectorItem
			{
				Item = item,
				ItemType = LongListSelectorItemType.Item,
				Group = enumerable
			});
			flag = true;
		}
		if (flag || DisplayAllGroups)
		{
			if (GroupFooterTemplate != null)
			{
				tuples.Add(new LongListSelectorItem
				{
					Item = enumerable,
					ItemType = LongListSelectorItemType.GroupFooter
				});
			}
		}
		else if (GroupHeaderTemplate != null)
		{
			tuples.RemoveAt(tuples.Count - 1);
		}
		if (enumerable is INotifyCollectionChanged notifyCollectionChanged && !_groupCollections.Contains(notifyCollectionChanged))
		{
			notifyCollectionChanged.CollectionChanged += OnCollectionChanged;
			_groupCollections.Add(notifyCollectionChanged);
		}
	}

	private void AddGroupHeadersAndFooters(bool addHeaders, bool addFooters)
	{
		int num = 0;
		if (HasListHeader && ShowListHeader)
		{
			num++;
		}
		IEnumerable itemsSource = ItemsSource;
		ObservableCollection<LongListSelectorItem> observableCollection = (ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource;
		if (itemsSource == null)
		{
			return;
		}
		foreach (object item in itemsSource)
		{
			if (item is IEnumerable enumerable)
			{
				int headersAndItemsCountFromGroup = GetHeadersAndItemsCountFromGroup(enumerable);
				if (addHeaders && GroupHeaderTemplate != null && headersAndItemsCountFromGroup > 0)
				{
					observableCollection.Insert(num, new LongListSelectorItem
					{
						Item = item,
						ItemType = LongListSelectorItemType.GroupHeader
					});
				}
				num += headersAndItemsCountFromGroup;
				if (addFooters && GroupFooterTemplate != null && headersAndItemsCountFromGroup > 0)
				{
					observableCollection.Insert(num - 1, new LongListSelectorItem
					{
						Item = item,
						ItemType = LongListSelectorItemType.GroupFooter
					});
				}
			}
		}
	}

	private void AddGroupHeaders()
	{
		AddGroupHeadersAndFooters(addHeaders: true, addFooters: false);
	}

	private void AddGroupFooters()
	{
		AddGroupHeadersAndFooters(addHeaders: false, addFooters: true);
	}

	private void RemoveAllGroupHeadersAndFooters(bool removeHeaders, bool removeFooters)
	{
		ObservableCollection<LongListSelectorItem> observableCollection = (ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource;
		for (int i = 0; i < observableCollection.Count; i++)
		{
			if ((removeHeaders && observableCollection[i].ItemType == LongListSelectorItemType.GroupHeader) || (removeFooters && observableCollection[i].ItemType == LongListSelectorItemType.GroupFooter))
			{
				observableCollection.RemoveAt(i--);
			}
		}
	}

	private void RemoveAllGroupHeaders()
	{
		RemoveAllGroupHeadersAndFooters(removeHeaders: true, removeFooters: false);
	}

	private void RemoveAllGroupFooters()
	{
		RemoveAllGroupHeadersAndFooters(removeHeaders: false, removeFooters: true);
	}

	private void UnsubscribeFromAllCollections()
	{
		if (_rootCollection != null)
		{
			_rootCollection.CollectionChanged -= OnCollectionChanged;
		}
		foreach (INotifyCollectionChanged groupCollection in _groupCollections)
		{
			groupCollection.CollectionChanged -= OnCollectionChanged;
		}
		_rootCollection = null;
		_groupCollections.Clear();
	}

	private void InsertNewGroups(IList newGroups, int newGroupsIndex)
	{
		ObservableCollection<LongListSelectorItem> observableCollection = (ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource;
		List<LongListSelectorItem> list = new List<LongListSelectorItem>();
		foreach (object newGroup in newGroups)
		{
			AddGroup(newGroup, list);
		}
		if (list.Count <= 0)
		{
			return;
		}
		int groupIndexInListBox = GetGroupIndexInListBox(newGroupsIndex);
		foreach (LongListSelectorItem item in list)
		{
			observableCollection.Insert(groupIndexInListBox++, item);
		}
	}

	private void InsertNewItems(IList newItems, int newItemsIndex, IEnumerable group)
	{
		ObservableCollection<LongListSelectorItem> observableCollection = (ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource;
		List<LongListSelectorItem> list = new List<LongListSelectorItem>();
		foreach (object newItem in newItems)
		{
			list.Add(new LongListSelectorItem
			{
				Group = group,
				Item = newItem,
				ItemType = LongListSelectorItemType.Item
			});
		}
		if (group != null)
		{
			int num = 0;
			bool flag = ((IList)group).Count == newItems.Count && !DisplayAllGroups;
			{
				foreach (object item in ItemsSource)
				{
					if (item == group)
					{
						int num2 = GetGroupIndexInListBox(num);
						if (GroupHeaderTemplate != null)
						{
							if (flag)
							{
								observableCollection.Insert(num2, new LongListSelectorItem
								{
									ItemType = LongListSelectorItemType.GroupHeader,
									Item = group
								});
							}
							num2++;
						}
						num2 += newItemsIndex;
						foreach (LongListSelectorItem item2 in list)
						{
							observableCollection.Insert(num2++, item2);
						}
						if (flag && GroupFooterTemplate != null)
						{
							observableCollection.Insert(num2++, new LongListSelectorItem
							{
								ItemType = LongListSelectorItemType.GroupFooter,
								Item = group
							});
						}
					}
					num++;
				}
				return;
			}
		}
		int num3 = newItemsIndex;
		if (HasListHeader && ShowListHeader)
		{
			num3++;
		}
		foreach (LongListSelectorItem item3 in list)
		{
			observableCollection.Insert(num3++, item3);
		}
	}

	private void RemoveOldGroups(IList oldGroups, int oldGroupsIndex)
	{
		ObservableCollection<LongListSelectorItem> observableCollection = (ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource;
		int num = 0;
		if (oldGroupsIndex > 0)
		{
			num = GetGroupIndexInListBox(oldGroupsIndex - 1);
			if (((IList)ItemsSource)[oldGroupsIndex - 1] is IEnumerable enumerable)
			{
				num += GetHeadersAndItemsCountFromGroup(enumerable);
			}
		}
		else if (HasListHeader && ShowListHeader)
		{
			num++;
		}
		int itemsCountFromGroups = GetItemsCountFromGroups(oldGroups);
		for (int i = 0; i < itemsCountFromGroups; i++)
		{
			observableCollection.RemoveAt(num);
		}
		foreach (INotifyCollectionChanged oldGroup in oldGroups)
		{
			oldGroup.CollectionChanged -= OnCollectionChanged;
		}
	}

	private void RemoveOldItems(IList oldItems, int oldItemsIndex, IEnumerable group)
	{
		ObservableCollection<LongListSelectorItem> observableCollection = (ObservableCollection<LongListSelectorItem>)((ItemsControl)_listBox).ItemsSource;
		if (group != null)
		{
			int num = 0;
			{
				foreach (object item in ItemsSource)
				{
					if (item == group)
					{
						int groupIndexInListBox = GetGroupIndexInListBox(num);
						groupIndexInListBox += oldItemsIndex;
						if (GroupHeaderTemplate != null)
						{
							groupIndexInListBox++;
						}
						for (int i = 0; i < oldItems.Count; i++)
						{
							observableCollection.RemoveAt(groupIndexInListBox);
						}
						if (((IList)group).Count == 0 && !DisplayAllGroups)
						{
							if (GroupFooterTemplate != null)
							{
								observableCollection.RemoveAt(groupIndexInListBox);
							}
							if (GroupHeaderTemplate != null)
							{
								observableCollection.RemoveAt(groupIndexInListBox - 1);
							}
						}
					}
					num++;
				}
				return;
			}
		}
		int num2 = oldItemsIndex;
		if (HasListHeader && ShowListHeader)
		{
			num2++;
		}
		for (int j = 0; j < oldItems.Count; j++)
		{
			observableCollection.RemoveAt(num2);
		}
	}

	private int GetGroupIndexInListBox(int indexInLLS)
	{
		int num = 0;
		int num2 = 0;
		if (HasListHeader && ShowListHeader)
		{
			num++;
		}
		IEnumerable itemsSource = ItemsSource;
		if (itemsSource != null)
		{
			foreach (object item in itemsSource)
			{
				if (indexInLLS != num2)
				{
					num2++;
					if (item is IEnumerable enumerable)
					{
						num += GetHeadersAndItemsCountFromGroup(enumerable);
					}
					continue;
				}
				break;
			}
		}
		return num;
	}

	private int GetItemsCountFromGroups(IEnumerable groups)
	{
		int num = 0;
		foreach (object group in groups)
		{
			if (group is IEnumerable enumerable)
			{
				num += GetHeadersAndItemsCountFromGroup(enumerable);
			}
		}
		return num;
	}

	private int GetHeadersAndItemsCountFromGroup(IEnumerable group)
	{
		int num = 0;
		num = ((!(group is IList list)) ? (num + group.Cast<object>().Count()) : (num + list.Count));
		bool flag = num > 0;
		if ((flag || DisplayAllGroups) && GroupHeaderTemplate != null)
		{
			num++;
		}
		if ((flag || DisplayAllGroups) && GroupFooterTemplate != null)
		{
			num++;
		}
		return num;
	}

	private void UpdateItemsTemplate(LongListSelectorItemType itemType, DataTemplate newTemplate)
	{
		if (_listBox == null)
		{
			return;
		}
		IEnumerable<TemplatedListBoxItem> logicalChildrenByType = ((FrameworkElement)(object)_listBox).GetLogicalChildrenByType<TemplatedListBoxItem>(applyTemplates: false);
		foreach (TemplatedListBoxItem item in logicalChildrenByType)
		{
			LongListSelectorItem tuple = item.Tuple;
			if (tuple.ItemType == itemType)
			{
				((ContentControl)item).ContentTemplate = newTemplate;
			}
		}
		switch (itemType)
		{
		case LongListSelectorItemType.ListHeader:
			_listBox.ListHeaderTemplate = newTemplate;
			break;
		case LongListSelectorItemType.ListFooter:
			_listBox.ListFooterTemplate = newTemplate;
			break;
		case LongListSelectorItemType.GroupHeader:
			_listBox.GroupHeaderTemplate = newTemplate;
			break;
		case LongListSelectorItemType.GroupFooter:
			_listBox.GroupFooterTemplate = newTemplate;
			break;
		case LongListSelectorItemType.Item:
			((ItemsControl)_listBox).ItemTemplate = newTemplate;
			break;
		}
	}

	private static void OnDataTemplateChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		LongListSelector longListSelector = (LongListSelector)(object)o;
		if (longListSelector._listBox == null)
		{
			return;
		}
		DataTemplate newTemplate = (DataTemplate)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		if (((DependencyPropertyChangedEventArgs)(ref e)).Property == ListHeaderTemplateProperty)
		{
			longListSelector.UpdateItemsTemplate(LongListSelectorItemType.ListHeader, newTemplate);
			if (((DependencyPropertyChangedEventArgs)(ref e)).OldValue == null)
			{
				longListSelector.AddListHeader();
			}
			else if (((DependencyPropertyChangedEventArgs)(ref e)).NewValue == null && !longListSelector.HasListHeader)
			{
				longListSelector.RemoveListHeader();
			}
		}
		else if (((DependencyPropertyChangedEventArgs)(ref e)).Property == ListFooterTemplateProperty)
		{
			longListSelector.UpdateItemsTemplate(LongListSelectorItemType.ListFooter, newTemplate);
			if (((DependencyPropertyChangedEventArgs)(ref e)).OldValue == null)
			{
				longListSelector.AddListFooter();
			}
			else if (((DependencyPropertyChangedEventArgs)(ref e)).NewValue == null && !longListSelector.HasListHeader)
			{
				longListSelector.RemoveListFooter();
			}
		}
		else if (((DependencyPropertyChangedEventArgs)(ref e)).Property == GroupHeaderProperty)
		{
			longListSelector.UpdateItemsTemplate(LongListSelectorItemType.GroupHeader, newTemplate);
			if (((DependencyPropertyChangedEventArgs)(ref e)).OldValue == null)
			{
				longListSelector.AddGroupHeaders();
			}
			else if (((DependencyPropertyChangedEventArgs)(ref e)).NewValue == null)
			{
				longListSelector.RemoveAllGroupHeaders();
			}
		}
		else if (((DependencyPropertyChangedEventArgs)(ref e)).Property == GroupFooterProperty)
		{
			longListSelector.UpdateItemsTemplate(LongListSelectorItemType.GroupFooter, newTemplate);
			if (((DependencyPropertyChangedEventArgs)(ref e)).OldValue == null)
			{
				longListSelector.AddGroupFooters();
			}
			else if (((DependencyPropertyChangedEventArgs)(ref e)).NewValue == null)
			{
				longListSelector.RemoveAllGroupFooters();
			}
		}
		else if (((DependencyPropertyChangedEventArgs)(ref e)).Property == ItemsTemplateProperty)
		{
			longListSelector.UpdateItemsTemplate(LongListSelectorItemType.Item, newTemplate);
		}
	}

	private static void OnDisplayAllGroupsChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		((LongListSelector)(object)obj).LoadDataIntoListBox();
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		LongListSelectorItem longListSelectorItem = null;
		foreach (LongListSelectorItem addedItem in e.AddedItems)
		{
			if (addedItem.ItemType == LongListSelectorItemType.GroupHeader)
			{
				longListSelectorItem = addedItem;
				break;
			}
		}
		if (longListSelectorItem != null)
		{
			SelectedItem = null;
			DisplayGroupView();
			return;
		}
		SelectionChangedEventHandler selectionChanged = this.SelectionChanged;
		if (selectionChanged == null)
		{
			return;
		}
		List<LongListSelectorItem> list = new List<LongListSelectorItem>();
		List<LongListSelectorItem> list2 = new List<LongListSelectorItem>();
		foreach (LongListSelectorItem addedItem2 in e.AddedItems)
		{
			if (addedItem2.ItemType == LongListSelectorItemType.Item)
			{
				list.Add(addedItem2);
			}
		}
		foreach (LongListSelectorItem removedItem in e.RemovedItems)
		{
			if (removedItem.ItemType == LongListSelectorItemType.Item)
			{
				list2.Add(removedItem);
			}
		}
		selectionChanged.Invoke((object)this, new SelectionChangedEventArgs((IList)list2, (IList)list));
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		IEnumerable enumerable = sender as IEnumerable;
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			if (sender == _rootCollection)
			{
				if (IsFlatList)
				{
					InsertNewItems(e.NewItems, e.NewStartingIndex, null);
				}
				else
				{
					InsertNewGroups(e.NewItems, e.NewStartingIndex);
				}
			}
			else
			{
				InsertNewItems(e.NewItems, e.NewStartingIndex, enumerable);
			}
			break;
		case NotifyCollectionChangedAction.Remove:
			if (sender == _rootCollection)
			{
				if (IsFlatList)
				{
					RemoveOldItems(e.OldItems, e.OldStartingIndex, null);
				}
				else
				{
					RemoveOldGroups(e.OldItems, e.OldStartingIndex);
				}
			}
			else
			{
				RemoveOldItems(e.OldItems, e.OldStartingIndex, enumerable);
			}
			break;
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Reset:
			LoadDataIntoListBox();
			break;
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	private void OnScrollStateChanging(object sender, VisualStateChangedEventArgs e)
	{
		IsScrolling = e.NewState.Name == "Scrolling";
		if (e.NewState.Name == "Scrolling" && this.ScrollingStarted != null)
		{
			this.ScrollingStarted(this, null);
		}
		else if (e.NewState.Name == "NotScrolling" && this.ScrollingCompleted != null)
		{
			this.ScrollingCompleted(this, null);
		}
	}

	private void OnStretchStateChanging(object sender, VisualStateChangedEventArgs e)
	{
		IsStretching = e.NewState.Name == "CompressionBottom" || e.NewState.Name == "CompressionTop";
		if (e.NewState.Name == "CompressionTop" && this.StretchingTop != null)
		{
			this.StretchingTop(this, null);
		}
		else if (e.NewState.Name == "CompressionBottom" && this.StretchingBottom != null)
		{
			this.StretchingBottom(this, null);
		}
		else if (e.NewState.Name == "NoVerticalCompression" && this.StretchingCompleted != null)
		{
			this.StretchingCompleted(this, null);
		}
	}

	private void OnLink(object sender, LinkUnlinkEventArgs e)
	{
		if (this.Link != null)
		{
			this.Link(this, e);
		}
	}

	private void OnUnlink(object sender, LinkUnlinkEventArgs e)
	{
		if (this.Unlink != null)
		{
			this.Unlink(this, e);
		}
	}

	private void OpenPopup()
	{
		SaveSystemState(newSystemTrayVisible: false, newApplicationBarVisible: false);
		BuildPopup();
		AttachToPageEvents();
		_groupSelectorPopup.IsOpen = true;
		((UIElement)this).UpdateLayout();
	}

	private void popup_Opened(object sender, EventArgs e)
	{
		Microsoft.Phone.Controls.SafeRaise.Raise(this.GroupViewOpened, this, () => new GroupViewOpenedEventArgs((ItemsControl)(object)_itemsControl));
	}

	private bool ClosePopup(object selectedGroup, bool raiseEvent)
	{
		if (raiseEvent)
		{
			GroupViewClosingEventArgs args = null;
			Microsoft.Phone.Controls.SafeRaise.Raise(this.GroupViewClosing, this, () => args = new GroupViewClosingEventArgs((ItemsControl)(object)_itemsControl, selectedGroup));
			if (args != null && args.Cancel)
			{
				return false;
			}
		}
		if (_groupSelectorPopup != null)
		{
			RestoreSystemState();
			_groupSelectorPopup.IsOpen = false;
			DetachFromPageEvents();
			_groupSelectorPopup.Child = null;
			_border = null;
			_itemsControl = null;
			_groupSelectorPopup = null;
		}
		return true;
	}

	private void BuildPopup()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		_groupSelectorPopup = new Popup();
		_groupSelectorPopup.Opened += popup_Opened;
		Brush background = ((Control)this).Background;
		SolidColorBrush val = (SolidColorBrush)(object)((background is SolidColorBrush) ? background : null);
		Color val2 = (Color)((FrameworkElement)this).Resources[(object)"PhoneBackgroundColor"];
		if (val != null)
		{
			_ = val.Color;
			Color color = val.Color;
			if (((Color)(ref color)).A > 0)
			{
				val2 = val.Color;
			}
		}
		Border val3 = new Border();
		val3.Background = (Brush)new SolidColorBrush(Color.FromArgb((byte)160, ((Color)(ref val2)).R, ((Color)(ref val2)).G, ((Color)(ref val2)).B));
		_border = val3;
		((UIElement)_border).ManipulationStarted += delegate(object o, ManipulationStartedEventArgs e)
		{
			e.Handled = true;
		};
		((UIElement)_border).ManipulationCompleted += delegate(object o, ManipulationCompletedEventArgs e)
		{
			e.Handled = true;
		};
		((UIElement)_border).ManipulationDelta += delegate(object o, ManipulationDeltaEventArgs e)
		{
			e.Handled = true;
		};
		EventHandler<GestureEventArgs> eventHandler = delegate(object o, GestureEventArgs e)
		{
			e.Handled = true;
		};
		((UIElement)_border).Tap += eventHandler;
		((UIElement)_border).DoubleTap += eventHandler;
		((UIElement)_border).Hold += eventHandler;
		_itemsControl = new LongListSelectorItemsControl();
		((ItemsControl)_itemsControl).ItemTemplate = GroupItemTemplate;
		((ItemsControl)_itemsControl).ItemsPanel = GroupItemsPanel;
		((ItemsControl)_itemsControl).ItemsSource = ItemsSource;
		_itemsControl.GroupSelected += itemsControl_GroupSelected;
		_groupSelectorPopup.Child = (UIElement)(object)_border;
		ScrollViewer val4 = new ScrollViewer();
		val4.HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
		ScrollViewer val5 = val4;
		((FrameworkElement)_itemsControl).HorizontalAlignment = (HorizontalAlignment)1;
		((FrameworkElement)_itemsControl).Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		_border.Child = (UIElement)(object)val5;
		((ContentControl)val5).Content = _itemsControl;
		SetItemsControlSize();
	}

	private void SetItemsControlSize()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		Rect transformedRect = GetTransformedRect();
		if (_border != null)
		{
			((UIElement)_border).RenderTransform = GetTransform();
			((FrameworkElement)_border).Width = ((Rect)(ref transformedRect)).Width;
			((FrameworkElement)_border).Height = ((Rect)(ref transformedRect)).Height;
		}
	}

	private void itemsControl_GroupSelected(object sender, GroupSelectedEventArgs e)
	{
		if (ClosePopup(e.Group, raiseEvent: true))
		{
			ScrollToGroup(e.Group);
		}
	}

	private void AttachToPageEvents()
	{
		UIElement rootVisual = Application.Current.RootVisual;
		PhoneApplicationFrame val = (PhoneApplicationFrame)(object)((rootVisual is PhoneApplicationFrame) ? rootVisual : null);
		if (val != null)
		{
			ref PhoneApplicationPage page = ref _page;
			object content = ((ContentControl)val).Content;
			page = (PhoneApplicationPage)((content is PhoneApplicationPage) ? content : null);
			if (_page != null)
			{
				_page.BackKeyPress += page_BackKeyPress;
				_page.OrientationChanged += page_OrientationChanged;
			}
		}
	}

	private void DetachFromPageEvents()
	{
		if (_page != null)
		{
			_page.BackKeyPress -= page_BackKeyPress;
			_page.OrientationChanged -= page_OrientationChanged;
			_page = null;
		}
	}

	private void page_BackKeyPress(object sender, CancelEventArgs e)
	{
		e.Cancel = true;
		ClosePopup(null, raiseEvent: true);
	}

	private void page_OrientationChanged(object sender, OrientationChangedEventArgs e)
	{
		SetItemsControlSize();
	}

	private static Rect GetTransformedRect()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsLandscape(GetPageOrientation());
		return new Rect(0.0, 0.0, flag ? _screenHeight : _screenWidth, flag ? _screenWidth : _screenHeight);
	}

	private static Transform GetTransform()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		PageOrientation pageOrientation = GetPageOrientation();
		PageOrientation val = pageOrientation;
		if ((int)val != 2 && (int)val != 18)
		{
			if ((int)val == 34)
			{
				CompositeTransform val2 = new CompositeTransform();
				val2.Rotation = -90.0;
				val2.TranslateY = _screenHeight;
				return (Transform)(object)val2;
			}
			return null;
		}
		CompositeTransform val3 = new CompositeTransform();
		val3.Rotation = 90.0;
		val3.TranslateX = _screenWidth;
		return (Transform)(object)val3;
	}

	private static bool IsLandscape(PageOrientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)orientation != 2 && (int)orientation != 18)
		{
			return (int)orientation == 34;
		}
		return true;
	}

	private static PageOrientation GetPageOrientation()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UIElement rootVisual = Application.Current.RootVisual;
		PhoneApplicationFrame val = (PhoneApplicationFrame)(object)((rootVisual is PhoneApplicationFrame) ? rootVisual : null);
		if (val == null)
		{
			return (PageOrientation)0;
		}
		object content = ((ContentControl)val).Content;
		PhoneApplicationPage val2 = (PhoneApplicationPage)((content is PhoneApplicationPage) ? content : null);
		return val2.Orientation;
	}

	private void SaveSystemState(bool newSystemTrayVisible, bool newApplicationBarVisible)
	{
		_systemTrayVisible = SystemTray.IsVisible;
		SystemTray.IsVisible = newSystemTrayVisible;
		UIElement rootVisual = Application.Current.RootVisual;
		PhoneApplicationFrame val = (PhoneApplicationFrame)(object)((rootVisual is PhoneApplicationFrame) ? rootVisual : null);
		if (val != null)
		{
			object content = ((ContentControl)val).Content;
			PhoneApplicationPage val2 = (PhoneApplicationPage)((content is PhoneApplicationPage) ? content : null);
			if (val2 != null && val2.ApplicationBar != null)
			{
				_applicationBarVisible = val2.ApplicationBar.IsVisible;
				val2.ApplicationBar.IsVisible = newApplicationBarVisible;
			}
		}
	}

	private void RestoreSystemState()
	{
		SystemTray.IsVisible = _systemTrayVisible;
		UIElement rootVisual = Application.Current.RootVisual;
		PhoneApplicationFrame val = (PhoneApplicationFrame)(object)((rootVisual is PhoneApplicationFrame) ? rootVisual : null);
		if (val != null)
		{
			object content = ((ContentControl)val).Content;
			PhoneApplicationPage val2 = (PhoneApplicationPage)((content is PhoneApplicationPage) ? content : null);
			if (val2 != null && val2.ApplicationBar != null)
			{
				val2.ApplicationBar.IsVisible = _applicationBarVisible;
			}
		}
	}
}
