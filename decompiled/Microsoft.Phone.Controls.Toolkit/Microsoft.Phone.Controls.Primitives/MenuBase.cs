using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Phone.Controls.Primitives;

[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(MenuItem))]
public abstract class MenuBase : ItemsControl
{
	public static readonly DependencyProperty ItemContainerStyleProperty = DependencyProperty.Register("ItemContainerStyle", typeof(Style), typeof(MenuBase), (PropertyMetadata)null);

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

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		if (!(item is MenuItem))
		{
			return item is Separator;
		}
		return true;
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new MenuItem();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		((ItemsControl)this).PrepareContainerForItemOverride(element, item);
		if (!(element is MenuItem menuItem))
		{
			return;
		}
		menuItem.ParentMenuBase = this;
		if (menuItem != item)
		{
			DataTemplate itemTemplate = ((ItemsControl)this).ItemTemplate;
			Style itemContainerStyle = ItemContainerStyle;
			if (itemTemplate != null)
			{
				((DependencyObject)menuItem).SetValue(ItemsControl.ItemTemplateProperty, (object)itemTemplate);
			}
			if (itemContainerStyle != null && HasDefaultValue((Control)(object)menuItem, HeaderedItemsControl.ItemContainerStyleProperty))
			{
				((DependencyObject)menuItem).SetValue(HeaderedItemsControl.ItemContainerStyleProperty, (object)itemContainerStyle);
			}
			if (HasDefaultValue((Control)(object)menuItem, HeaderedItemsControl.HeaderProperty))
			{
				menuItem.Header = item;
			}
			if (itemTemplate != null)
			{
				((DependencyObject)menuItem).SetValue(HeaderedItemsControl.HeaderTemplateProperty, (object)itemTemplate);
			}
			if (itemContainerStyle != null)
			{
				((DependencyObject)menuItem).SetValue(FrameworkElement.StyleProperty, (object)itemContainerStyle);
			}
		}
	}

	private static bool HasDefaultValue(Control control, DependencyProperty property)
	{
		return ((DependencyObject)control).ReadLocalValue(property) == DependencyProperty.UnsetValue;
	}
}
