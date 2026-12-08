using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using EbbinghausWord.BLL;
using EbbinghausWord.Common;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;

namespace EbbinghausWord;

public class App : Application
{
	private bool _contentLoaded;

	private bool phoneApplicationInitialized;

	public PhoneApplicationFrame RootFrame { get; private set; }

	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/EbbinghausWord;component/App.xaml", UriKind.Relative));
		}
	}

	public App()
	{
		((Application)this).UnhandledException += Application_UnhandledException;
		InitializeComponent();
		InitializePhoneApplication();
		if (Debugger.IsAttached)
		{
			Application.Current.Host.Settings.EnableFrameRateCounter = true;
			PhoneApplicationService.Current.UserIdleDetectionMode = (IdleDetectionMode)1;
		}
	}

	private void Application_Launching(object sender, LaunchingEventArgs e)
	{
		SystemConfig.CheckLicense();
		FeedbackManager.CalcCount();
	}

	private void Application_Activated(object sender, ActivatedEventArgs e)
	{
		SystemConfig.CheckLicense();
		FeedbackManager.CalcCount();
		SefeTask.ResetSafelyTaskFlag();
	}

	private void Application_Deactivated(object sender, DeactivatedEventArgs e)
	{
		WordQueueManager.SerielizeQueue();
		ScoreManager.InitScore();
	}

	private void Application_Closing(object sender, ClosingEventArgs e)
	{
		WordQueueManager.SerielizeQueue();
		ScoreManager.InitScore();
	}

	private void RootFrame_NavigationFailed(object sender, NavigationFailedEventArgs e)
	{
		if (Debugger.IsAttached)
		{
			Debugger.Break();
		}
		e.Handled = false;
	}

	private void Application_UnhandledException(object sender, ApplicationUnhandledExceptionEventArgs e)
	{
		if (Debugger.IsAttached)
		{
			Debugger.Break();
		}
		WordQueueManager.ClearQueue();
		e.Handled = false;
	}

	private void InitializePhoneApplication()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (!phoneApplicationInitialized)
		{
			RootFrame = (PhoneApplicationFrame)(object)new TransitionFrame();
			((Frame)RootFrame).Navigated += new NavigatedEventHandler(CompleteInitializePhoneApplication);
			((Frame)RootFrame).NavigationFailed += new NavigationFailedEventHandler(RootFrame_NavigationFailed);
			phoneApplicationInitialized = true;
		}
	}

	private void CompleteInitializePhoneApplication(object sender, NavigationEventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if ((object)((Application)this).RootVisual != RootFrame)
		{
			((Application)this).RootVisual = (UIElement)(object)RootFrame;
		}
		((Frame)RootFrame).Navigated -= new NavigatedEventHandler(CompleteInitializePhoneApplication);
	}
}
