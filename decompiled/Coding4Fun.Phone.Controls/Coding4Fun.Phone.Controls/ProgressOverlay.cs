using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;

namespace Coding4Fun.Phone.Controls;

[ContentProperty("Content")]
public class ProgressOverlay : Control
{
	private const string FadeInName = "fadeIn";

	private const string FadeOutName = "fadeOut";

	private const string LayoutGridName = "LayoutGrid";

	private Storyboard _fadeIn;

	private Storyboard _fadeOut;

	private Grid _layoutGrid;

	public static readonly DependencyProperty ProgressControlProperty = DependencyProperty.Register("ProgressControl", typeof(object), typeof(ProgressOverlay), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty ContentProperty = DependencyProperty.Register("Content", typeof(object), typeof(ProgressOverlay), new PropertyMetadata((PropertyChangedCallback)null));

	public object ProgressControl
	{
		get
		{
			return ((DependencyObject)this).GetValue(ProgressControlProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ProgressControlProperty, value);
		}
	}

	public object Content
	{
		get
		{
			return ((DependencyObject)this).GetValue(ContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ContentProperty, value);
		}
	}

	public ProgressOverlay()
	{
		((Control)this).DefaultStyleKey = typeof(ProgressOverlay);
	}

	public override void OnApplyTemplate()
	{
		((FrameworkElement)this).OnApplyTemplate();
		ref Storyboard fadeIn = ref _fadeIn;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("fadeIn");
		fadeIn = (Storyboard)(object)((templateChild is Storyboard) ? templateChild : null);
		ref Storyboard fadeOut = ref _fadeOut;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("fadeOut");
		fadeOut = (Storyboard)(object)((templateChild2 is Storyboard) ? templateChild2 : null);
		ref Grid layoutGrid = ref _layoutGrid;
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("LayoutGrid");
		layoutGrid = (Grid)(object)((templateChild3 is Grid) ? templateChild3 : null);
		if (_fadeOut != null)
		{
			((Timeline)_fadeOut).Completed += fadeOut_Completed;
		}
	}

	private void fadeOut_Completed(object sender, EventArgs e)
	{
		((UIElement)_layoutGrid).Opacity = 1.0;
		((UIElement)this).Visibility = (Visibility)1;
	}

	public void Show()
	{
		if (_fadeIn == null)
		{
			((Control)this).ApplyTemplate();
		}
		((UIElement)this).Visibility = (Visibility)0;
		if (_fadeOut != null)
		{
			_fadeOut.Stop();
		}
		if (_fadeIn != null)
		{
			_fadeIn.Begin();
		}
	}

	public void Hide()
	{
		if (_fadeOut == null)
		{
			((Control)this).ApplyTemplate();
		}
		if (_fadeIn != null)
		{
			_fadeIn.Stop();
		}
		if (_fadeOut != null)
		{
			_fadeOut.Begin();
		}
	}
}
