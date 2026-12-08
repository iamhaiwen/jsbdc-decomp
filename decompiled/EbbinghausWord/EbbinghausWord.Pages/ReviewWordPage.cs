using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using Coding4Fun.Phone.Controls;
using EbbinghausWord.BLL;
using EbbinghausWord.Common;
using EbbinghausWord.Controls;
using EbbinghausWord.Entities;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;

namespace EbbinghausWord.Pages;

public class ReviewWordPage : PhoneApplicationPage
{
	internal Grid LayoutRoot;

	internal Grid TitlePanel;

	internal TextBlock bookNameTextBlock;

	internal TextBlock wordbookTextBlock;

	internal TextBlock remeberLevelTextBlock;

	internal StackPanel debugMessagePanel;

	internal TextBlock queueCountTextBlock;

	internal Grid ContentPanel;

	internal ScrollViewer contentScrollViewer;

	internal TextBlock workTextBlock;

	internal RoundButton voiceButton;

	internal MediaElement MainME;

	internal StackPanel chinesePanel;

	internal TextBlock soundmarkTextBlock;

	internal TextBlock chineseTextBlock;

	internal StackPanel synonmyLStackPanel;

	internal ListBox synonmyListBox;

	internal StackPanel wordGroupStackPanel;

	internal ListBox wordGroupListBox;

	internal StackPanel sentenceStackPanel;

	internal ListBox sentenceListBox;

	internal PaidAdControl padiAdControl;

	internal Grid isKownTextPanel;

	internal Grid buttonPanel;

	internal Grid isKownButtonPanel;

	internal Grid isRightButtonPanel;

	internal Grid nextButtonPanel;

	internal Grid nowordPanel;

	internal ListBox testListBox;

	internal ApplicationBarIconButton removeWordBarIconButton;

	internal ApplicationBarIconButton studyAchievementBarIconButton;

	internal ApplicationBarIconButton scoreBarIconButton;

	internal ApplicationBarIconButton selectBookButton;

	private bool _contentLoaded;

	private WordEntity _currentWord;

	private bool _isPlayVoice;

