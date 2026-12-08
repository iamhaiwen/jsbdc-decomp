using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Clarity.Phone.Extensions;

namespace Coding4Fun.Phone.Controls;

public class ToastPrompt : PopUp<string, PopUpResult>
{
	private const string ToastImageName = "ToastImage";

	protected Image ToastImage;

	private readonly Timer _timer;

	private TranslateTransform _translate;

	public static readonly DependencyProperty MillisecondsUntilHiddenProperty = DependencyProperty.Register("MillisecondsUntilHidden", typeof(int), typeof(ToastPrompt), new PropertyMetadata((object)4000));

	public static readonly DependencyProperty IsTimerEnabledProperty = DependencyProperty.Register("IsTimerEnabled", typeof(bool), typeof(ToastPrompt), new PropertyMetadata((object)true));

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(ToastPrompt), new PropertyMetadata((object)""));

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(ToastPrompt), new PropertyMetadata((object)""));

	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ToastPrompt), new PropertyMetadata(new PropertyChangedCallback(OnImageSource)));

	public static readonly DependencyProperty TextOrientationProperty = DependencyProperty.Register("TextOrientation", typeof(Orientation), typeof(ToastPrompt), new PropertyMetadata((object)(Orientation)1));

	public static readonly DependencyProperty TextWrappingProperty = DependencyProperty.Register("TextWrapping", typeof(TextWrapping), typeof(ToastPrompt), new PropertyMetadata((object)(TextWrapping)1, new PropertyChangedCallback(OnTextWrapping)));

	public int MillisecondsUntilHidden
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(MillisecondsUntilHiddenProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MillisecondsUntilHiddenProperty, (object)value);
		}
	}

	public bool IsTimerEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsTimerEnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsTimerEnabledProperty, (object)value);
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

	public ImageSource ImageSource
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceProperty, (object)value);
		}
	}

	public Orientation TextOrientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(TextOrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TextOrientationProperty, (object)value);
		}
	}

	public TextWrapping TextWrapping
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (TextWrapping)((DependencyObject)this).GetValue(TextWrappingProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TextWrappingProperty, (object)value);
		}
	}

	public ToastPrompt()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(ToastPrompt);
		base.IsAppBarVisible = true;
		base.IsBackKeyOverride = true;
		base.Overlay = (Brush)Application.Current.Resources[(object)"TransparentBrush"];
		base.AnimationType = DialogService.AnimationTypes.SlideHorizontal;
		((UIElement)this).ManipulationStarted += ToastPrompt_ManipulationStarted;
		((UIElement)this).ManipulationDelta += ToastPrompt_ManipulationDelta;
		((UIElement)this).ManipulationCompleted += ToastPrompt_ManipulationCompleted;
		_timer = new Timer(_timer_Tick);
		base.Opened += ToastPrompt_Opened;
	}

	private void ToastPrompt_ManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Point translation = e.TotalManipulation.Translation;
		if (!(((Point)(ref translation)).X > 200.0))
		{
			Point linearVelocity = e.FinalVelocities.LinearVelocity;
			if (!(((Point)(ref linearVelocity)).X > 1000.0))
			{
				Point translation2 = e.TotalManipulation.Translation;
				if (((Point)(ref translation2)).X < 20.0)
				{
					OnCompleted(new PopUpEventArgs<string, PopUpResult>
					{
						PopUpResult = PopUpResult.Ok
					});
				}
				else
				{
					_translate.X = 0.0;
					StartTimer();
				}
				return;
			}
		}
		OnCompleted(new PopUpEventArgs<string, PopUpResult>
		{
			PopUpResult = PopUpResult.UserDismissed
		});
	}

	private void ToastPrompt_ManipulationDelta(object sender, ManipulationDeltaEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		TranslateTransform translate = _translate;
		double x = translate.X;
		Point translation = e.DeltaManipulation.Translation;
		translate.X = x + ((Point)(ref translation)).X;
		if (_translate.X < 0.0)
		{
			_translate.X = 0.0;
		}
	}

	private void StartTimer()
	{
		if (_timer != null)
		{
			_timer.Change(TimeSpan.FromMilliseconds(MillisecondsUntilHidden), TimeSpan.FromMilliseconds(-1.0));
		}
	}

	private void PauseTimer()
	{
		if (_timer != null)
		{
			_timer.Change(TimeSpan.FromMilliseconds(-1.0), TimeSpan.FromMilliseconds(-1.0));
		}
	}

	private void ToastPrompt_ManipulationStarted(object sender, ManipulationStartedEventArgs e)
	{
		PauseTimer();
	}

	public override void OnApplyTemplate()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		base.OnApplyTemplate();
		_translate = new TranslateTransform();
		((UIElement)this).RenderTransform = (Transform)(object)_translate;
		ref Image toastImage = ref ToastImage;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("ToastImage");
		toastImage = (Image)(object)((templateChild is Image) ? templateChild : null);
		if (ToastImage != null && ImageSource != null)
		{
			ToastImage.Source = ImageSource;
			SetImageVisibility(ImageSource);
		}
		SetTextOrientation(TextWrapping);
	}

	public override void Show()
	{
		if (IsTimerEnabled)
		{
			base.Show();
		}
	}

	private void ToastPrompt_Opened(object sender, EventArgs e)
	{
		StartTimer();
	}

	private void _timer_Tick(object state)
	{
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
		{
			OnCompleted(new PopUpEventArgs<string, PopUpResult>
			{
				PopUpResult = PopUpResult.NoResponse
			});
		});
	}

	public override void OnCompleted(PopUpEventArgs<string, PopUpResult> result)
	{
		PauseTimer();
		base.OnCompleted(result);
	}

	private static void OnTextWrapping(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (o is ToastPrompt { ToastImage: not null } toastPrompt)
		{
			toastPrompt.SetTextOrientation((TextWrapping)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
	}

	private static void OnImageSource(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		if (o is ToastPrompt { ToastImage: not null } toastPrompt)
		{
			object newValue = ((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
			toastPrompt.SetImageVisibility((ImageSource)((newValue is ImageSource) ? newValue : null));
		}
	}

	private void SetImageVisibility(ImageSource source)
	{
		((UIElement)ToastImage).Visibility = (Visibility)(source == null);
	}

	private void SetTextOrientation(TextWrapping value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)value == 2)
		{
			TextOrientation = (Orientation)0;
		}
	}
}
