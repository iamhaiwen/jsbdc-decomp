using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Coding4Fun.Phone.Controls;
using EbbinghausWord.Common;
using EbbinghausWord.Entities;
using Microsoft.Phone.Controls;

namespace EbbinghausWord.BLL;

public static class Tools
{
	[Obsolete]
	public static void AddToQueue(this List<WordEntity> wordList, Queue<WordEntity> queue)
	{
		foreach (WordEntity word in wordList)
		{
			queue.Enqueue(word);
		}
	}

	public static string ToEWDateFormat(this DateTime dateTime)
	{
		return dateTime.ToString("yyyy-MM-dd");
	}

	public static void ShowMessage(string title, string message)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ToastPrompt toastPrompt = new ToastPrompt();
		toastPrompt.Title = title;
		toastPrompt.Message = message;
		((Control)toastPrompt).Foreground = (Brush)new SolidColorBrush(Colors.White);
		toastPrompt.Show();
	}

	public static void ShowMessage(string message)
	{
		ShowMessage("", message);
	}

	public static void SetToggleSwitchWithChinese(ToggleSwitch toggleSwitch)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		DependencyProperty contentProperty = ContentControl.ContentProperty;
		Binding val = new Binding("IsChecked");
		val.Source = toggleSwitch;
		val.Converter = (IValueConverter)(object)new ChineseOffOnConverter();
		((FrameworkElement)toggleSwitch).SetBinding(contentProperty, val);
	}

	public static ObservableCollection<T> ToObservable<T>(this IEnumerable<T> collection)
	{
		return new ObservableCollection<T>(collection);
	}
}
