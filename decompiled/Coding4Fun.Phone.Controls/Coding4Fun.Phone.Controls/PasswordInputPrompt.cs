using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Coding4Fun.Phone.Controls;

public class PasswordInputPrompt : InputPrompt
{
	private readonly StringBuilder _inputText = new StringBuilder();

	public static readonly DependencyProperty PasswordCharProperty = DependencyProperty.Register("PasswordChar", typeof(char), typeof(PasswordInputPrompt), new PropertyMetadata((object)'●'));

	public char PasswordChar
	{
		get
		{
			return (char)((DependencyObject)this).GetValue(PasswordCharProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PasswordCharProperty, (object)value);
		}
	}

	public PasswordInputPrompt()
	{
		((Control)this).DefaultStyleKey = typeof(PasswordInputPrompt);
	}

	public override void OnApplyTemplate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		base.OnApplyTemplate();
		if (InputBox != null)
		{
			InputBox.TextChanged += new TextChangedEventHandler(InputBox_TextChanged);
		}
	}

	private void InputBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		int num = InputBox.Text.Length - _inputText.Length;
		if (num < 0)
		{
			num *= -1;
			int num2 = InputBox.SelectionStart + 1 - num;
			if (num2 < 0)
			{
				num2 = 0;
			}
			_inputText.Remove(num2, num);
			base.Value = _inputText.ToString();
		}
		else if (num > 0)
		{
			int selectionStart = InputBox.SelectionStart;
			string value = InputBox.Text.Substring(InputBox.SelectionStart - 1, num);
			_inputText.Append(value);
			base.Value = _inputText.ToString();
			if (InputBox.Text.Length >= 2)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Insert(0, PasswordChar.ToString(), InputBox.Text.Length - 1);
				stringBuilder.Append(value);
				InputBox.Text = stringBuilder.ToString();
			}
			InputBox.SelectionStart = selectionStart;
		}
	}
}
