using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;

namespace Clarity.Phone.Extensions;

public class DialogService
{
	public enum AnimationTypes
	{
		Slide,
		SlideHorizontal,
		Swivel,
		SwivelHorizontal
	}

	private const string SlideUpStoryboard = "\r\n        <Storyboard  xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\">\r\n                <EasingDoubleKeyFrame KeyTime=\"0\" Value=\"150\"/>\r\n                <EasingDoubleKeyFrame KeyTime=\"0:0:0.35\" Value=\"0\">\r\n                    <EasingDoubleKeyFrame.EasingFunction>\r\n                        <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                    </EasingDoubleKeyFrame.EasingFunction>\r\n                </EasingDoubleKeyFrame>\r\n            </DoubleAnimationUsingKeyFrames>\r\n            <DoubleAnimation Storyboard.TargetProperty=\"(UIElement.Opacity)\" From=\"0\" To=\"1\" Duration=\"0:0:0.350\">\r\n                <DoubleAnimation.EasingFunction>\r\n                    <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                </DoubleAnimation.EasingFunction>\r\n            </DoubleAnimation>\r\n        </Storyboard>";

	private const string SlideHorizontalInStoryboard = "\r\n        <Storyboard  xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\" >\r\n                    <EasingDoubleKeyFrame KeyTime=\"0\" Value=\"-150\"/>\r\n                    <EasingDoubleKeyFrame KeyTime=\"0:0:0.35\" Value=\"0\">\r\n                        <EasingDoubleKeyFrame.EasingFunction>\r\n                            <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                        </EasingDoubleKeyFrame.EasingFunction>\r\n                    </EasingDoubleKeyFrame>\r\n                </DoubleAnimationUsingKeyFrames>\r\n            <DoubleAnimation Storyboard.TargetProperty=\"(UIElement.Opacity)\" From=\"0\" To=\"1\" Duration=\"0:0:0.350\" >\r\n                <DoubleAnimation.EasingFunction>\r\n                    <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                </DoubleAnimation.EasingFunction>\r\n            </DoubleAnimation>\r\n        </Storyboard>";

	private const string SlideHorizontalOutStoryboard = "\r\n        <Storyboard  xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\">\r\n                <EasingDoubleKeyFrame KeyTime=\"0\" Value=\"0\"/>\r\n                <EasingDoubleKeyFrame KeyTime=\"0:0:0.25\" Value=\"150\">\r\n                    <EasingDoubleKeyFrame.EasingFunction>\r\n                        <ExponentialEase EasingMode=\"EaseIn\" Exponent=\"6\"/>\r\n                    </EasingDoubleKeyFrame.EasingFunction>\r\n                </EasingDoubleKeyFrame>\r\n            </DoubleAnimationUsingKeyFrames>\r\n            <DoubleAnimation Storyboard.TargetProperty=\"(UIElement.Opacity)\" From=\"1\" To=\"0\" Duration=\"0:0:0.25\">\r\n                <DoubleAnimation.EasingFunction>\r\n                    <ExponentialEase EasingMode=\"EaseIn\" Exponent=\"6\"/>\r\n                </DoubleAnimation.EasingFunction>\r\n            </DoubleAnimation>\r\n        </Storyboard>";

	private const string SlideDownStoryboard = "\r\n        <Storyboard  xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\">\r\n                <EasingDoubleKeyFrame KeyTime=\"0\" Value=\"0\"/>\r\n                <EasingDoubleKeyFrame KeyTime=\"0:0:0.25\" Value=\"150\">\r\n                    <EasingDoubleKeyFrame.EasingFunction>\r\n                        <ExponentialEase EasingMode=\"EaseIn\" Exponent=\"6\"/>\r\n                    </EasingDoubleKeyFrame.EasingFunction>\r\n                </EasingDoubleKeyFrame>\r\n            </DoubleAnimationUsingKeyFrames>\r\n            <DoubleAnimation Storyboard.TargetProperty=\"(UIElement.Opacity)\" From=\"1\" To=\"0\" Duration=\"0:0:0.25\">\r\n                <DoubleAnimation.EasingFunction>\r\n                    <ExponentialEase EasingMode=\"EaseIn\" Exponent=\"6\"/>\r\n                </DoubleAnimation.EasingFunction>\r\n            </DoubleAnimation>\r\n        </Storyboard>";

