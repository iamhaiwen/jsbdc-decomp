using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using EbbinghausWord.BLL;
using EbbinghausWord.Common;
using EbbinghausWord.Controls;
using EbbinghausWord.DAL;
using EbbinghausWord.Entities;
using Microsoft.Phone.Controls;

namespace EbbinghausWord.Pages;

public class SelectBookPage : PhoneApplicationPage
{
	internal Grid LayoutRoot;

	internal StackPanel TitlePanel;

	internal TextBlock PageTitle;

	internal Grid ContentPanel;

	internal ListBox selectBookListBox;

	internal LoadingControl loadingControl;

	private bool _contentLoaded;

	private List<BookEntity> books;

	private int _originBookId = new UserConfig().UserBookId;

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
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/Pages/SelectBookPage.xaml", UriKind.Relative));
			LayoutRoot = (Grid)((FrameworkElement)this).FindName("LayoutRoot");
			TitlePanel = (StackPanel)((FrameworkElement)this).FindName("TitlePanel");
			PageTitle = (TextBlock)((FrameworkElement)this).FindName("PageTitle");
			ContentPanel = (Grid)((FrameworkElement)this).FindName("ContentPanel");
			selectBookListBox = (ListBox)((FrameworkElement)this).FindName("selectBookListBox");
			loadingControl = (LoadingControl)((FrameworkElement)this).FindName("loadingControl");
		}
	}

	public SelectBookPage()
	{
		InitializeComponent();
		LoadingControl obj = loadingControl;
		Action startAction = delegate
		{
			ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
			books = BookDAL.GetAllBookDetails();
			executeTimer.Show("GetAllBookDetails");
		};
		obj.Loading(startAction, delegate
		{
			((ItemsControl)selectBookListBox).ItemsSource = books;
		});
	}

	private void HyperlinkButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		BookEntity bookEntity = ((FrameworkElement)((sender is FrameworkElement) ? sender : null)).Tag as BookEntity;
		int bookId = bookEntity.BookId;
		if ((int)MessageBox.Show($"您选择了 {bookEntity.BookName}，是否进行学习？", "选择课本", (MessageBoxButton)1) != 2)
		{
			ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
			new UserConfig().UserBookId = bookId;
			WordBookManager.IsNeedReflesh = true;
			BookDAL.InitCurrentBookWord();
			WordBookManager.InitUserWord();
			executeTimer.Show("InitUserWord");
			((ItemsControl)selectBookListBox).ItemsSource = null;
			((ItemsControl)selectBookListBox).ItemsSource = books;
			if (_originBookId == 0)
			{
				((Page)this).NavigationService.Navigate(new Uri("/Pages/ReviewWordPage.xaml", UriKind.RelativeOrAbsolute));
			}
		}
	}
}
