using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using EbbinghausWord.BLL;
using EbbinghausWord.Controls;
using EbbinghausWord.Entities;
using Microsoft.Phone.Controls;

namespace EbbinghausWord.Pages;

public class VoicePage : PhoneApplicationPage
{
	internal Grid LayoutRoot;

	internal StackPanel TitlePanel;

	internal TextBlock PageTitle;

	internal Grid ContentPanel;

	internal ListBox voiceListBox;

	internal Grid downloadProgressPanel;

	internal TextBlock progressTextBlock;

	internal LoadingControl loadingControl;

	private bool _contentLoaded;

	private bool _isDownload;

	private readonly VoiceManager _voiceManager = new VoiceManager();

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
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Pages/VoicePage.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			TitlePanel = (StackPanel)((FrameworkElement)this).FindName("TitlePanel");
			PageTitle = (TextBlock)((FrameworkElement)this).FindName("PageTitle");
			ContentPanel = (Grid)((FrameworkElement)this).FindName("ContentPanel");
			voiceListBox = (ListBox)((FrameworkElement)this).FindName("voiceListBox");
			downloadProgressPanel = (Grid)((FrameworkElement)this).FindName("downloadProgressPanel");
			progressTextBlock = (TextBlock)((FrameworkElement)this).FindName("progressTextBlock");
			loadingControl = (LoadingControl)((FrameworkElement)this).FindName("loadingControl");
		}
	}

	public VoicePage()
	{
		InitializeComponent();
		List<BookVoiceEntity> bookVoices = null;
		loadingControl.Loading(delegate
		{
			bookVoices = VoiceManager.GetAllBookVoiceInfo();
		}, delegate
		{
			((ItemsControl)voiceListBox).ItemsSource = bookVoices;
		});
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if ((int)MessageBox.Show($"您将要下载 {(((FrameworkElement)((sender is Button) ? sender : null)).Tag as BookVoiceEntity).BookName} 的单词发音文件，建议开启Wi-Fi或连接电脑，你是否继续下载？", "下载单词发音", (MessageBoxButton)1) != 1)
		{
			return;
		}
		((UIElement)downloadProgressPanel).Visibility = (Visibility)0;
		_voiceManager.MuliDownloadPercentaging += delegate(object s, MuliDownloadPercentageEventArgs ex)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
			{
				progressTextBlock.Text = $"{ex.HaveDownloadCount}/{ex.TotalCount}";
			});
		};
		_voiceManager.MultiDownloadVoiceCompleted += delegate
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
			{
				((ItemsControl)voiceListBox).ItemsSource = VoiceManager.GetAllBookVoiceInfo();
				Tools.ShowMessage("下载完成");
				((UIElement)downloadProgressPanel).Visibility = (Visibility)1;
				_isDownload = false;
			});
		};
		_voiceManager.StartDownloadVoice((((FrameworkElement)((sender is Button) ? sender : null)).Tag as BookVoiceEntity).BookId);
		_isDownload = true;
	}

	private void cancelClick(object sender, RoutedEventArgs e)
	{
		CancelDownload();
	}

	protected override void OnBackKeyPress(CancelEventArgs e)
	{
		if (_isDownload)
		{
			CancelDownload();
			e.Cancel = true;
		}
		((PhoneApplicationPage)this).OnBackKeyPress(e);
	}

	private void CancelDownload()
	{
		_voiceManager.StopDownloadVoice();
		((UIElement)downloadProgressPanel).Visibility = (Visibility)1;
		Tools.ShowMessage("您取消了下载");
		_isDownload = false;
		((ItemsControl)voiceListBox).ItemsSource = VoiceManager.GetAllBookVoiceInfo();
	}
}