	private const string SwivelInStoryboard = "<Storyboard xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n            <DoubleAnimation BeginTime=\"0:0:0\" Duration=\"0\" To=\".5\"\r\n                                Storyboard.TargetProperty=\"(UIElement.Projection).(PlaneProjection.CenterOfRotationY)\" />\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.Projection).(PlaneProjection.RotationX)\">\r\n                <EasingDoubleKeyFrame KeyTime=\"0\" Value=\"-30\"/>\r\n                <EasingDoubleKeyFrame KeyTime=\"0:0:0.35\" Value=\"0\">\r\n                    <EasingDoubleKeyFrame.EasingFunction>\r\n                        <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                    </EasingDoubleKeyFrame.EasingFunction>\r\n                </EasingDoubleKeyFrame>\r\n            </DoubleAnimationUsingKeyFrames>\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.Opacity)\">\r\n                <DiscreteDoubleKeyFrame KeyTime=\"0\" Value=\"1\" />\r\n            </DoubleAnimationUsingKeyFrames>\r\n        </Storyboard>";

	private const string SwivelOutStoryboard = "<Storyboard xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n            <DoubleAnimation BeginTime=\"0:0:0\" Duration=\"0\" \r\n                                Storyboard.TargetProperty=\"(UIElement.Projection).(PlaneProjection.CenterOfRotationY)\" \r\n                                To=\".5\"/>\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.Projection).(PlaneProjection.RotationX)\">\r\n                <EasingDoubleKeyFrame KeyTime=\"0\" Value=\"0\"/>\r\n                <EasingDoubleKeyFrame KeyTime=\"0:0:0.25\" Value=\"45\">\r\n                    <EasingDoubleKeyFrame.EasingFunction>\r\n                        <ExponentialEase EasingMode=\"EaseIn\" Exponent=\"6\"/>\r\n                    </EasingDoubleKeyFrame.EasingFunction>\r\n                </EasingDoubleKeyFrame>\r\n            </DoubleAnimationUsingKeyFrames>\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.Opacity)\">\r\n                <DiscreteDoubleKeyFrame KeyTime=\"0\" Value=\"1\" />\r\n                <DiscreteDoubleKeyFrame KeyTime=\"0:0:0.267\" Value=\"0\" />\r\n            </DoubleAnimationUsingKeyFrames>\r\n        </Storyboard>";

	private Panel _popupContainer;

	private Frame _rootVisual;

	private PhoneApplicationPage _page;

	private Panel _overlay;

	private bool _deferredShowToLoaded;

	private static readonly object Lockobj = new object();

	public FrameworkElement Child { get; set; }

	public AnimationTypes AnimationType { get; set; }

	public double VerticalOffset { get; set; }

	public Brush BackgroundBrush { get; set; }

	internal bool IsOpen { get; set; }

	protected internal bool IsBackKeyOverride { get; set; }

	public bool HasPopup { get; set; }

	internal PhoneApplicationPage Page => _page ?? (_page = ((FrameworkElement)(object)RootVisual).GetFirstLogicalChildByType<PhoneApplicationPage>(applyTemplates: false));

	internal Frame RootVisual => _rootVisual ?? (_rootVisual = (Frame)/*isinst with value type is only supported in some contexts*/);

	internal Panel PopupContainer
	{
		get
		{
			if (_popupContainer == null)
			{
				IEnumerable<ContentPresenter> logicalChildrenByType = ((FrameworkElement)(object)RootVisual).GetLogicalChildrenByType<ContentPresenter>(applyTemplates: false);
				for (int i = 0; i < logicalChildrenByType.Count(); i++)
				{
					IEnumerable<Panel> logicalChildrenByType2 = ((FrameworkElement)(object)logicalChildrenByType.ElementAt(i)).GetLogicalChildrenByType<Panel>(applyTemplates: false);
					if (logicalChildrenByType2.Count() > 0)
					{
						_popupContainer = logicalChildrenByType2.First();
						break;
					}
				}
			}
			return _popupContainer;
		}
	}

	public event EventHandler Closed;

	public event EventHandler Opened;

	public DialogService()
	{
		AnimationType = AnimationTypes.Slide;
	}

