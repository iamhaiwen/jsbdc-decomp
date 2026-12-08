using System.Windows;
using System.Windows.Controls;

namespace Coding4Fun.Phone.Controls;

public class MessagePrompt : UserPrompt
{
	public static readonly DependencyProperty BodyProperty = DependencyProperty.Register("Body", typeof(object), typeof(MessagePrompt), new PropertyMetadata((PropertyChangedCallback)null));

	public object Body
	{
		get
		{
			return ((DependencyObject)this).GetValue(BodyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BodyProperty, value);
		}
	}

	public MessagePrompt()
	{
		((Control)this).DefaultStyleKey = typeof(MessagePrompt);
		MessageChanged = SetBodyMessage;
	}

	protected internal void SetBodyMessage()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		TextBlock val = new TextBlock();
		val.Text = base.Message;
		val.TextWrapping = (TextWrapping)2;
		Body = val;
	}
}
