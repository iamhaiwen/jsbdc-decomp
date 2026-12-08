using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Coding4Fun.Phone.Controls;

public abstract class UserPrompt : ActionPopUp<string, PopUpResult>
{
	private readonly RoundButton _cancelButton;

	protected internal Action MessageChanged;

	public readonly DependencyProperty IsCancelVisibileProperty = DependencyProperty.Register("IsCancelVisible", typeof(bool), typeof(UserPrompt), new PropertyMetadata((object)false, new PropertyChangedCallback(OnCancelButtonVisibilityChanged)));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(string), typeof(UserPrompt), new PropertyMetadata((object)""));

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(UserPrompt), new PropertyMetadata((object)""));

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(UserPrompt), new PropertyMetadata((object)"", new PropertyChangedCallback(OnMesageContentChanged)));

	public bool IsCancelVisible
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsCancelVisibileProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsCancelVisibileProperty, (object)value);
		}
	}

	public string Value
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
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

	public string Message
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MessageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MessageProperty, (object)value);
		}
	}

	protected UserPrompt()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		RoundButton roundButton = new RoundButton();
		_cancelButton = new RoundButton
		{
			ImageSource = (ImageSource)new BitmapImage(new Uri("/Coding4Fun.Phone.Controls;component/Media/icons/appbar.cancel.rest.png", UriKind.RelativeOrAbsolute))
		};
		((ButtonBase)roundButton).Click += new RoutedEventHandler(ok_Click);
		((ButtonBase)_cancelButton).Click += new RoutedEventHandler(cancelled_Click);
		base.ActionPopUpButtons.Add((Button)(object)roundButton);
		base.ActionPopUpButtons.Add((Button)(object)_cancelButton);
		SetCancelButtonVisibility(IsCancelVisible);
	}

	private static void OnMesageContentChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		UserPrompt userPrompt = (UserPrompt)(object)o;
		if (userPrompt != null && ((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue && userPrompt.MessageChanged != null)
		{
			userPrompt.MessageChanged();
		}
	}

	private static void OnCancelButtonVisibilityChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		UserPrompt userPrompt = (UserPrompt)(object)o;
		if (userPrompt != null && ((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			userPrompt.SetCancelButtonVisibility((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
	}

	private void SetCancelButtonVisibility(bool value)
	{
		((UIElement)_cancelButton).Visibility = (Visibility)(!value);
	}

	private void ok_Click(object sender, RoutedEventArgs e)
	{
		OnCompleted(new PopUpEventArgs<string, PopUpResult>
		{
			Result = Value,
			PopUpResult = PopUpResult.Ok
		});
	}

	private void cancelled_Click(object sender, RoutedEventArgs e)
	{
		OnCompleted(new PopUpEventArgs<string, PopUpResult>
		{
			PopUpResult = PopUpResult.Cancelled
		});
	}
}
