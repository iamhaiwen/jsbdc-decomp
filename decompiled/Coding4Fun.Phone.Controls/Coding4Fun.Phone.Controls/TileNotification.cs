using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Coding4Fun.Phone.Controls;

[ContentProperty("Content")]
public class TileNotification : Control
{
	public static readonly DependencyProperty ContentProperty = DependencyProperty.Register("Content", typeof(object), typeof(TileNotification), new PropertyMetadata((PropertyChangedCallback)null));

	public object Content
	{
		get
		{
			return ((DependencyObject)this).GetValue(ContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ContentProperty, value);
		}
	}

	public TileNotification()
	{
		((Control)this).DefaultStyleKey = typeof(TileNotification);
	}
}
