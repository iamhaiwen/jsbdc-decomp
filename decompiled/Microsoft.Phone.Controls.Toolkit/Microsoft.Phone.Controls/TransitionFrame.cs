using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Microsoft.Phone.Controls;

[TemplatePart(Name = "SecondContentPresenter", Type = typeof(ContentPresenter))]
[TemplatePart(Name = "FirstContentPresenter", Type = typeof(ContentPresenter))]
public class TransitionFrame : PhoneApplicationFrame
{
	private const string FirstTemplatePartName = "FirstContentPresenter";

	private const string SecondTemplatePartName = "SecondContentPresenter";

	internal static readonly CacheMode BitmapCacheMode = (CacheMode)new BitmapCache();

	private ContentPresenter _firstContentPresenter;

	private ContentPresenter _secondContentPresenter;

	private ContentPresenter _newContentPresenter;

	private ContentPresenter _oldContentPresenter;

	private bool _isForwardNavigation;

	private bool _useFirstAsNew;

	private bool _readyToTransitionToNewContent;

	private bool _contentReady;

	private bool _performingExitTransition;

	private ITransition _storedNewTransition;

	private NavigationInTransition _storedNavigationInTransition;

	private ITransition _storedOldTransition;

	private NavigationOutTransition _storedNavigationOutTransition;

