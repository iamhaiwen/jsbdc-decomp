using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using EbbinghausWord.Entities;

namespace EbbinghausWord.Controls;

public class WordListControl : UserControl
{
	private List<WordEntity> _wordList;

	internal Grid LayoutRoot;

	internal TextBlock totalTextBlock;

	internal ListBox wordListBox;

	private bool _contentLoaded;

	public List<WordEntity> WordList
	{
		get
		{
			return _wordList;
		}
		set
		{
			_wordList = value;
			if (_wordList == null)
			{
				totalTextBlock.Text = "共 0 个";
				return;
			}
			totalTextBlock.Text = $"共 {_wordList.Count} 个";
			((ItemsControl)wordListBox).ItemsSource = _wordList;
		}
	}

	public WordListControl()
	{
		InitializeComponent();
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (_wordList == null)
		{
			totalTextBlock.Text = "共 0 个";
		}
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
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Controls/WordListControl.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			totalTextBlock = (TextBlock)((FrameworkElement)this).FindName("totalTextBlock");
			wordListBox = (ListBox)((FrameworkElement)this).FindName("wordListBox");
		}
	}
}
