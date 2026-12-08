using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Microsoft.Phone.Controls;

internal sealed class TransformAnimator
{
	private static readonly PropertyPath TranslateXPropertyPath = new PropertyPath("X", new object[0]);

	private readonly Storyboard _sbRunning = new Storyboard();

	private readonly DoubleAnimation _daRunning = new DoubleAnimation();

	private TranslateTransform _transform;

	private Action _oneTimeAction;

	public double CurrentOffset => _transform.X;

	public TransformAnimator(TranslateTransform translateTransform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		_transform = translateTransform;
		((Timeline)_sbRunning).Completed += OnCompleted;
		((PresentationFrameworkCollection<Timeline>)(object)_sbRunning.Children).Add((Timeline)(object)_daRunning);
		Storyboard.SetTarget((Timeline)(object)_daRunning, (DependencyObject)(object)_transform);
		Storyboard.SetTargetProperty((Timeline)(object)_daRunning, TranslateXPropertyPath);
	}

	public void GoTo(double targetOffset, Duration duration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GoTo(targetOffset, duration, null, null);
	}

	public void GoTo(double targetOffset, Duration duration, Action completionAction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GoTo(targetOffset, duration, null, completionAction);
	}

	public void GoTo(double targetOffset, Duration duration, IEasingFunction easingFunction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GoTo(targetOffset, duration, easingFunction, null);
	}

	public void GoTo(double targetOffset, Duration duration, IEasingFunction easingFunction, Action completionAction)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		_daRunning.To = targetOffset;
		((Timeline)_daRunning).Duration = duration;
		_daRunning.EasingFunction = easingFunction;
		_sbRunning.Begin();
		_sbRunning.SeekAlignedToLastTick(TimeSpan.Zero);
		_oneTimeAction = completionAction;
	}

	public void UpdateEasingFunction(IEasingFunction ease)
	{
		if (_daRunning != null && _daRunning.EasingFunction != ease)
		{
			_daRunning.EasingFunction = ease;
		}
	}

	public void UpdateDuration(Duration duration)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (_daRunning != null)
		{
			((Timeline)_daRunning).Duration = duration;
		}
	}

	private void OnCompleted(object sender, EventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Action oneTimeAction = _oneTimeAction;
		if (oneTimeAction != null && (int)_sbRunning.GetCurrentState() != 0)
		{
			_oneTimeAction = null;
			oneTimeAction();
		}
	}

	public static void EnsureAnimator(FrameworkElement targetElement, ref Microsoft.Phone.Controls.TransformAnimator animator)
	{
		if (animator == null)
		{
			TranslateTransform translateTransform = GetTranslateTransform((UIElement)(object)targetElement);
			if (translateTransform != null)
			{
				animator = new Microsoft.Phone.Controls.TransformAnimator(translateTransform);
			}
		}
		if (animator == null)
		{
			throw new InvalidOperationException("The animation system could not be prepared for the target element.");
		}
	}

	public static TranslateTransform GetTranslateTransform(UIElement container)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		Transform renderTransform = container.RenderTransform;
		TranslateTransform val = (TranslateTransform)(object)((renderTransform is TranslateTransform) ? renderTransform : null);
		if (val == null)
		{
			if (container.RenderTransform == null)
			{
				val = (TranslateTransform)(object)(container.RenderTransform = (Transform)new TranslateTransform());
			}
			else if (container.RenderTransform is TransformGroup)
			{
				Transform renderTransform2 = container.RenderTransform;
				TransformGroup val3 = (TransformGroup)(object)((renderTransform2 is TransformGroup) ? renderTransform2 : null);
				val = ((IEnumerable<Transform>)val3.Children).Where((Transform t) => t is TranslateTransform).Select((Func<Transform, TranslateTransform>)((Transform t) => (TranslateTransform)t)).FirstOrDefault();
				if (val == null)
				{
					val = new TranslateTransform();
					((PresentationFrameworkCollection<Transform>)(object)val3.Children).Add((Transform)(object)val);
				}
			}
			else
			{
				TransformGroup val4 = new TransformGroup();
				Transform renderTransform3 = container.RenderTransform;
				container.RenderTransform = null;
				((PresentationFrameworkCollection<Transform>)(object)val4.Children).Add(renderTransform3);
				val = new TranslateTransform();
				((PresentationFrameworkCollection<Transform>)(object)val4.Children).Add((Transform)(object)val);
				container.RenderTransform = (Transform)(object)val4;
			}
		}
		return val;
	}
}
