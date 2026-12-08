using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace Microsoft.Phone.Controls;

internal sealed class OpacityAnimator
{
	private static readonly PropertyPath OpacityPropertyPath = new PropertyPath("Opacity", new object[0]);

	private readonly Storyboard _sbRunning = new Storyboard();

	private readonly DoubleAnimation _daRunning = new DoubleAnimation();

	private bool _suppressChangeNotification;

	private Action _oneTimeAction;

	public OpacityAnimator(UIElement target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		((Timeline)_sbRunning).Completed += OnCompleted;
		((PresentationFrameworkCollection<Timeline>)(object)_sbRunning.Children).Add((Timeline)(object)_daRunning);
		Storyboard.SetTarget((Timeline)(object)_daRunning, (DependencyObject)(object)target);
		Storyboard.SetTargetProperty((Timeline)(object)_daRunning, OpacityPropertyPath);
	}

	public void GoTo(double targetOpacity, Duration duration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GoTo(targetOpacity, duration, null, null);
	}

	public void GoTo(double targetOpacity, Duration duration, Action completionAction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GoTo(targetOpacity, duration, null, completionAction);
	}

	public void GoTo(double targetOpacity, Duration duration, IEasingFunction easingFunction, Action completionAction)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		_daRunning.To = targetOpacity;
		((Timeline)_daRunning).Duration = duration;
		_daRunning.EasingFunction = easingFunction;
		_sbRunning.Begin();
		_suppressChangeNotification = true;
		_sbRunning.SeekAlignedToLastTick(TimeSpan.Zero);
		_oneTimeAction = completionAction;
	}

	private void OnCompleted(object sender, EventArgs e)
	{
		Action oneTimeAction = _oneTimeAction;
		if (oneTimeAction != null)
		{
			_oneTimeAction = null;
			oneTimeAction();
		}
		if (!_suppressChangeNotification)
		{
			_suppressChangeNotification = false;
		}
	}

	public static void EnsureAnimator(UIElement targetElement, ref Microsoft.Phone.Controls.OpacityAnimator animator)
	{
		if (animator == null)
		{
			animator = new Microsoft.Phone.Controls.OpacityAnimator(targetElement);
		}
		if (animator == null)
		{
			throw new InvalidOperationException("The animation system could not be prepared for the target element.");
		}
	}
}