	public TransitionFrame()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(TransitionFrame);
		((Frame)this).Navigating += new NavigatingCancelEventHandler(OnNavigating);
		((PhoneApplicationFrame)this).BackKeyPress += OnBackKeyPress;
	}

	private void FlipPresenters()
	{
		_newContentPresenter = (_useFirstAsNew ? _firstContentPresenter : _secondContentPresenter);
		_oldContentPresenter = (_useFirstAsNew ? _secondContentPresenter : _firstContentPresenter);
		_useFirstAsNew = !_useFirstAsNew;
	}

	private void OnNavigating(object sender, NavigatingCancelEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		_isForwardNavigation = (int)e.NavigationMode != 1;
		object content = ((ContentControl)this).Content;
		UIElement val = (UIElement)((content is UIElement) ? content : null);
		if (val != null)
		{
			FlipPresenters();
			TransitionElement transitionElement = null;
			NavigationOutTransition navigationOutTransition = null;
			ITransition transition = null;
			navigationOutTransition = TransitionService.GetNavigationOutTransition(val);
			if (navigationOutTransition != null)
			{
				transitionElement = (_isForwardNavigation ? navigationOutTransition.Forward : navigationOutTransition.Backward);
			}
			if (transitionElement != null)
			{
				transition = transitionElement.GetTransition(val);
			}
			if (transition != null)
			{
				EnsureStoppedTransition(transition);
				_storedNavigationOutTransition = navigationOutTransition;
				_storedOldTransition = transition;
				transition.Completed += OnExitTransitionCompleted;
				_performingExitTransition = true;
				PerformTransition(navigationOutTransition, _oldContentPresenter, transition);
				PrepareContentPresenterForCompositor(_oldContentPresenter);
			}
			else
			{
				_readyToTransitionToNewContent = true;
			}
		}
	}

	private void OnExitTransitionCompleted(object sender, EventArgs e)
	{
		_readyToTransitionToNewContent = true;
		_performingExitTransition = false;
		CompleteTransition(_storedNavigationOutTransition, null, _storedOldTransition);
		_storedNavigationOutTransition = null;
		_storedOldTransition = null;
		if (_contentReady)
		{
			ITransition storedNewTransition = _storedNewTransition;
			NavigationInTransition storedNavigationInTransition = _storedNavigationInTransition;
			_storedNewTransition = null;
			_storedNavigationInTransition = null;
			TransitionNewContent(storedNewTransition, storedNavigationInTransition);
		}
	}

	public override void OnApplyTemplate()
	{
		((PhoneApplicationFrame)this).OnApplyTemplate();
		ref ContentPresenter firstContentPresenter = ref _firstContentPresenter;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("FirstContentPresenter");
		firstContentPresenter = (ContentPresenter)(object)((templateChild is ContentPresenter) ? templateChild : null);
		ref ContentPresenter secondContentPresenter = ref _secondContentPresenter;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("SecondContentPresenter");
		secondContentPresenter = (ContentPresenter)(object)((templateChild2 is ContentPresenter) ? templateChild2 : null);
		_newContentPresenter = _secondContentPresenter;
		_oldContentPresenter = _firstContentPresenter;
		_useFirstAsNew = true;
		_readyToTransitionToNewContent = true;
		if (((ContentControl)this).Content != null)
		{
			((ContentControl)this).OnContentChanged((object)null, ((ContentControl)this).Content);
		}
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		((ContentControl)this).OnContentChanged(oldContent, newContent);
		_contentReady = true;
		UIElement content = (UIElement)((oldContent is UIElement) ? oldContent : null);
		UIElement val = (UIElement)((newContent is UIElement) ? newContent : null);
		if (_firstContentPresenter == null || _secondContentPresenter == null || val == null)
		{
			return;
		}
		NavigationInTransition navigationInTransition = null;
		ITransition transition = null;
		if (val != null)
		{
			navigationInTransition = TransitionService.GetNavigationInTransition(val);
			TransitionElement transitionElement = null;
			if (navigationInTransition != null)
			{
				transitionElement = (_isForwardNavigation ? navigationInTransition.Forward : navigationInTransition.Backward);
			}
			if (transitionElement != null)
			{
				val.UpdateLayout();
				transition = transitionElement.GetTransition(val);
				PrepareContentPresenterForCompositor(_newContentPresenter);
			}
		}
		((UIElement)_newContentPresenter).Opacity = 0.0;
		((UIElement)_newContentPresenter).Visibility = (Visibility)0;
		_newContentPresenter.Content = val;
		((UIElement)_oldContentPresenter).Opacity = 1.0;
		((UIElement)_oldContentPresenter).Visibility = (Visibility)0;
		_oldContentPresenter.Content = content;
		if (_readyToTransitionToNewContent)
		{
			TransitionNewContent(transition, navigationInTransition);
			return;
		}
		_storedNewTransition = transition;
		_storedNavigationInTransition = navigationInTransition;
	}

	private void OnBackKeyPress(object sender, CancelEventArgs e)
	{
		if (!_performingExitTransition)
		{
			return;
		}
		object content = ((ContentControl)this).Content;
		UIElement val = (UIElement)((content is UIElement) ? content : null);
		if (val != null)
		{
			TransitionElement transitionElement = null;
			NavigationOutTransition navigationOutTransition = null;
			ITransition transition = null;
			navigationOutTransition = TransitionService.GetNavigationOutTransition(val);
			if (navigationOutTransition != null)
			{
				transitionElement = (_isForwardNavigation ? navigationOutTransition.Forward : navigationOutTransition.Backward);
			}
			if (transitionElement != null)
			{
				transition = transitionElement.GetTransition(val);
			}
			if (transition != null)
			{
				CompleteTransition(_storedNavigationOutTransition, null, _storedOldTransition);
				TransitionNewContent(transition, null);
			}
		}
	}

	private void TransitionNewContent(ITransition newTransition, NavigationInTransition navigationInTransition)
	{
		if (_oldContentPresenter != null)
		{
			((UIElement)_oldContentPresenter).Visibility = (Visibility)1;
			_oldContentPresenter.Content = null;
		}
		if (newTransition == null)
		{
			RestoreContentPresenterInteractivity(_newContentPresenter);
			return;
		}
		EnsureStoppedTransition(newTransition);
		newTransition.Completed += delegate
		{
			CompleteTransition(navigationInTransition, _newContentPresenter, newTransition);
		};
		_readyToTransitionToNewContent = false;
		_storedNavigationInTransition = null;
		_storedNewTransition = null;
		PerformTransition(navigationInTransition, _newContentPresenter, newTransition);
	}

	private static void EnsureStoppedTransition(ITransition transition)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (transition != null && (int)transition.GetCurrentState() != 2)
		{
			transition.Stop();
		}
	}

	private static void PerformTransition(NavigationTransition navigationTransition, ContentPresenter presenter, ITransition transition)
	{
		navigationTransition?.OnBeginTransition();
		if (presenter != null && ((UIElement)presenter).Opacity != 1.0)
		{
			((UIElement)presenter).Opacity = 1.0;
		}
		transition?.Begin();
	}

	private static void CompleteTransition(NavigationTransition navigationTransition, ContentPresenter presenter, ITransition transition)
	{
		transition?.Stop();
		RestoreContentPresenterInteractivity(presenter);
		navigationTransition?.OnEndTransition();
	}

	private static void PrepareContentPresenterForCompositor(ContentPresenter presenter, bool applyBitmapCache = true)
	{
		if (presenter != null)
		{
			if (applyBitmapCache)
			{
				((UIElement)presenter).CacheMode = BitmapCacheMode;
			}
			((UIElement)presenter).IsHitTestVisible = false;
		}
	}

	private static void RestoreContentPresenterInteractivity(ContentPresenter presenter)
	{
		if (presenter != null)
		{
			((UIElement)presenter).CacheMode = null;
			if (((UIElement)presenter).Opacity != 1.0)
			{
				((UIElement)presenter).Opacity = 1.0;
			}
			((UIElement)presenter).IsHitTestVisible = true;
		}
	}
}
