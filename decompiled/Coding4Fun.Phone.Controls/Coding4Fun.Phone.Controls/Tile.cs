using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Coding4Fun.Phone.Controls;

[ContentProperty("Content")]
public class Tile : Button
{
	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(Tile), new PropertyMetadata((object)""));

	public static readonly DependencyProperty TextWrappingProperty = DependencyProperty.Register("TextWrapping", typeof(TextWrapping), typeof(Tile), new PropertyMetadata((object)(TextWrapping)1));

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

	public TextWrapping TextWrapping
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (TextWrapping)((DependencyObject)this).GetValue(TextWrappingProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TextWrappingProperty, (object)value);
		}
	}

	public Tile()
	{
		((Control)this).DefaultStyleKey = typeof(Tile);
	}
}