	private ProgressIndicator _progressIndicator;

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
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected O, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected O, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected O, but got Unknown
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected O, but got Unknown
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected O, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected O, but got Unknown
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Pages/ReviewWordPage.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			TitlePanel = (Grid)((FrameworkElement)this).FindName("TitlePanel");
			bookNameTextBlock = (TextBlock)((FrameworkElement)this).FindName("bookNameTextBlock");
			wordbookTextBlock = (TextBlock)((FrameworkElement)this).FindName("wordbookTextBlock");
			remeberLevelTextBlock = (TextBlock)((FrameworkElement)this).FindName("remeberLevelTextBlock");
			debugMessagePanel = (StackPanel)((FrameworkElement)this).FindName("debugMessagePanel");
			queueCountTextBlock = (TextBlock)((FrameworkElement)this).FindName("queueCountTextBlock");
			ContentPanel = (Grid)((FrameworkElement)this).FindName("ContentPanel");
			contentScrollViewer = (ScrollViewer)((FrameworkElement)this).FindName("contentScrollViewer");
			workTextBlock = (TextBlock)((FrameworkElement)this).FindName("workTextBlock");
			voiceButton = (RoundButton)((FrameworkElement)this).FindName("voiceButton");
			MainME = (MediaElement)((FrameworkElement)this).FindName("MainME");
			chinesePanel = (StackPanel)((FrameworkElement)this).FindName("chinesePanel");
			soundmarkTextBlock = (TextBlock)((FrameworkElement)this).FindName("soundmarkTextBlock");
			chineseTextBlock = (TextBlock)((FrameworkElement)this).FindName("chineseTextBlock");
			synonmyLStackPanel = (StackPanel)((FrameworkElement)this).FindName("synonmyLStackPanel");
			synonmyListBox = (ListBox)((FrameworkElement)this).FindName("synonmyListBox");
			wordGroupStackPanel = (StackPanel)((FrameworkElement)this).FindName("wordGroupStackPanel");
			wordGroupListBox = (ListBox)((FrameworkElement)this).FindName("wordGroupListBox");
			sentenceStackPanel = (StackPanel)((FrameworkElement)this).FindName("sentenceStackPanel");
			sentenceListBox = (ListBox)((FrameworkElement)this).FindName("sentenceListBox");
			padiAdControl = (PaidAdControl)((FrameworkElement)this).FindName("padiAdControl");
			isKownTextPanel = (Grid)((FrameworkElement)this).FindName("isKownTextPanel");
			buttonPanel = (Grid)((FrameworkElement)this).FindName("buttonPanel");
			isKownButtonPanel = (Grid)((FrameworkElement)this).FindName("isKownButtonPanel");
			isRightButtonPanel = (Grid)((FrameworkElement)this).FindName("isRightButtonPanel");
			nextButtonPanel = (Grid)((FrameworkElement)this).FindName("nextButtonPanel");
			nowordPanel = (Grid)((FrameworkElement)this).FindName("nowordPanel");
			testListBox = (ListBox)((FrameworkElement)this).FindName("testListBox");
			removeWordBarIconButton = (ApplicationBarIconButton)((FrameworkElement)this).FindName("removeWordBarIconButton");
			studyAchievementBarIconButton = (ApplicationBarIconButton)((FrameworkElement)this).FindName("studyAchievementBarIconButton");
			scoreBarIconButton = (ApplicationBarIconButton)((FrameworkElement)this).FindName("scoreBarIconButton");
			selectBookButton = (ApplicationBarIconButton)((FrameworkElement)this).FindName("selectBookButton");
		}
	}

	public ReviewWordPage()
	{
		InitializeComponent();
		WordBookManager.IsNeedReflesh = true;
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		if (WordBookManager.IsNeedReflesh)
		{
			WordQueueManager.InitQueue();
			executeTimer.Show("InitQueue");
			ShowFirstWord();
			executeTimer.Show("ShowFirstWord");
			WordBookManager.IsNeedReflesh = false;
			HideIsRightPanel();
			ShowIsKnowPanel();
		}
		((Page)this).OnNavigatedTo(e);
		while (((Page)this).NavigationService.CanGoBack)
		{
			((Page)this).NavigationService.RemoveBackEntry();
		}
	}

	protected override void OnBackKeyPress(CancelEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between I4 and Unknown
		e.Cancel = 1 != (int)MessageBox.Show("确认退出极速背单词吗？", "退出确认", (MessageBoxButton)1);
		((PhoneApplicationPage)this).OnBackKeyPress(e);
	}

	private void AboutClick(object sender, EventArgs e)
	{
		((Page)this).NavigationService.Navigate(new Uri("/Pages/About.xaml", UriKind.Relative));
	}

	private void OptionClick(object sender, EventArgs e)
	{
		((Page)this).NavigationService.Navigate(new Uri("/Pages/Option.xaml", UriKind.Relative));
	}

	private void CompleteRemeberButton_Click(object sender, EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (_currentWord == null)
		{
			Tools.ShowMessage("目前没有需要记忆的单词");
		}
		else if ((int)MessageBox.Show("当前单词加为熟词后，将不再出现在你的复习和学习计划中，是否继续？", "加为熟词", (MessageBoxButton)1) == 1)
		{
			HideIsRightPanel();
			HideNextPanel();
			_currentWord = WordBookManager.CompleteRemeberWord();
			ShowWord();
		}
	}

	private void studyAchievementBarIconButton_Click(object sender, EventArgs e)
	{
		((Page)this).NavigationService.Navigate(new Uri("/Pages/StudyAchievementPage.xaml", UriKind.Relative));
	}

	private void scoreBarIconButton_Click(object sender, EventArgs e)
	{
		((Page)this).NavigationService.Navigate(new Uri("/Pages/ScorePage.xaml", UriKind.Relative));
	}

	private void MainME_MediaOpened(object sender, RoutedEventArgs e)
	{
		MainME.Play();
	}

	private void MainME_MediaFailed(object sender, ExceptionRoutedEventArgs e)
	{
		VoiceManager.DeleteVoiceFile(_currentWord.English);
		ShowVoiceImage();
		Tools.ShowMessage("播放失败，发音文件被删除");
		MainME.Source = null;
		_isPlayVoice = false;
	}

	private void MainME_MediaEnded(object sender, RoutedEventArgs e)
	{
		MainME.Source = null;
		_isPlayVoice = false;
	}

	private void voiceButton_Click(object sender, RoutedEventArgs e)
	{
		PlayVoice();
	}

	private void selectBookButton_Click(object sender, EventArgs e)
	{
		((Page)this).NavigationService.Navigate(new Uri("/Pages/SelectBookPage.xaml", UriKind.Relative));
	}

	private void noButton_Click(object sender, RoutedEventArgs e)
	{
		HideIsKnowPanel();
		ShowNextPanel();
	}

	private void yesButton_Click(object sender, RoutedEventArgs e)
	{
		HideIsKnowPanel();
		ShowIsRightPanel();
	}

	private void nextButton_Click(object sender, RoutedEventArgs e)
	{
		HideNextPanel();
		_currentWord = WordBookManager.ForgetWord();
		ShowWord();
	}

	private void noRightButton_Click(object sender, RoutedEventArgs e)
	{
		HideIsRightPanel();
		_currentWord = WordBookManager.ForgetWord();
		ShowWord();
	}

	private void rightButton_Click(object sender, RoutedEventArgs e)
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		HideIsRightPanel();
		executeTimer.Show("HideIsRightPanel");
		if (_currentWord != null)
		{
			_currentWord = WordBookManager.RememberWord();
		}
		executeTimer.Show("RememberWord");
		ShowWord();
		executeTimer.Show("ShowWord");
	}

	private void voiceClick(object sender, EventArgs e)
	{
		((Page)this).NavigationService.Navigate(new Uri("/Pages/VoicePage.xaml", UriKind.Relative));
	}

	private void feedbackClick(object sender, EventArgs e)
	{
		FeedbackManager.OpenFeedbackMail();
	}

	private void rankClick(object sender, EventArgs e)
	{
		FeedbackManager.OpenRank();
	}

	private void PlayVoice()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		if (_isPlayVoice)
		{
			return;
		}
		_isPlayVoice = true;
		VoiceManager voiceManager = new VoiceManager();
		ProgressIndicator val = new ProgressIndicator();
		val.IsVisible = false;
		val.IsIndeterminate = true;
		val.Text = "下载单词发音文件...";
		SystemTray.ProgressIndicator = val;
		voiceManager.VoiceDownloading += delegate
		{
			SetProgressIndicator(isShow: true);
		};
		voiceManager.GetVoiceCompleted += delegate(object s, VoiceEventArgs ex)
		{
			if (MediaPlayer.Queue.Count > 0)
			{
				FrameworkDispatcher.Update();
				MediaPlayer.Pause();
				FrameworkDispatcher.Update();
			}
			MainME.SetSource(ex.VoiceFileStream);
			MainME.Position = new TimeSpan(0L);
			ShowVoiceImage();
			SetProgressIndicator(isShow: false);
		};
		voiceManager.GetVoiceFailed += delegate
		{
			Tools.ShowMessage("单词发音文件获取失败，请检查网络连接");
			ShowVoiceImage();
			_isPlayVoice = false;
			SetProgressIndicator(isShow: false);
		};
		voiceManager.GetVoiceAsync(_currentWord.English);
	}

	private void SetProgressIndicator(bool isShow)
	{
		if (SystemTray.ProgressIndicator != null)
		{
			SystemTray.ProgressIndicator.IsVisible = isShow;
		}
	}

	private void HideChinesePanel()
	{
		((UIElement)chinesePanel).Visibility = (Visibility)1;
		((UIElement)isKownTextPanel).Visibility = (Visibility)0;
	}

	private void ShowChinesePanel()
	{
		((UIElement)chinesePanel).Visibility = (Visibility)0;
		((UIElement)isKownTextPanel).Visibility = (Visibility)1;
	}

	private void ShowWord()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		if (_currentWord == null)
		{
			Tools.ShowMessage("目前没有需要记忆的单词");
			HideAllControls();
			return;
		}
		executeTimer.Show();
		((FrameworkElement)this).DataContext = _currentWord;
		executeTimer.Show("DataContext");
		ShowAllControls();
		executeTimer.Show("ShowAllControls");
		HideChinesePanel();
		ShowIsKnowPanel();
		ShowWordInfo();
		SetItemsSource();
		executeTimer.Show("SetItemsSource");
		bool flag = ShowVoiceImage();
		executeTimer.Show("ShowVoiceImage");
		if (flag && new UserConfig().IsAutoPlayVoice)
		{
			PlayVoice();
		}
		executeTimer.Show("PlayVoice");
	}

	private void SetItemsSource()
	{
		List<WordGroupEntity> wordGroups = _currentWord.WordGroups;
		if (new UserConfig().IsShowWordGroup && wordGroups != null && wordGroups.Count != 0)
		{
			((ItemsControl)wordGroupListBox).ItemsSource = wordGroups;
			((UIElement)wordGroupStackPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)wordGroupStackPanel).Visibility = (Visibility)1;
		}
		List<SentenceEntity> sentences = _currentWord.Sentences;
		if (new UserConfig().IsShowSentence && sentences != null && sentences.Count != 0)
		{
			((ItemsControl)sentenceListBox).ItemsSource = sentences;
			((UIElement)sentenceStackPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)sentenceStackPanel).Visibility = (Visibility)1;
		}
		List<SynonymEntity> synonyms = _currentWord.Synonyms;
		if (new UserConfig().IsShowSynonym && synonyms != null && synonyms.Count != 0)
		{
			((ItemsControl)synonmyListBox).ItemsSource = synonyms;
			((UIElement)synonmyLStackPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)synonmyLStackPanel).Visibility = (Visibility)1;
		}
	}

	private bool ShowVoiceImage()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		string english = _currentWord.English;
		executeTimer.Show("getenglish");
		bool flag = VoiceManager.IsVoiceExist(english);
		executeTimer.Show("IsVoiceExist");
		((BitmapImage)voiceButton.ImageSource).UriSource = (flag ? new Uri("/Images/voice-yes.png", UriKind.Relative) : new Uri("/Images/voice-no.png", UriKind.Relative));
		executeTimer.Show("SetValue");
		return flag;
	}

	private void ShowWordInfo()
	{
		bookNameTextBlock.Text = WordBookManager.GetCurrentBook().BookName;
		wordbookTextBlock.Text = _currentWord.WordStatus;
		remeberLevelTextBlock.Text = (_currentWord.IsInTheWordBook ? $"{_currentWord.RememberLevel + 1} / {SystemConfig.AchievementRememberLevel + 1}" : $"{_currentWord.RememberTimes + 1} / {SystemConfig.NewWordRemeberTimes}");
	}

	private void ShowFirstWord()
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		_currentWord = WordBookManager.GetNextWord();
		executeTimer.Show("GetNextWord");
		ShowWord();
		executeTimer.Show("ShowWord");
	}

	private void HideAllControls()
	{
		((UIElement)ContentPanel).Visibility = (Visibility)1;
		((UIElement)buttonPanel).Visibility = (Visibility)1;
		((UIElement)TitlePanel).Visibility = (Visibility)1;
		((UIElement)nowordPanel).Visibility = (Visibility)0;
	}

	private void ShowAllControls()
	{
		((UIElement)ContentPanel).Visibility = (Visibility)0;
		((UIElement)buttonPanel).Visibility = (Visibility)0;
		((UIElement)TitlePanel).Visibility = (Visibility)0;
		((UIElement)nowordPanel).Visibility = (Visibility)1;
		contentScrollViewer.ScrollToVerticalOffset(0.0);
	}

	private void ShowIsKnowPanel()
	{
		((UIElement)isKownTextPanel).Visibility = (Visibility)0;
		((UIElement)isKownButtonPanel).Visibility = (Visibility)0;
	}

	private void HideIsKnowPanel()
	{
		((UIElement)isKownTextPanel).Visibility = (Visibility)1;
		((UIElement)isKownButtonPanel).Visibility = (Visibility)1;
	}

	private void ShowIsRightPanel()
	{
		((UIElement)chinesePanel).Visibility = (Visibility)0;
		((UIElement)isRightButtonPanel).Visibility = (Visibility)0;
	}

	private void HideIsRightPanel()
	{
		((UIElement)isRightButtonPanel).Visibility = (Visibility)1;
	}

	private void ShowNextPanel()
	{
		((UIElement)chinesePanel).Visibility = (Visibility)0;
		((UIElement)nextButtonPanel).Visibility = (Visibility)0;
	}

	private void HideNextPanel()
	{
		((UIElement)nextButtonPanel).Visibility = (Visibility)1;
	}

	private void testButton_Click(object sender, EventArgs e)
	{
	}

	private void TestProgressIndicator()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		if (_progressIndicator == null)
		{
			_progressIndicator = new ProgressIndicator();
			_progressIndicator.IsVisible = true;
			SystemTray.ProgressIndicator = _progressIndicator;
		}
		_progressIndicator.IsIndeterminate = true;
	}
}
