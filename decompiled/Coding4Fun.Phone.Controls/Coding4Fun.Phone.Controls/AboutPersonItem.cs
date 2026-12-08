using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Coding4Fun.Phone.Controls.Data;
using Microsoft.Phone.Tasks;

namespace Coding4Fun.Phone.Controls;

public class AboutPersonItem : Control
{
	private const string EmailAddressName = "emailAddress";

	private const string WebsiteName = "website";

	private const string AuthorTxtBlockName = "author";

	private const string Http = "http://";

	private const string Https = "https://";

	private const string Twitter = "www.twitter.com";

	private TextBlock _emailAddress;

	private TextBlock _website;

	private TextBlock _author;

	private string _webSiteUrl;

	public static readonly DependencyProperty WebSiteDisplayProperty = DependencyProperty.Register("WebSiteDisplay", typeof(string), typeof(AboutPersonItem), new PropertyMetadata((object)""));

	public static readonly DependencyProperty RoleProperty = DependencyProperty.Register("Role", typeof(string), typeof(AboutPersonItem), new PropertyMetadata((object)""));

	public static readonly DependencyProperty EmailAddressProperty = DependencyProperty.Register("EmailAddress", typeof(string), typeof(AboutPersonItem), new PropertyMetadata((object)""));

	public static readonly DependencyProperty AuthorNameProperty = DependencyProperty.Register("AuthorName", typeof(string), typeof(AboutPersonItem), new PropertyMetadata((object)""));

	public string WebSiteUrl
	{
		get
		{
			return _webSiteUrl;
		}
		set
		{
			_webSiteUrl = value;
			WebSiteDisplay = value;
			SetVisibility(_website);
		}
	}

	protected internal string WebSiteDisplay
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(WebSiteDisplayProperty);
		}
		set
		{
			if (value != null)
			{
				value = value.ToLowerInvariant().TrimEnd('/');
				if (value.StartsWith("https://"))
				{
					value = value.Remove(0, "https://".Length);
				}
				if (value.StartsWith("http://"))
				{
					value = value.Remove(0, "http://".Length);
				}
				if (!string.IsNullOrEmpty(value) && value.StartsWith("www.twitter.com"))
				{
					value = "@" + value.Remove(0, "www.twitter.com".Length).TrimStart('/');
				}
			}
			((DependencyObject)this).SetValue(WebSiteDisplayProperty, (object)value);
		}
	}

	public string Role
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(RoleProperty);
		}
		set
		{
			if (value != null)
			{
				value = value.ToLowerInvariant();
			}
			((DependencyObject)this).SetValue(RoleProperty, (object)value);
		}
	}

	public string EmailAddress
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(EmailAddressProperty);
		}
		set
		{
			if (value != null)
			{
				value = value.ToLowerInvariant();
			}
			((DependencyObject)this).SetValue(EmailAddressProperty, (object)value);
			SetVisibility(_emailAddress);
		}
	}

	public string AuthorName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(AuthorNameProperty);
		}
		set
		{
			if (value != null)
			{
				value = value.ToLowerInvariant();
			}
			((DependencyObject)this).SetValue(AuthorNameProperty, (object)value);
			SetVisibility(_author);
		}
	}

	public AboutPersonItem()
	{
		((Control)this).DefaultStyleKey = typeof(AboutPersonItem);
	}

	public override void OnApplyTemplate()
	{
		((FrameworkElement)this).OnApplyTemplate();
		if (_website != null)
		{
			((UIElement)_website).ManipulationCompleted -= websiteClick_ManipulationCompleted;
		}
		if (_emailAddress != null)
		{
			((UIElement)_emailAddress).ManipulationCompleted -= email_ManipulationCompleted;
		}
		ref TextBlock emailAddress = ref _emailAddress;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("emailAddress");
		emailAddress = (TextBlock)(object)((templateChild is TextBlock) ? templateChild : null);
		ref TextBlock website = ref _website;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("website");
		website = (TextBlock)(object)((templateChild2 is TextBlock) ? templateChild2 : null);
		ref TextBlock author = ref _author;
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("author");
		author = (TextBlock)(object)((templateChild3 is TextBlock) ? templateChild3 : null);
		SetVisibility(_emailAddress);
		SetVisibility(_website);
		SetVisibility(_author);
		if (_emailAddress != null)
		{
			((UIElement)_emailAddress).ManipulationCompleted += email_ManipulationCompleted;
		}
		if (_website != null)
		{
			((UIElement)_website).ManipulationCompleted += websiteClick_ManipulationCompleted;
		}
	}

	private static void SetVisibility(TextBlock control)
	{
		if (control != null)
		{
			((UIElement)control).Visibility = (Visibility)(string.IsNullOrEmpty(control.Text) ? 1 : 0);
		}
	}

	protected internal void email_ManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		EmailComposeTask val = new EmailComposeTask();
		val.To = EmailAddress;
		val.Subject = PhoneHelper.GetAppAttribute("Title") + " Feedback";
		EmailComposeTask val2 = val;
		val2.Show();
	}

	protected internal void websiteClick_ManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
	{
		NavigateTo(WebSiteUrl);
	}

	private static void NavigateTo(string uri)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		WebBrowserTask val = new WebBrowserTask();
		val.Uri = new Uri(uri);
		WebBrowserTask val2 = val;
		val2.Show();
	}
}
