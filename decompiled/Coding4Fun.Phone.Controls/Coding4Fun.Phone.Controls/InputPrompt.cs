using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace Coding4Fun.Phone.Controls;

public class InputPrompt : UserPrompt
{
	private const string InputBoxName = "inputBox";

	protected TextBox InputBox;

	public static readonly DependencyProperty InputScopeProperty = DependencyProperty.Register("InputScope", typeof(InputScope), typeof(InputPrompt), (PropertyMetadata)null);

	public static readonly DependencyProperty IsSubmitOnEnterKeyProperty = DependencyProperty.Register("IsSubmitOnEnterKey", typeof(bool), typeof(InputPrompt), new PropertyMetadata((object)true, new PropertyChangedCallback(OnIsSubmitOnEnterKeyPropertyChanged)));

	public InputScope InputScope
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (InputScope)((DependencyObject)this).GetValue(InputScopeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InputScopeProperty, (object)value);
		}
	}

	public bool IsSubmitOnEnterKey
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSubmitOnEnterKeyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsSubmitOnEnterKeyProperty, (object)value);
		}
	}

	public InputPrompt()
	{
		((Control)this).DefaultStyleKey = typeof(InputPrompt);
	}

	public override void OnApplyTemplate()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		base.OnApplyTemplate();
		ref TextBox inputBox = ref InputBox;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("inputBox");
		inputBox = (TextBox)(object)((templateChild is TextBox) ? templateChild : null);
		if (InputBox != null)
		{
			Binding val = new Binding();
			val.Source = InputBox;
			val.Path = new PropertyPath("Text", new object[0]);
			Binding val2 = val;
			((FrameworkElement)this).SetBinding(UserPrompt.ValueProperty, val2);
			HookUpEventForIsSubmitOnEnterKey();
			ThreadPool.QueueUserWorkItem(DelayInputSelect);
		}
	}

	private void DelayInputSelect(object value)
	{
		Thread.Sleep(250);
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
		{
			((Control)InputBox).Focus();
			InputBox.SelectAll();
		});
	}

	private static void OnIsSubmitOnEnterKeyPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is InputPrompt inputPrompt)
		{
			inputPrompt.HookUpEventForIsSubmitOnEnterKey();
		}
	}

	private void HookUpEventForIsSubmitOnEnterKey()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		ref TextBox inputBox = ref InputBox;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("inputBox");
		inputBox = (TextBox)(object)((templateChild is TextBox) ? templateChild : null);
		if (InputBox != null)
		{
			((UIElement)InputBox).KeyDown -= new KeyEventHandler(InputBoxKeyDown);
			if (IsSubmitOnEnterKey)
			{
				((UIElement)InputBox).KeyDown += new KeyEventHandler(InputBoxKeyDown);
			}
		}
	}

	private void InputBoxKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			OnCompleted(new PopUpEventArgs<string, PopUpResult>
			{
				Result = base.Value,
				PopUpResult = PopUpResult.Ok
			});
		}
	}
}
