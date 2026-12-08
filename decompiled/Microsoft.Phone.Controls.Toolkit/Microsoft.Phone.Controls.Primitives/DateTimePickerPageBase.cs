using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using Microsoft.Phone.Controls.LocalizedResources;
using Microsoft.Phone.Shell;

namespace Microsoft.Phone.Controls.Primitives;

public abstract class DateTimePickerPageBase : PhoneApplicationPage, IDateTimePickerPage
{
	private const string VisibilityGroupName = "VisibilityStates";

	private const string OpenVisibilityStateName = "Open";

	private const string ClosedVisibilityStateName = "Closed";

	private const string StateKey_Value = "DateTimePickerPageBase_State_Value";

	private LoopingSelector _primarySelectorPart;

	private LoopingSelector _secondarySelectorPart;

	private LoopingSelector _tertiarySelectorPart;

	private Storyboard _closedStoryboard;

	private DateTime? _value;

	public DateTime? Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
			DateTimeWrapper selectedItem = new DateTimeWrapper(_value.GetValueOrDefault(DateTime.Now));
			_primarySelectorPart.DataSource.SelectedItem = selectedItem;
			_secondarySelectorPart.DataSource.SelectedItem = selectedItem;
			_tertiarySelectorPart.DataSource.SelectedItem = selectedItem;
		}
	}

	protected void InitializeDateTimePickerPage(LoopingSelector primarySelector, LoopingSelector secondarySelector, LoopingSelector tertiarySelector)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected O, but got Unknown
		if (primarySelector == null)
		{
			throw new ArgumentNullException("primarySelector");
		}
		if (secondarySelector == null)
		{
			throw new ArgumentNullException("secondarySelector");
		}
		if (tertiarySelector == null)
		{
			throw new ArgumentNullException("tertiarySelector");
		}
		_primarySelectorPart = primarySelector;
		_secondarySelectorPart = secondarySelector;
		_tertiarySelectorPart = tertiarySelector;
		_primarySelectorPart.DataSource.SelectionChanged += OnDataSourceSelectionChanged;
		_secondarySelectorPart.DataSource.SelectionChanged += OnDataSourceSelectionChanged;
		_tertiarySelectorPart.DataSource.SelectionChanged += OnDataSourceSelectionChanged;
		_primarySelectorPart.IsExpandedChanged += new DependencyPropertyChangedEventHandler(OnSelectorIsExpandedChanged);
		_secondarySelectorPart.IsExpandedChanged += new DependencyPropertyChangedEventHandler(OnSelectorIsExpandedChanged);
		_tertiarySelectorPart.IsExpandedChanged += new DependencyPropertyChangedEventHandler(OnSelectorIsExpandedChanged);
		((UIElement)_primarySelectorPart).Visibility = (Visibility)1;
		((UIElement)_secondarySelectorPart).Visibility = (Visibility)1;
		((UIElement)_tertiarySelectorPart).Visibility = (Visibility)1;
		int num = 0;
		foreach (LoopingSelector item in GetSelectorsOrderedByCulturePattern())
		{
			Grid.SetColumn((FrameworkElement)(object)item, num);
			((UIElement)item).Visibility = (Visibility)0;
			num++;
		}
		DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)this, 0);
		FrameworkElement val = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
		if (val != null)
		{
			foreach (VisualStateGroup visualStateGroup in VisualStateManager.GetVisualStateGroups(val))
			{
				VisualStateGroup val2 = visualStateGroup;
				if (!("VisibilityStates" == val2.Name))
				{
					continue;
				}
				foreach (VisualState state in val2.States)
				{
					VisualState val3 = state;
					if ("Closed" == val3.Name && val3.Storyboard != null)
					{
						_closedStoryboard = val3.Storyboard;
						((Timeline)_closedStoryboard).Completed += OnClosedStoryboardCompleted;
					}
				}
			}
		}
		if (((PhoneApplicationPage)this).ApplicationBar != null)
		{
			foreach (object button in ((PhoneApplicationPage)this).ApplicationBar.Buttons)
			{
				IApplicationBarIconButton val4 = (IApplicationBarIconButton)((button is IApplicationBarIconButton) ? button : null);
				if (val4 != null)
				{
					if ("DONE" == ((IApplicationBarMenuItem)val4).Text)
					{
						((IApplicationBarMenuItem)val4).Text = ControlResources.DateTimePickerDoneText;
						((IApplicationBarMenuItem)val4).Click += OnDoneButtonClick;
					}
					else if ("CANCEL" == ((IApplicationBarMenuItem)val4).Text)
					{
						((IApplicationBarMenuItem)val4).Text = ControlResources.DateTimePickerCancelText;
						((IApplicationBarMenuItem)val4).Click += OnCancelButtonClick;
					}
				}
			}
		}
		VisualStateManager.GoToState((Control)(object)this, "Open", true);
	}

	private void OnDataSourceSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		DataSource dataSource = (DataSource)sender;
		_primarySelectorPart.DataSource.SelectedItem = dataSource.SelectedItem;
		_secondarySelectorPart.DataSource.SelectedItem = dataSource.SelectedItem;
		_tertiarySelectorPart.DataSource.SelectedItem = dataSource.SelectedItem;
	}

	private void OnSelectorIsExpandedChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue)
		{
			_primarySelectorPart.IsExpanded = sender == _primarySelectorPart;
			_secondarySelectorPart.IsExpanded = sender == _secondarySelectorPart;
			_tertiarySelectorPart.IsExpanded = sender == _tertiarySelectorPart;
		}
	}

	private void OnDoneButtonClick(object sender, EventArgs e)
	{
		_value = ((DateTimeWrapper)_primarySelectorPart.DataSource.SelectedItem).DateTime;
		ClosePickerPage();
	}

	private void OnCancelButtonClick(object sender, EventArgs e)
	{
		_value = null;
		ClosePickerPage();
	}

	protected override void OnBackKeyPress(CancelEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		e.Cancel = true;
		ClosePickerPage();
	}

	private void ClosePickerPage()
	{
		if (_closedStoryboard != null)
		{
			VisualStateManager.GoToState((Control)(object)this, "Closed", true);
		}
		else
		{
			OnClosedStoryboardCompleted(null, null);
		}
	}

	private void OnClosedStoryboardCompleted(object sender, EventArgs e)
	{
		((Page)this).NavigationService.GoBack();
	}

	protected abstract IEnumerable<LoopingSelector> GetSelectorsOrderedByCulturePattern();

	protected static IEnumerable<LoopingSelector> GetSelectorsOrderedByCulturePattern(string pattern, char[] patternCharacters, LoopingSelector[] selectors)
	{
		if (pattern == null)
		{
			throw new ArgumentNullException("pattern");
		}
		if (patternCharacters == null)
		{
			throw new ArgumentNullException("patternCharacters");
		}
		if (selectors == null)
		{
			throw new ArgumentNullException("selectors");
		}
		if (patternCharacters.Length != selectors.Length)
		{
			throw new ArgumentException("Arrays must contain the same number of elements.");
		}
		List<Tuple<int, LoopingSelector>> list = new List<Tuple<int, LoopingSelector>>(patternCharacters.Length);
		for (int i = 0; i < patternCharacters.Length; i++)
		{
			list.Add(new Tuple<int, LoopingSelector>(pattern.IndexOf(patternCharacters[i]), selectors[i]));
		}
		return from p in list
			where -1 != p.Item1
			orderby p.Item1
			select p.Item2 into s
			where null != s
			select s;
	}

	protected override void OnNavigatedFrom(NavigationEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Page)this).OnNavigatedFrom(e);
		if ("app://external/" == e.Uri.ToString())
		{
			((PhoneApplicationPage)this).State["DateTimePickerPageBase_State_Value"] = Value;
		}
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Page)this).OnNavigatedTo(e);
		if (((PhoneApplicationPage)this).State.ContainsKey("DateTimePickerPageBase_State_Value"))
		{
			Value = ((PhoneApplicationPage)this).State["DateTimePickerPageBase_State_Value"] as DateTime?;
			if (((Page)this).NavigationService.CanGoBack)
			{
				((Page)this).NavigationService.GoBack();
			}
		}
	}
}
