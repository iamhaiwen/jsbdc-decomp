using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Microsoft.Phone.Controls.Primitives;

public class TemplatedListBox : ListBox
{
	public DataTemplate ListHeaderTemplate { get; set; }

	public DataTemplate ListFooterTemplate { get; set; }

	public DataTemplate GroupHeaderTemplate { get; set; }

	public DataTemplate GroupFooterTemplate { get; set; }

	public event EventHandler<LinkUnlinkEventArgs> Link;

	public event EventHandler<LinkUnlinkEventArgs> Unlink;

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new TemplatedListBoxItem();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		((Selector)this).PrepareContainerForItemOverride(element, item);
		DataTemplate contentTemplate = null;
		if (item is LongListSelectorItem longListSelectorItem)
		{
			switch (longListSelectorItem.ItemType)
			{
			case LongListSelectorItemType.ListHeader:
				contentTemplate = ListHeaderTemplate;
				break;
			case LongListSelectorItemType.ListFooter:
				contentTemplate = ListFooterTemplate;
				break;
			case LongListSelectorItemType.GroupHeader:
				contentTemplate = GroupHeaderTemplate;
				break;
			case LongListSelectorItemType.GroupFooter:
				contentTemplate = GroupFooterTemplate;
				break;
			case LongListSelectorItemType.Item:
				contentTemplate = ((ItemsControl)this).ItemTemplate;
				break;
			}
			TemplatedListBoxItem templatedListBoxItem = (TemplatedListBoxItem)(object)element;
			((ContentControl)templatedListBoxItem).Content = longListSelectorItem.Item;
			templatedListBoxItem.Tuple = longListSelectorItem;
			((ContentControl)templatedListBoxItem).ContentTemplate = contentTemplate;
			ContentPresenter firstLogicalChildByType = ((FrameworkElement)(object)templatedListBoxItem).GetFirstLogicalChildByType<ContentPresenter>(applyTemplates: true);
			EventHandler<LinkUnlinkEventArgs> link = this.Link;
			if (firstLogicalChildByType != null)
			{
				link?.Invoke(this, new LinkUnlinkEventArgs(firstLogicalChildByType));
			}
		}
	}

	protected override void ClearContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		if (item is LongListSelectorItem)
		{
			ContentPresenter firstLogicalChildByType = TemplatedVisualTreeExtensions.GetFirstLogicalChildByType<ContentPresenter>((FrameworkElement)element, applyTemplates: true);
			EventHandler<LinkUnlinkEventArgs> unlink = this.Unlink;
			if (firstLogicalChildByType != null)
			{
				unlink?.Invoke(this, new LinkUnlinkEventArgs(firstLogicalChildByType));
			}
		}
		((Selector)this).ClearContainerForItemOverride(element, item);
	}
}
