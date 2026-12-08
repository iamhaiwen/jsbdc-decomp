using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using EbbinghausWord.BLL;
using EbbinghausWord.Controls;
using EbbinghausWord.Entities;
using Microsoft.Phone.Controls;

namespace EbbinghausWord.Pages;

public class StudyAchievementPage : PhoneApplicationPage
{
	internal Grid LayoutRoot;

	internal WordListControl reviewWordListControl;

	internal WordListControl achievementWordListControl;

	internal WordListControl learningWordListControl;

	internal LoadingControl loadingControl;

	private bool _contentLoaded;

	public StudyAchievementPage()
	{
		InitializeComponent();
	}

	private void PhoneApplicationPage_Loaded(object sender, RoutedEventArgs e)
	{
		List<WordEntity> reviewWords = null;
		List<WordEntity> achievementWords = null;
		List<WordEntity> learningWords = null;
		loadingControl.Loading(delegate
		{
			reviewWords = ReviewManager.GetReviewWordBook();
			achievementWords = WordBookManager.GetAchievementWords();
			learningWords = WordBookManager.GetLearningWords();
		}, delegate
		{
			reviewWordListControl.WordList = reviewWords;
			achievementWordListControl.WordList = achievementWords;
			learningWordListControl.WordList = learningWords;
		});
	}

	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Pages/StudyAchievementPage.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			reviewWordListControl = (WordListControl)((FrameworkElement)this).FindName("reviewWordListControl");
			achievementWordListControl = (WordListControl)((FrameworkElement)this).FindName("achievementWordListControl");
			learningWordListControl = (WordListControl)((FrameworkElement)this).FindName("learningWordListControl");
			loadingControl = (LoadingControl)((FrameworkElement)this).FindName("loadingControl");
		}
	}
}
