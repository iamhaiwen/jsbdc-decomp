using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Clarity.Phone.Extensions;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;

namespace Coding4Fun.Phone.Controls;

public abstract class PopUp<T, TPopUpResult> : Control
{
	private DialogService _popUp;

	private PhoneApplicationPage _startingPage;

	private bool _alreadyFired;

	public static readonly DependencyProperty OverlayProperty = DependencyProperty.Register("Overlay", typeof(Brush), typeof(PopUp<T, TPopUpResult>), new PropertyMetadata(Application.Current.Resources[(object)"PhoneSemitransparentBrush"]));

	public bool IsOpen
	{
		get
		{
			if (_popUp != null)
			{
				return _popUp.IsOpen;
			}
			return false;
		}
	}

	public bool IsAppBarVisible { get; set; }

	internal IApplicationBar AppBar { get; set; }

	protected internal bool IsBackKeyOverride { get; set; }

	protected DialogService.AnimationTypes AnimationType { get; set; }

	public Brush Overlay
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(OverlayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(OverlayProperty, (object)value);
		}
	}

	public event EventHandler<PopUpEventArgs<T, TPopUpResult>> Completed;

	public event EventHandler Opened;

	public override void OnApplyTemplate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)this).OnApplyTemplate();
		if (_popUp != null)
		{
			_popUp.SetAlignmentsOnOverlay(((FrameworkElement)this).HorizontalAlignment, ((FrameworkElement)this).VerticalAlignment);
		}
	}

	public virtual void OnCompleted(PopUpEventArgs<T, TPopUpResult> result)
	{
		_alreadyFired = true;
		if (this.Completed != null)
		{
			this.Completed(this, result);
		}
		if (_popUp != null)
		{
			_popUp.Hide();
		}
		ResetWorldAndDestroyPopUp();
	}

	public virtual void Show()
	{
		_popUp = new DialogService
		{
			AnimationType = AnimationType,
			Child = (FrameworkElement)(object)this,
			BackgroundBrush = Overlay,
			IsBackKeyOverride = IsBackKeyOverride
		};
		if (!IsAppBarVisible)
		{
			AppBar = _popUp.Page.ApplicationBar;
			_popUp.Page.ApplicationBar = null;
		}
		_popUp.Closed += _popUp_Closed;
		_popUp.Opened += _popUp_Opened;
		_startingPage = _popUp.Page;
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
		{
			_popUp.Show();
		});
	}

	private void _popUp_Opened(object sender, EventArgs e)
	{
		if (this.Opened != null)
		{
			this.Opened(sender, e);
		}
	}

	protected virtual TPopUpResult GetOnClosedValue()
	{
		return default(TPopUpResult);
	}

	public void Hide()
	{
		_popUp_Closed(this, null);
	}

	private void _popUp_Closed(object sender, EventArgs e)
	{
		if (!_alreadyFired)
		{
			OnCompleted(new PopUpEventArgs<T, TPopUpResult>
			{
				PopUpResult = GetOnClosedValue()
			});
		}
		else
		{
			ResetWorldAndDestroyPopUp();
		}
	}

	private void ResetWorldAndDestroyPopUp()
	{
		if (_popUp != null)
		{
			if (!IsAppBarVisible && AppBar != null && _startingPage != null)
			{
				_startingPage.ApplicationBar = AppBar;
			}
			_startingPage = null;
			_popUp.Child = null;
			_popUp = null;
		}
	}
}
