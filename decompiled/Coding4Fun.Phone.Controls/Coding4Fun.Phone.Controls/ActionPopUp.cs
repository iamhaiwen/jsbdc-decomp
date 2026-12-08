using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Coding4Fun.Phone.Controls;

public class ActionPopUp<T, TPopUpResult> : PopUp<T, TPopUpResult>
{
	private const string ActionButtonAreaName = "actionButtonArea";

	protected Panel ActionButtonArea;

	public readonly DependencyProperty ActionPopUpButtonsProperty = DependencyProperty.Register("ActionPopUpButtons", typeof(List<Button>), typeof(ActionPopUp<T, TPopUpResult>), new PropertyMetadata((object)new List<Button>(), new PropertyChangedCallback(OnActionPopUpButtonsChanged)));

	public List<Button> ActionPopUpButtons
	{
		get
		{
			return (List<Button>)((DependencyObject)this).GetValue(ActionPopUpButtonsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ActionPopUpButtonsProperty, (object)value);
		}
	}

	public override void OnApplyTemplate()
	{
		((Control)this).Focus();
		base.OnApplyTemplate();
		ref Panel actionButtonArea = ref ActionButtonArea;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("actionButtonArea");
		actionButtonArea = (Panel)(object)((templateChild is Panel) ? templateChild : null);
		SetButtons();
	}

	private static void OnActionPopUpButtonsChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		ActionPopUp<T, TPopUpResult> actionPopUp = (ActionPopUp<T, TPopUpResult>)(object)o;
		if (actionPopUp != null && ((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			actionPopUp.SetButtons();
		}
	}

	private void SetButtons()
	{
		if (ActionButtonArea == null)
		{
			return;
		}
		((PresentationFrameworkCollection<UIElement>)(object)ActionButtonArea.Children).Clear();
		foreach (Button actionPopUpButton in ActionPopUpButtons)
		{
			((PresentationFrameworkCollection<UIElement>)(object)ActionButtonArea.Children).Add((UIElement)(object)actionPopUpButton);
		}
	}
}
