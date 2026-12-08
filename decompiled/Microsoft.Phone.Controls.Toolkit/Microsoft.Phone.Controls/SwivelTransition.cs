using System.Windows;

namespace Microsoft.Phone.Controls;

public class SwivelTransition : TransitionElement
{
	public static readonly DependencyProperty ModeProperty = DependencyProperty.Register("Mode", typeof(SwivelTransitionMode), typeof(SwivelTransition), (PropertyMetadata)null);

	public SwivelTransitionMode Mode
	{
		get
		{
			return (SwivelTransitionMode)((DependencyObject)this).GetValue(ModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ModeProperty, (object)value);
		}
	}

	public override ITransition GetTransition(UIElement element)
	{
		return Transitions.Swivel(element, Mode);
	}
}
