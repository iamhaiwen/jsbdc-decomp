using System;
using System.Net;
using EbbinghausWord.Common;
using Microsoft.Phone.Tasks;

namespace EbbinghausWord.BLL;

public class FeedbackManager
{
	private static string GetFeedbackMailTitle()
	{
		return $"极速背单词{SystemConfig.Version}{new UserConfig().UserBookId}{SystemConfig.AppCode}";
	}

	public static void OpenFeedbackMail()
	{
		EmailComposeTask val = SefeTask.SafelyCreateTask<EmailComposeTask>();
		if (val != null)
		{
			val.To = "derekxu416@hotmail.com";
			val.Subject = GetFeedbackMailTitle();
			val.Show();
		}
	}

	public static void OpenRank()
	{
		MarketplaceReviewTask val = SefeTask.SafelyCreateTask<MarketplaceReviewTask>();
		if (val != null)
		{
			val.Show();
		}
	}

	public static void OpenPaidMarkeplace()
	{
		MarketplaceDetailTask val = SefeTask.SafelyCreateTask<MarketplaceDetailTask>();
		if (val != null)
		{
			val.ContentIdentifier = "fbb78ae3-e82c-468b-808a-3df7828e7c83";
			val.ContentType = (MarketplaceContentType)1;
			val.Show();
		}
	}

	public static void CalcCount()
	{
		try
		{
			string nowString = DateTime.Now.ToEWDateFormat();
			UserConfig userConfig = new UserConfig();
			if (!(nowString == userConfig.LastCalcCountDate))
			{
				string uriString = "http://218.3.209.66:9999/default.aspx?b=" + userConfig.UserBookId + "&v=" + SystemConfig.Version + SystemConfig.AppCode;
				WebClient webClient = new WebClient();
				webClient.OpenReadCompleted += delegate
				{
					userConfig.LastCalcCountDate = nowString;
				};
				webClient.OpenReadAsync(new Uri(uriString, UriKind.Absolute));
			}
		}
		catch (Exception)
		{
		}
	}
}
