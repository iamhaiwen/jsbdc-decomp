using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using EbbinghausWord.BLL;
using EbbinghausWord.Controls;
using Microsoft.Phone.Controls;

namespace EbbinghausWord.Pages;

public class ScorePage : PhoneApplicationPage
{
	internal Grid LayoutRoot;

	internal TextBlock PageTitle;

	internal TextBlock isLeanringBookTextBlock;

	internal TextBlock totalScoreTextBlock;

	internal TextBlock todayScoreTextBlock;

	internal TextBlock currentScoreTextBlock;

	internal TextBlock completeRatioTextBlock;

	internal ListBox scoreListBox;

	internal LoadingControl loadingControl;

	private bool _contentLoaded;

	public ScorePage()
	{
		InitializeComponent();
		double score = 0.0;
		int totalScore = 0;
		string bookName = "";
		double todayScore = 0.0;
		List<ScoreEntity> scores = null;
		loadingControl.Loading(delegate
		{
			ScoreManager.InitScore();
			score = ScoreManager.GetCurrentScore();
			totalScore = ScoreManager.GetCurrentBookTotalScore();
			bookName = WordBookManager.GetCurrentBook().BookName;
			scores = ScoreManager.Scores.OrderByDescending((ScoreEntity x) => x.Date).ToList();
			todayScore = double.Parse(scores[0].Score) - double.Parse(scores[1].Score);
		}, delegate
		{
			totalScoreTextBlock.Text = $"总分：{totalScore}";
			isLeanringBookTextBlock.Text = $"正在学习：{bookName}";
			todayScoreTextBlock.Text = todayScore.ToString("0.0");
			currentScoreTextBlock.Text = score.ToString("0.0");
			completeRatioTextBlock.Text = (score / (double)totalScore * 100.0).ToString("0.000");
			((ItemsControl)scoreListBox).ItemsSource = scores;
		});
	}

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
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Pages/ScorePage.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			PageTitle = (TextBlock)((FrameworkElement)this).FindName("PageTitle");
			isLeanringBookTextBlock = (TextBlock)((FrameworkElement)this).FindName("isLeanringBookTextBlock");
			totalScoreTextBlock = (TextBlock)((FrameworkElement)this).FindName("totalScoreTextBlock");
			todayScoreTextBlock = (TextBlock)((FrameworkElement)this).FindName("todayScoreTextBlock");
			currentScoreTextBlock = (TextBlock)((FrameworkElement)this).FindName("currentScoreTextBlock");
			completeRatioTextBlock = (TextBlock)((FrameworkElement)this).FindName("completeRatioTextBlock");
			scoreListBox = (ListBox)((FrameworkElement)this).FindName("scoreListBox");
			loadingControl = (LoadingControl)((FrameworkElement)this).FindName("loadingControl");
		}
	}
}
