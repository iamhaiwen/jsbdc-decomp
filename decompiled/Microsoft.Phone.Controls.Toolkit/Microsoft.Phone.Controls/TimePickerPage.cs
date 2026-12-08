using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Phone.Controls.Primitives;

namespace Microsoft.Phone.Controls;

public class TimePickerPage : DateTimePickerPageBase
{
	internal VisualStateGroup VisibilityStates;

	internal VisualState Open;

	internal VisualState Closed;

	internal PlaneProjection PlaneProjection;

	internal Rectangle SystemTrayPlaceholder;

	internal LoopingSelector PrimarySelector;

	internal LoopingSelector SecondarySelector;

	internal LoopingSelector TertiarySelector;

	private bool _contentLoaded;

	public TimePickerPage()
	{
		InitializeComponent();
		PrimarySelector.DataSource = (DateTimeWrapper.CurrentCultureUsesTwentyFourHourClock() ? ((DataSource)new TwentyFourHourDataSource()) : ((DataSource)new TwelveHourDataSource()));
		SecondarySelector.DataSource = new MinuteDataSource();
		TertiarySelector.DataSource = new AmPmDataSource();
		InitializeDateTimePickerPage(PrimarySelector, SecondarySelector, TertiarySelector);
	}

	protected override IEnumerable<LoopingSelector> GetSelectorsOrderedByCulturePattern()
	{
		return DateTimePickerPageBase.GetSelectorsOrderedByCulturePattern(CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern.ToUpperInvariant(), new char[3] { 'H', 'M', 'T' }, new LoopingSelector[3] { PrimarySelector, SecondarySelector, TertiarySelector });
	}

	protected override void OnOrientationChanged(OrientationChangedEventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((PhoneApplicationPage)this).OnOrientationChanged(e);
		((UIElement)SystemTrayPlaceholder).Visibility = (Visibility)((1 & e.Orientation) == 0);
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
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Application.LoadComponent((object)this, new Uri("/Microsoft.Phone.Controls.Toolkit;component/DateTimePickers/TimePickerPage.xaml", UriKind.Relative));
			VisibilityStates = (VisualStateGroup)((FrameworkElement)this).FindName("VisibilityStates");
			Open = (VisualState)((FrameworkElement)this).FindName("Open");
			Closed = (VisualState)((FrameworkElement)this).FindName("Closed");
			PlaneProjection = (PlaneProjection)((FrameworkElement)this).FindName("PlaneProjection");
			SystemTrayPlaceholder = (Rectangle)((FrameworkElement)this).FindName("SystemTrayPlaceholder");
			PrimarySelector = (LoopingSelector)((FrameworkElement)this).FindName("PrimarySelector");
			SecondarySelector = (LoopingSelector)((FrameworkElement)this).FindName("SecondarySelector");
			TertiarySelector = (LoopingSelector)((FrameworkElement)this).FindName("TertiarySelector");
		}
	}
}
