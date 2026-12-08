using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Coding4Fun.Phone.Controls.Binding;

public class TextBinding
{
	public static readonly DependencyProperty UpdateSourceOnChangeProperty = DependencyProperty.RegisterAttached("UpdateSourceOnChange", typeof(bool), typeof(TextBinding), new PropertyMetadata((object)false, new PropertyChangedCallback(OnUpdateSourceOnChangePropertyChanged)));

	public static bool GetUpdateSourceOnChange(DependencyObject obj)
	{
		return (bool)obj.GetValue(UpdateSourceOnChangeProperty);
	}

	public static void SetUpdateSourceOnChange(DependencyObject obj, bool value)
	{
		obj.SetValue(UpdateSourceOnChangeProperty, (object)value);
	}

	private static void OnUpdateSourceOnChangePropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		if (((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			HandleUpdateSourceOnChangeEventAppend(obj, (bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
	}

	private static void HandleUpdateSourceOnChangeEventAppend(object sender, bool value)
	{
		Type type = sender.GetType();
		if ((object)type == typeof(TextBox))
		{
			HandleUpdateSourceOnChangeEventAppendTextBox(sender, value);
		}
		else if ((object)type == typeof(PasswordBox))
		{
			HandleUpdateSourceOnChangeEventAppendPassword(sender, value);
		}
	}

	private static void HandleUpdateSourceOnChangeEventAppendTextBox(object sender, bool value)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		TextBox val = (TextBox)((sender is TextBox) ? sender : null);
		if (val != null)
		{
			if (value)
			{
				val.TextChanged += new TextChangedEventHandler(UpdateSourceOnChangePropertyChanged);
			}
			else
			{
				val.TextChanged -= new TextChangedEventHandler(UpdateSourceOnChangePropertyChanged);
			}
		}
	}

	private static void HandleUpdateSourceOnChangeEventAppendPassword(object sender, bool value)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		PasswordBox val = (PasswordBox)((sender is PasswordBox) ? sender : null);
		if (val != null)
		{
			if (value)
			{
				val.PasswordChanged += new RoutedEventHandler(UpdateSourceOnChangePropertyChanged);
			}
			else
			{
				val.PasswordChanged -= new RoutedEventHandler(UpdateSourceOnChangePropertyChanged);
			}
		}
	}

	private static void UpdateSourceOnChangePropertyChanged(object sender, RoutedEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		DependencyProperty dependancyPropertyForText = GetDependancyPropertyForText(sender);
		if (dependancyPropertyForText != null)
		{
			BindingExpression bindingExpression = ((FrameworkElement)sender).GetBindingExpression(dependancyPropertyForText);
			if (bindingExpression != null)
			{
				bindingExpression.UpdateSource();
			}
		}
	}

	private static DependencyProperty GetDependancyPropertyForText(object sender)
	{
		Type type = sender.GetType();
		DependencyProperty result = null;
		if ((object)type == typeof(TextBox))
		{
			result = TextBox.TextProperty;
		}
		else if ((object)type == typeof(PasswordBox))
		{
			result = PasswordBox.PasswordProperty;
		}
		return result;
	}
}