	private void InitializePopup()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		Grid val = new Grid();
		((FrameworkElement)val).Name = Guid.NewGuid().ToString();
		_overlay = (Panel)(object)val;
		Grid.SetColumnSpan((FrameworkElement)(object)_overlay, int.MaxValue);
		Grid.SetRowSpan((FrameworkElement)(object)_overlay, int.MaxValue);
		if (BackgroundBrush != null)
		{
			_overlay.Background = BackgroundBrush;
		}
		if (SystemTray.IsVisible && SystemTray.Opacity < 1.0 && SystemTray.Opacity > 0.0)
		{
			VerticalOffset += 32.0;
		}
		((FrameworkElement)_overlay).Margin = new Thickness(0.0, VerticalOffset, 0.0, 0.0);
		((UIElement)_overlay).Opacity = 0.0;
		if (PopupContainer != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)PopupContainer.Children).Add((UIElement)(object)_overlay);
			((PresentationFrameworkCollection<UIElement>)(object)_overlay.Children).Add((UIElement)(object)Child);
		}
		else
		{
			_deferredShowToLoaded = true;
			((FrameworkElement)RootVisual).Loaded += new RoutedEventHandler(RootVisualDeferredShow_Loaded);
		}
	}

	private void RootVisualDeferredShow_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		((FrameworkElement)RootVisual).Loaded -= new RoutedEventHandler(RootVisualDeferredShow_Loaded);
		_deferredShowToLoaded = false;
		Show();
	}

	protected internal void SetAlignmentsOnOverlay(HorizontalAlignment horizontalAlignment, VerticalAlignment verticalAlignment)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (_overlay != null)
		{
			((FrameworkElement)_overlay).HorizontalAlignment = horizontalAlignment;
			((FrameworkElement)_overlay).VerticalAlignment = verticalAlignment;
		}
	}

	public void Show()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		bool lockTaken = false;
		object lockobj = default(object);
		try
		{
			Monitor.Enter(lockobj = Lockobj, ref lockTaken);
			IsOpen = true;
			InitializePopup();
			if (_deferredShowToLoaded)
			{
				return;
			}
			if (!IsBackKeyOverride)
			{
				Page.BackKeyPress += OnBackKeyPress;
			}
			((Page)Page).NavigationService.Navigated += new NavigatedEventHandler(OnNavigated);
			Storyboard storyboard = default(Storyboard);
			switch (AnimationType)
			{
			case AnimationTypes.SlideHorizontal:
			{
				ref Storyboard reference3 = ref storyboard;
				object obj3 = XamlReader.Load("\r\n        <Storyboard  xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\" >\r\n                    <EasingDoubleKeyFrame KeyTime=\"0\" Value=\"-150\"/>\r\n                    <EasingDoubleKeyFrame KeyTime=\"0:0:0.35\" Value=\"0\">\r\n                        <EasingDoubleKeyFrame.EasingFunction>\r\n                            <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                        </EasingDoubleKeyFrame.EasingFunction>\r\n                    </EasingDoubleKeyFrame>\r\n                </DoubleAnimationUsingKeyFrames>\r\n            <DoubleAnimation Storyboard.TargetProperty=\"(UIElement.Opacity)\" From=\"0\" To=\"1\" Duration=\"0:0:0.350\" >\r\n                <DoubleAnimation.EasingFunction>\r\n                    <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                </DoubleAnimation.EasingFunction>\r\n            </DoubleAnimation>\r\n        </Storyboard>");
				reference3 = (Storyboard)((obj3 is Storyboard) ? obj3 : null);
				((UIElement)_overlay).RenderTransform = (Transform)new TranslateTransform();
				break;
			}
			case AnimationTypes.Slide:
			{
				ref Storyboard reference2 = ref storyboard;
				object obj2 = XamlReader.Load("\r\n        <Storyboard  xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\">\r\n                <EasingDoubleKeyFrame KeyTime=\"0\" Value=\"150\"/>\r\n                <EasingDoubleKeyFrame KeyTime=\"0:0:0.35\" Value=\"0\">\r\n                    <EasingDoubleKeyFrame.EasingFunction>\r\n                        <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                    </EasingDoubleKeyFrame.EasingFunction>\r\n                </EasingDoubleKeyFrame>\r\n            </DoubleAnimationUsingKeyFrames>\r\n            <DoubleAnimation Storyboard.TargetProperty=\"(UIElement.Opacity)\" From=\"0\" To=\"1\" Duration=\"0:0:0.350\">\r\n                <DoubleAnimation.EasingFunction>\r\n                    <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                </DoubleAnimation.EasingFunction>\r\n            </DoubleAnimation>\r\n        </Storyboard>");
				reference2 = (Storyboard)((obj2 is Storyboard) ? obj2 : null);
				((UIElement)_overlay).RenderTransform = (Transform)new TranslateTransform();
				break;
			}
			default:
			{
				ref Storyboard reference = ref storyboard;
				object obj = XamlReader.Load("<Storyboard xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n            <DoubleAnimation BeginTime=\"0:0:0\" Duration=\"0\" To=\".5\"\r\n                                Storyboard.TargetProperty=\"(UIElement.Projection).(PlaneProjection.CenterOfRotationY)\" />\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.Projection).(PlaneProjection.RotationX)\">\r\n                <EasingDoubleKeyFrame KeyTime=\"0\" Value=\"-30\"/>\r\n                <EasingDoubleKeyFrame KeyTime=\"0:0:0.35\" Value=\"0\">\r\n                    <EasingDoubleKeyFrame.EasingFunction>\r\n                        <ExponentialEase EasingMode=\"EaseOut\" Exponent=\"6\"/>\r\n                    </EasingDoubleKeyFrame.EasingFunction>\r\n                </EasingDoubleKeyFrame>\r\n            </DoubleAnimationUsingKeyFrames>\r\n            <DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.Opacity)\">\r\n                <DiscreteDoubleKeyFrame KeyTime=\"0\" Value=\"1\" />\r\n            </DoubleAnimationUsingKeyFrames>\r\n        </Storyboard>");
				reference = (Storyboard)((obj is Storyboard) ? obj : null);
				((UIElement)_overlay).Projection = (Projection)new PlaneProjection();
				break;
			}
			}
			if (storyboard != null)
			{
				((DependencyObject)Page).Dispatcher.BeginInvoke((Action)delegate
				{
					foreach (Timeline item in (PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)
					{
						Storyboard.SetTarget(item, (DependencyObject)(object)_overlay);
					}
					storyboard.Begin();
				});
			}
			if (this.Opened != null)
			{
				this.Opened(this, null);
			}
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(lockobj);
			}
		}
	}

	private void OnNavigated(object sender, NavigationEventArgs e)
	{
		Hide();
	}

	public void Hide()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		if (!IsOpen)
		{
			return;
		}
		if (Page != null)
		{
			Page.BackKeyPress -= OnBackKeyPress;
			((Page)Page).NavigationService.Navigated -= new NavigatedEventHandler(OnNavigated);
			_page = null;
		}
		Storyboard val = (Storyboard)(AnimationType switch
		{
			AnimationTypes.SlideHorizontal => (object)/*isinst with value type is only supported in some contexts*/, 
			AnimationTypes.Slide => (object)/*isinst with value type is only supported in some contexts*/, 
			_ => (object)/*isinst with value type is only supported in some contexts*/, 
		});
		try
		{
			if (val == null)
			{
				return;
			}
			((Timeline)val).Completed += _hideStoryboard_Completed;
			foreach (Timeline item in (PresentationFrameworkCollection<Timeline>)(object)val.Children)
			{
				Storyboard.SetTarget(item, (DependencyObject)(object)_overlay);
			}
			val.Begin();
		}
		catch (Exception)
		{
			_hideStoryboard_Completed(null, null);
		}
	}

	private void _hideStoryboard_Completed(object sender, EventArgs e)
	{
		IsOpen = false;
		if (PopupContainer != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)PopupContainer.Children).Remove((UIElement)(object)_overlay);
		}
		if (this.Closed != null)
		{
			this.Closed(this, null);
		}
	}

	public void OnBackKeyPress(object sender, CancelEventArgs e)
	{
		if (HasPopup)
		{
			e.Cancel = true;
		}
		else if (IsOpen)
		{
			e.Cancel = true;
			Hide();
		}
	}
}
