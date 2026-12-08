using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using EbbinghausWord.BLL;
using Microsoft.Phone.Controls;

namespace EbbinghausWord.Pages;

public class Option : PhoneApplicationPage
{
	internal Grid LayoutRoot;

	internal StackPanel TitlePanel;

	internal TextBlock PageTitle;

	internal Grid ContentPanel;

	internal ToggleSwitch autoPlayVoiceToggleSwitch;

	internal Button clearCache;

	private bool _contentLoaded;

	private int orderTypeSource = new UserConfig().OrderType;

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
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Pages/Option.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			TitlePanel = (StackPanel)((FrameworkElement)this).FindName("TitlePanel");
			PageTitle = (TextBlock)((FrameworkElement)this).FindName("PageTitle");
			ContentPanel = (Grid)((FrameworkElement)this).FindName("ContentPanel");
			autoPlayVoiceToggleSwitch = (ToggleSwitch)((FrameworkElement)this).FindName("autoPlayVoiceToggleSwitch");
			clearCache = (Button)((FrameworkElement)this).FindName("clearCache");
		}
	}

	public Option()
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = new UserConfig();
	}

	private void clearCache_Click(object sender, RoutedEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)MessageBox.Show("清除学习记录将清除您所有的学习记录，导致当前的学习进度丢失，确认清除吗？", "提示", (MessageBoxButton)1) == 1)
		{
			WordBookManager.ClearWorkbook();
			Tools.ShowMessage("清除学习记录成功！");
		}
	}

	protected override void OnNavigatedFrom(NavigationEventArgs e)
	{
		if (new UserConfig().OrderType != orderTypeSource)
		{
			WordBookManager.IsNeedReflesh = true;
		}
		((Page)this).OnNavigatedFrom(e);
	}
}
