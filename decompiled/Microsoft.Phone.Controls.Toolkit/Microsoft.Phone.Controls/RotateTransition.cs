using System.Windows;

namespace Microsoft.Phone.Controls;

public class RotateTransition : TransitionElement
{
	public static readonly DependencyProperty ModeProperty = DependencyProperty.Register("Mode", typeof(RotateTransitionMode), typeof(RotateTransition), (PropertyMetadata)null);

	public RotateTransitionMode Mode
	{
		get
		{
			return (RotateTransitionMode)((DependencyObject)this).GetValue(ModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ModeProperty, (object)value);
		}
	}

	public override ITransition GetTransition(UIElement element)
	{
		return Transitions.Rotate(element, Mode);
	}
}
