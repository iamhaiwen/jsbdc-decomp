using System;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Phone.Controls;

namespace EbbinghausWord.Controls;

public class LoadingControl : UserControl
{
	internal Grid LayoutRoot;

	internal TextBlock loadingTextBlock;

	internal PerformanceProgressBar progressBar;

	private bool _contentLoaded;

	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Controls/LoadingControl.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			loadingTextBlock = (TextBlock)((FrameworkElement)this).FindName("loadingTextBlock");
			progressBar = (PerformanceProgressBar)((FrameworkElement)this).FindName("progressBar");
		}
	}

	public LoadingControl()
	{
		InitializeComponent();
	}

	public void Loading(Action startAction, Action endAction)
	{
		((UIElement)this).Visibility = (Visibility)0;
		new Thread((ThreadStart)delegate
		{
			startAction();
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
			{
				endAction();
				((UIElement)this).Visibility = (Visibility)1;
				progressBar.IsIndeterminate = false;
			});
		}).Start();
	}
}
