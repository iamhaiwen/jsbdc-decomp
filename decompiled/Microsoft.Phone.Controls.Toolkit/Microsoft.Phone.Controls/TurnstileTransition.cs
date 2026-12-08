using System.Windows;

namespace Microsoft.Phone.Controls;

public class TurnstileTransition : TransitionElement
{
	public static readonly DependencyProperty ModeProperty = DependencyProperty.Register("Mode", typeof(TurnstileTransitionMode), typeof(TurnstileTransition), (PropertyMetadata)null);

	public TurnstileTransitionMode Mode
	{
		get
		{
			return (TurnstileTransitionMode)((DependencyObject)this).GetValue(ModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ModeProperty, (object)value);
		}
	}

	public override ITransition GetTransition(UIElement element)
	{
		return Transitions.Turnstile(element, Mode);
	}
}
