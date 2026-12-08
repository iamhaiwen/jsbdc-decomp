using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Phone.Controls;

[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(MultiselectList))]
public class MultiselectList : ItemsControl
{
	private SelectionChangedEventHandler m_SelectionChanged;

	private DependencyPropertyChangedEventHandler m_IsSelectionEnabledChanged;

	public static readonly DependencyProperty IsInSelectionModeProperty = DependencyProperty.Register("IsSelectionEnabled", typeof(bool), typeof(MultiselectList), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsSelectionEnabledPropertyChanged)));

	public static readonly DependencyProperty ItemInfoTemplateProperty = DependencyProperty.Register("ItemInfoTemplate", typeof(DataTemplate), typeof(MultiselectList), new PropertyMetadata((object)null, (PropertyChangedCallback)null));

	public static readonly DependencyProperty ItemContainerStyleProperty = DependencyProperty.Register("ItemContainerStyle", typeof(Style), typeof(MultiselectList), new PropertyMetadata((object)null, (PropertyChangedCallback)null));

	public IList SelectedItems { get; private set; }

	public bool IsSelectionEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsInSelectionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsInSelectionModeProperty, (object)value);
		}
	}

	public DataTemplate ItemInfoTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ItemInfoTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemInfoTemplateProperty, (object)value);
		}
	}

	public Style ItemContainerStyle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (Style)((DependencyObject)this).GetValue(ItemContainerStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemContainerStyleProperty, (object)value);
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

	public event DependencyPropertyChangedEventHandler IsSelectionEnabledChanged
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			DependencyPropertyChangedEventHandler val = this.m_IsSelectionEnabledChanged;
			DependencyPropertyChangedEventHandler val2;
			do
			{
				val2 = val;
				DependencyPropertyChangedEventHandler value2 = (DependencyPropertyChangedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_IsSelectionEnabledChanged, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			DependencyPropertyChangedEventHandler val = this.m_IsSelectionEnabledChanged;
			DependencyPropertyChangedEventHandler val2;
			do
			{
				val2 = val;
				DependencyPropertyChangedEventHandler value2 = (DependencyPropertyChangedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_IsSelectionEnabledChanged, value2, val2);
			}
			while (val != val2);
		}
	}

	private static void OnIsSelectionEnabledPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		MultiselectList multiselectList = (MultiselectList)(object)obj;
		if ((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue)
		{
			multiselectList.OpenSelection();
		}
		else
		{
			if (multiselectList.SelectedItems.Count > 0)
			{
				IList list = new List<object>();
				foreach (object selectedItem in multiselectList.SelectedItems)
				{
					list.Add(selectedItem);
				}
				for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)multiselectList).Items).Count; i++)
				{
					if (multiselectList.SelectedItems.Count <= 0)
					{
						break;
					}
					MultiselectItem multiselectItem = (MultiselectItem)(object)((ItemsControl)multiselectList).ItemContainerGenerator.ContainerFromIndex(i);
					if (multiselectItem != null && multiselectItem.IsSelected)
					{
						multiselectItem._canTriggerSelectionChanged = false;
						multiselectItem.IsSelected = false;
						multiselectItem._canTriggerSelectionChanged = true;
					}
				}
				multiselectList.SelectedItems.Clear();
				multiselectList.OnSelectionChanged(list, new object[0]);
			}
			multiselectList.CloseSelection();
		}
		DependencyPropertyChangedEventHandler isSelectionEnabledChanged = multiselectList.IsSelectionEnabledChanged;
		if (isSelectionEnabledChanged != null)
		{
			isSelectionEnabledChanged.Invoke((object)obj, e);
		}
	}

	public MultiselectList()
	{
		((Control)this).DefaultStyleKey = typeof(MultiselectList);
		SelectedItems = new List<object>();
	}

	internal void OnSelectionChanged(IList removedItems, IList addedItems)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (SelectedItems.Count <= 0)
		{
			IsSelectionEnabled = false;
		}
		else if (SelectedItems.Count == 1 && removedItems.Count == 0)
		{
			IsSelectionEnabled = true;
		}
		SelectionChangedEventHandler selectionChanged = this.SelectionChanged;
		if (selectionChanged != null)
		{
			selectionChanged.Invoke((object)this, new SelectionChangedEventArgs(removedItems, addedItems));
		}
	}

	private void OpenSelection()
	{
		IList<WeakReference> itemsInViewPort = ItemsControlExtensions.GetItemsInViewPort((ItemsControl)(object)this);
		foreach (WeakReference item in itemsInViewPort)
		{
			MultiselectItem multiselectItem = (MultiselectItem)item.Target;
			multiselectItem.State = SelectionEnabledState.Opened;
			multiselectItem.UpdateVisualState(useTransitions: true);
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
		{
			for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count; i++)
			{
				MultiselectItem multiselectItem2 = (MultiselectItem)(object)((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(i);
				if (multiselectItem2 != null)
				{
					multiselectItem2.State = SelectionEnabledState.Opened;
					multiselectItem2.UpdateVisualState(useTransitions: false);
				}
			}
		});
	}

	private void CloseSelection()
	{
		IList<WeakReference> itemsInViewPort = ItemsControlExtensions.GetItemsInViewPort((ItemsControl)(object)this);
		foreach (WeakReference item in itemsInViewPort)
		{
			MultiselectItem multiselectItem = (MultiselectItem)item.Target;
			multiselectItem.State = SelectionEnabledState.Closed;
			multiselectItem.UpdateVisualState(useTransitions: true);
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
		{
			for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count; i++)
			{
				MultiselectItem multiselectItem2 = (MultiselectItem)(object)((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(i);
				if (multiselectItem2 != null)
				{
					multiselectItem2.State = SelectionEnabledState.Closed;
					multiselectItem2.UpdateVisualState(useTransitions: false);
				}
			}
		});
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new MultiselectItem();
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is MultiselectItem;
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		((ItemsControl)this).PrepareContainerForItemOverride(element, item);
		MultiselectItem multiselectItem = (MultiselectItem)(object)element;
		((FrameworkElement)multiselectItem).Style = ItemContainerStyle;
		multiselectItem._isBeingVirtualized = true;
		multiselectItem.IsSelected = SelectedItems.Contains(item);
		multiselectItem.State = (IsSelectionEnabled ? SelectionEnabledState.Opened : SelectionEnabledState.Closed);
		multiselectItem.UpdateVisualState(useTransitions: false);
		multiselectItem._isBeingVirtualized = false;
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		((ItemsControl)this).OnItemsChanged(e);
		if (SelectedItems.Count <= 0)
		{
			return;
		}
		IList list = new List<object>();
		for (int i = 0; i < SelectedItems.Count; i++)
		{
			object obj = SelectedItems[i];
			if (!((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Contains(obj))
			{
				SelectedItems.Remove(obj);
				list.Add(obj);
				i--;
			}
		}
		OnSelectionChanged(list, new object[0]);
	}
}
