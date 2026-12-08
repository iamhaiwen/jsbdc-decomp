using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using EbbinghausWord.BLL;
using Microsoft.Phone.Controls;

namespace EbbinghausWord.Pages;

public class About : PhoneApplicationPage
{
	internal Grid LayoutRoot;

	internal StackPanel TitlePanel;

	internal TextBlock PageTitle;

	internal Grid ContentPanel;

	internal TextBlock appTitle;

	internal TextBlock versionTextBlock;

	internal StackPanel adPanel;

	private bool _contentLoaded;

	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Pages/About.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			TitlePanel = (StackPanel)((FrameworkElement)this).FindName("TitlePanel");
			PageTitle = (TextBlock)((FrameworkElement)this).FindName("PageTitle");
			ContentPanel = (Grid)((FrameworkElement)this).FindName("ContentPanel");
			appTitle = (TextBlock)((FrameworkElement)this).FindName("appTitle");
			versionTextBlock = (TextBlock)((FrameworkElement)this).FindName("versionTextBlock");
			adPanel = (StackPanel)((FrameworkElement)this).FindName("adPanel");
		}
	}

	public About()
	{
		InitializeComponent();
		versionTextBlock.Text = SystemConfig.Version;
		appTitle.Text = SystemConfig.AppTitle;
		((UIElement)adPanel).Visibility = (Visibility)0;
	}

	private void feedbackApplicationBarIconButton_Click(object sender, EventArgs e)
	{
		FeedbackManager.OpenFeedbackMail();
	}

	private void rankApplicationBarIconButton_Click(object sender, EventArgs e)
	{
		FeedbackManager.OpenRank();
	}
}
