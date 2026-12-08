using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using EbbinghausWord.BLL;

namespace EbbinghausWord.Controls;

public class PaidAdControl : UserControl
{
	internal Grid LayoutRoot;

	private bool _contentLoaded;

	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Controls/PaidAdControl.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
		}
	}

	public PaidAdControl()
	{
		InitializeComponent();
		((UIElement)this).Visibility = (Visibility)0;
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		FeedbackManager.OpenPaidMarkeplace();
	}
}
