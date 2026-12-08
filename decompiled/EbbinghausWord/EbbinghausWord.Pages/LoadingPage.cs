using System;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using EbbinghausWord.BLL;
using EbbinghausWord.Common;
using EbbinghausWord.DAL;
using Microsoft.Phone.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;

namespace EbbinghausWord.Pages;

public class LoadingPage : PhoneApplicationPage
{
	internal Grid LayoutRoot;

	internal StackPanel TitlePanel;

	internal Grid ContentPanel;

	internal TextBlock PageTitle;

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
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Pages/LoadingPage.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			TitlePanel = (StackPanel)((FrameworkElement)this).FindName("TitlePanel");
			ContentPanel = (Grid)((FrameworkElement)this).FindName("ContentPanel");
			PageTitle = (TextBlock)((FrameworkElement)this).FindName("PageTitle");
		}
	}

	public LoadingPage()
	{
		InitializeComponent();
	}

	private void PhoneApplicationPage_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		Thread thread = new Thread(InitEnvironment);
		thread.Start();
		if (!new UserConfig().IsAutoPlayVoice || MediaPlayer.Queue.Count <= 0)
		{
			return;
		}
		if ((int)MessageBox.Show("设备正在播放音乐，与单词自动发音功能冲突，您是否要停止播放音乐，是则停止音乐播放，否则禁用自动发音功能。", "后台播放", (MessageBoxButton)1) == 1)
		{
			if (MediaPlayer.Queue.Count > 0)
			{
				FrameworkDispatcher.Update();
				MediaPlayer.Pause();
				FrameworkDispatcher.Update();
			}
		}
		else
		{
			new UserConfig().IsAutoPlayVoice = false;
		}
	}

	private void InitEnvironment()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: true);
		ShowMessageOnUI("正在加载词典");
		DictionaryManager.InitDb();
		executeTimer.Show("InitDB");
		BookDAL.InitCurrentBookWord();
		ShowMessageOnUI("正在加载用户文件");
		WordBookManager.InitUserWord();
		executeTimer.Show("InitUserWord");
		ShowMessageOnUI("正在加载成绩");
		ScoreManager.InitScore();
		executeTimer.Show("InitScore");
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
		{
			((Page)this).NavigationService.Navigate((new UserConfig().UserBookId == 0) ? new Uri("/Pages/SelectBookPage.xaml", UriKind.RelativeOrAbsolute) : new Uri("/Pages/ReviewWordPage.xaml", UriKind.RelativeOrAbsolute));
		});
	}

	protected override void OnNavigatedFrom(NavigationEventArgs e)
	{
		((Page)this).OnNavigatedFrom(e);
		((Page)this).NavigationService.RemoveBackEntry();
	}

	private void ShowMessageOnUI(string message)
	{
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
		{
			PageTitle.Text = message;
		});
	}
}
