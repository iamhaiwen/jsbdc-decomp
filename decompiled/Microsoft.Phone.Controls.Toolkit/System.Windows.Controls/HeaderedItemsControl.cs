using System.Windows.Data;

namespace System.Windows.Controls;

[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(ContentPresenter))]
public class HeaderedItemsControl : ItemsControl
{
	public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register("Header", typeof(object), typeof(HeaderedItemsControl), new PropertyMetadata(new PropertyChangedCallback(OnHeaderPropertyChanged)));

	public static readonly DependencyProperty HeaderTemplateProperty = DependencyProperty.Register("HeaderTemplate", typeof(DataTemplate), typeof(HeaderedItemsControl), new PropertyMetadata(new PropertyChangedCallback(OnHeaderTemplatePropertyChanged)));

	public static readonly DependencyProperty ItemContainerStyleProperty = DependencyProperty.Register("ItemContainerStyle", typeof(Style), typeof(HeaderedItemsControl), new PropertyMetadata((object)null, new PropertyChangedCallback(OnItemContainerStylePropertyChanged)));

	internal bool HeaderIsItem { get; set; }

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
			object value = ((DependencyObject)this).GetValue(HeaderTemplateProperty);
			return (DataTemplate)((value is DataTemplate) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderTemplateProperty, (object)value);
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

	internal ItemsControlHelper ItemsControlHelper { get; private set; }

	private static void OnHeaderPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		HeaderedItemsControl headeredItemsControl = d as HeaderedItemsControl;
		headeredItemsControl.OnHeaderChanged(((DependencyPropertyChangedEventArgs)(ref e)).OldValue, ((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private static void OnHeaderTemplatePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		HeaderedItemsControl headeredItemsControl = d as HeaderedItemsControl;
		object oldValue = ((DependencyPropertyChangedEventArgs)(ref e)).OldValue;
		DataTemplate oldHeaderTemplate = (DataTemplate)((oldValue is DataTemplate) ? oldValue : null);
		object newValue = ((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		DataTemplate newHeaderTemplate = (DataTemplate)((newValue is DataTemplate) ? newValue : null);
		headeredItemsControl.OnHeaderTemplateChanged(oldHeaderTemplate, newHeaderTemplate);
	}

	private static void OnItemContainerStylePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		HeaderedItemsControl headeredItemsControl = d as HeaderedItemsControl;
		object newValue = ((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		Style itemContainerStyle = (Style)((newValue is Style) ? newValue : null);
		headeredItemsControl.ItemsControlHelper.UpdateItemContainerStyle(itemContainerStyle);
	}

	public HeaderedItemsControl()
	{
		((Control)this).DefaultStyleKey = typeof(HeaderedItemsControl);
		ItemsControlHelper = new ItemsControlHelper((ItemsControl)(object)this);
	}

	protected virtual void OnHeaderChanged(object oldHeader, object newHeader)
	{
	}

	protected virtual void OnHeaderTemplateChanged(DataTemplate oldHeaderTemplate, DataTemplate newHeaderTemplate)
	{
	}

	public override void OnApplyTemplate()
	{
		ItemsControlHelper.OnApplyTemplate();
		((FrameworkElement)this).OnApplyTemplate();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		ItemsControlHelper.PrepareContainerForItemOverride(element, ItemContainerStyle);
		PreparePrepareHeaderedItemsControlContainerForItemOverride(element, item, (ItemsControl)(object)this, ItemContainerStyle);
		((ItemsControl)this).PrepareContainerForItemOverride(element, item);
	}

	internal static void PreparePrepareHeaderedItemsControlContainerForItemOverride(DependencyObject element, object item, ItemsControl parent, Style parentItemContainerStyle)
	{
		if (element is HeaderedItemsControl control)
		{
			PrepareHeaderedItemsControlContainer(control, item, parent, parentItemContainerStyle);
		}
	}

	private static void PrepareHeaderedItemsControlContainer(HeaderedItemsControl control, object item, ItemsControl parentItemsControl, Style parentItemContainerStyle)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (control == item)
		{
			return;
		}
		DataTemplate itemTemplate = parentItemsControl.ItemTemplate;
		if (itemTemplate != null)
		{
			((DependencyObject)control).SetValue(ItemsControl.ItemTemplateProperty, (object)itemTemplate);
		}
		if (parentItemContainerStyle != null && HasDefaultValue((Control)(object)control, ItemContainerStyleProperty))
		{
			((DependencyObject)control).SetValue(ItemContainerStyleProperty, (object)parentItemContainerStyle);
		}
		if (control.HeaderIsItem || HasDefaultValue((Control)(object)control, HeaderProperty))
		{
			control.Header = item;
			control.HeaderIsItem = true;
		}
		if (itemTemplate != null)
		{
			((DependencyObject)control).SetValue(HeaderTemplateProperty, (object)itemTemplate);
		}
		if (parentItemContainerStyle != null && ((FrameworkElement)control).Style == null)
		{
			((DependencyObject)control).SetValue(FrameworkElement.StyleProperty, (object)parentItemContainerStyle);
		}
		if (!(itemTemplate is HierarchicalDataTemplate hierarchicalDataTemplate))
		{
			return;
		}
		if (hierarchicalDataTemplate.ItemsSource != null && HasDefaultValue((Control)(object)control, ItemsControl.ItemsSourceProperty))
		{
			DependencyProperty itemsSourceProperty = ItemsControl.ItemsSourceProperty;
			Binding val = new Binding();
			val.Converter = hierarchicalDataTemplate.ItemsSource.Converter;
			val.ConverterCulture = hierarchicalDataTemplate.ItemsSource.ConverterCulture;
			val.ConverterParameter = hierarchicalDataTemplate.ItemsSource.ConverterParameter;
			val.Mode = hierarchicalDataTemplate.ItemsSource.Mode;
			val.NotifyOnValidationError = hierarchicalDataTemplate.ItemsSource.NotifyOnValidationError;
			val.Path = hierarchicalDataTemplate.ItemsSource.Path;
			val.Source = control.Header;
			val.ValidatesOnExceptions = hierarchicalDataTemplate.ItemsSource.ValidatesOnExceptions;
			((FrameworkElement)control).SetBinding(itemsSourceProperty, val);
		}
		if (hierarchicalDataTemplate.IsItemTemplateSet && ((ItemsControl)control).ItemTemplate == itemTemplate)
		{
			((DependencyObject)control).ClearValue(ItemsControl.ItemTemplateProperty);
			if (hierarchicalDataTemplate.ItemTemplate != null)
			{
				((ItemsControl)control).ItemTemplate = hierarchicalDataTemplate.ItemTemplate;
			}
		}
		if (hierarchicalDataTemplate.IsItemContainerStyleSet && control.ItemContainerStyle == parentItemContainerStyle)
		{
			((DependencyObject)control).ClearValue(ItemContainerStyleProperty);
			if (hierarchicalDataTemplate.ItemContainerStyle != null)
			{
				control.ItemContainerStyle = hierarchicalDataTemplate.ItemContainerStyle;
			}
		}
	}

	private static bool HasDefaultValue(Control control, DependencyProperty property)
	{
		return ((DependencyObject)control).ReadLocalValue(property) == DependencyProperty.UnsetValue;
	}
}
