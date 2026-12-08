using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Coding4Fun.Phone.Controls.Data;

namespace Coding4Fun.Phone.Controls;

public class AboutPrompt : ActionPopUp<object, PopUpResult>
{
	public static readonly DependencyProperty IsPromptModeProperty = DependencyProperty.Register("IsPromptMode", typeof(bool), typeof(AboutPrompt), new PropertyMetadata((object)true, new PropertyChangedCallback(OnIsPromptModeChanged)));

	public static readonly DependencyProperty WaterMarkProperty = DependencyProperty.Register("WaterMark", typeof(object), typeof(AboutPrompt), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty VersionNumberProperty = DependencyProperty.Register("VersionNumber", typeof(object), typeof(AboutPrompt), new PropertyMetadata((object)("v" + PhoneHelper.GetAppAttribute("Version").Replace(".0.0", ""))));

	public static readonly DependencyProperty BodyProperty = DependencyProperty.Register("Body", typeof(object), typeof(AboutPrompt), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty FooterProperty = DependencyProperty.Register("Footer", typeof(object), typeof(AboutPrompt), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(AboutPrompt), new PropertyMetadata((object)PhoneHelper.GetAppAttribute("Title")));

	public bool IsPromptMode
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsPromptModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsPromptModeProperty, (object)value);
		}
	}

	public object WaterMark
	{
		get
		{
			return ((DependencyObject)this).GetValue(WaterMarkProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WaterMarkProperty, value);
		}
	}

	public string VersionNumber
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(VersionNumberProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VersionNumberProperty, (object)value);
		}
	}

	public object Body
	{
		get
		{
			return ((DependencyObject)this).GetValue(BodyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BodyProperty, value);
		}
	}

	public object Footer
	{
		get
		{
			return ((DependencyObject)this).GetValue(FooterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FooterProperty, value);
		}
	}

	public string Title
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TitleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TitleProperty, (object)value);
		}
	}

	public AboutPrompt()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(AboutPrompt);
		RoundButton roundButton = new RoundButton();
		((ButtonBase)roundButton).Click += new RoutedEventHandler(ok_Click);
		base.ActionPopUpButtons.Add((Button)(object)roundButton);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		SetIsPromptMode(IsPromptMode);
	}

	private static void OnIsPromptModeChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		AboutPrompt aboutPrompt = (AboutPrompt)(object)o;
		if (aboutPrompt != null && aboutPrompt.ActionButtonArea != null && ((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			aboutPrompt.SetIsPromptMode((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
	}

	private void SetIsPromptMode(bool value)
	{
		if (ActionButtonArea != null)
		{
			((UIElement)ActionButtonArea).Visibility = (Visibility)(!value);
		}
	}

	private void ok_Click(object sender, RoutedEventArgs e)
	{
		OnCompleted(new PopUpEventArgs<object, PopUpResult>
		{
			PopUpResult = PopUpResult.Ok
		});
	}

	public void Show(string authorName, string twitterName = null, string emailAddress = null, string websiteUrl = null)
	{
		List<AboutPersonItem> list = new List<AboutPersonItem>();
		list.Add(new AboutPersonItem
		{
			Role = "me",
			AuthorName = authorName
		});
		List<AboutPersonItem> list2 = list;
		if (!string.IsNullOrEmpty(twitterName))
		{
			list2.Add(new AboutPersonItem
			{
				Role = "twitter",
				WebSiteUrl = "http://www.twitter.com/" + twitterName.TrimStart('@')
			});
		}
		if (!string.IsNullOrEmpty(websiteUrl))
		{
			list2.Add(new AboutPersonItem
			{
				Role = "web",
				WebSiteUrl = websiteUrl
			});
		}
		if (!string.IsNullOrEmpty(emailAddress))
		{
			list2.Add(new AboutPersonItem
			{
				Role = "email",
				EmailAddress = emailAddress
			});
		}
		Show(list2.ToArray());
	}

	public void Show(params AboutPersonItem[] people)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		if (people != null && people.Length > 0)
		{
			StackPanel val = new StackPanel();
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)3;
			((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)3;
			StackPanel val2 = val;
			for (int num = people.Length - 1; num >= 0; num--)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children).Insert(0, (UIElement)(object)people[num]);
			}
			Body = val2;
		}
		base.Show();
	}
}
