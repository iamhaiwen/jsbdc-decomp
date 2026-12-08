using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace Coding4Fun.Phone.Controls;

[ContentProperty("Title")]
public class MetroFlowItem : Control
{
	private const int DefaultStartIndex = 1;

	public static readonly DependencyProperty ImageProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(MetroFlowItem), new PropertyMetadata(new PropertyChangedCallback(OnImageSourceChanged)));

	public static readonly DependencyProperty ImageVisibilityProperty = DependencyProperty.Register("ImageVisibility", typeof(Visibility), typeof(MetroFlowItem), new PropertyMetadata((object)(Visibility)0));

	public static readonly DependencyProperty ImageOpacityProperty = DependencyProperty.Register("ImageOpacity", typeof(double), typeof(MetroFlowItem), new PropertyMetadata((object)1.0));

	public static readonly DependencyProperty ItemIndexStringProperty = DependencyProperty.Register("ItemIndexString", typeof(string), typeof(MetroFlowItem), new PropertyMetadata((object)1.ToString()));

	public static readonly DependencyProperty ItemIndexProperty = DependencyProperty.Register("ItemIndex", typeof(int), typeof(MetroFlowItem), new PropertyMetadata((object)1));

	public static readonly DependencyProperty ItemIndexVisibilityProperty = DependencyProperty.Register("ItemIndexVisibility", typeof(Visibility), typeof(MetroFlowItem), new PropertyMetadata((object)(Visibility)1));

	public static readonly DependencyProperty ItemIndexOpacityProperty = DependencyProperty.Register("ItemIndexOpacity", typeof(double), typeof(MetroFlowItem), new PropertyMetadata((object)0.0));

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(MetroFlowItem), new PropertyMetadata((object)"Lorem ipsum dolor sit amet"));

	public static readonly DependencyProperty TitleVisibilityProperty = DependencyProperty.Register("TitleVisibility", typeof(Visibility), typeof(MetroFlowItem), new PropertyMetadata((object)(Visibility)0));

	public static readonly DependencyProperty TitleOpacityProperty = DependencyProperty.Register("TitleOpacity", typeof(double), typeof(MetroFlowItem), new PropertyMetadata((object)1.0));

	public ImageSource ImageSource
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageProperty, (object)value);
		}
	}

	public Visibility ImageVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ImageVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ImageVisibilityProperty, (object)value);
		}
	}

	public double ImageOpacity
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ImageOpacityProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageOpacityProperty, (object)value);
		}
	}

	public string ItemIndexString
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ItemIndexStringProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ItemIndexStringProperty, (object)value);
		}
	}

	public int ItemIndex
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ItemIndexProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemIndexProperty, (object)value);
			ItemIndexString = ItemIndex.ToString();
		}
	}

	public Visibility ItemIndexVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ItemIndexVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ItemIndexVisibilityProperty, (object)value);
		}
	}

	public double ItemIndexOpacity
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ItemIndexOpacityProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemIndexOpacityProperty, (object)value);
		}
	}

	public string Title
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TitleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TitleProperty, (object)value);
		}
	}

	public Visibility TitleVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(TitleVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TitleVisibilityProperty, (object)value);
		}
	}

	public double TitleOpacity
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(TitleOpacityProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TitleOpacityProperty, (object)value);
		}
	}

	public MetroFlowItem()
	{
		((Control)this).DefaultStyleKey = typeof(MetroFlowItem);
	}

	private static void OnImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MetroFlowItem metroFlowItem)
		{
			((UIElement)metroFlowItem).UpdateLayout();
		}
	}
}
