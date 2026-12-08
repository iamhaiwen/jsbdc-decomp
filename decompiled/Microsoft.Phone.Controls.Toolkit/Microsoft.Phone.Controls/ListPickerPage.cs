using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using Microsoft.Phone.Controls.LocalizedResources;
using Microsoft.Phone.Shell;

namespace Microsoft.Phone.Controls;

public class ListPickerPage : PhoneApplicationPage
{
	private const string StateKey_Value = "ListPickerPage_State_Value";

	private PageOrientation lastOrientation;

	private static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register("isOIsOpenpen", typeof(bool), typeof(ListPickerPage), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsOpenChanged)));

	internal Grid MainGrid;

	internal TextBlock HeaderTitle;

	internal ListBox Picker;

	private bool _contentLoaded;

	public string HeaderText { get; set; }

	public IList Items { get; private set; }

	public SelectionMode SelectionMode { get; set; }

	public object SelectedItem { get; set; }

	public IList SelectedItems { get; private set; }

	public DataTemplate FullModeItemTemplate { get; set; }

	private bool IsOpen
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsOpenProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsOpenProperty, (object)value);
		}
	}

	private static void OnIsOpenChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		(o as ListPickerPage).OnIsOpenChanged();
	}

	private void OnIsOpenChanged()
	{
		UpdateVisualState(useTransitions: true);
	}

	public ListPickerPage()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		InitializeComponent();
		Items = new List<object>();
		SelectedItems = new List<object>();
		((FrameworkElement)this).Loaded += new RoutedEventHandler(OnLoaded);
		((FrameworkElement)this).Unloaded += new RoutedEventHandler(OnUnloaded);
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		((PhoneApplicationPage)this).OrientationChanged += OnOrientationChanged;
		lastOrientation = ((PhoneApplicationPage)this).Orientation;
		if (((PhoneApplicationPage)this).ApplicationBar != null)
		{
			foreach (object button in ((PhoneApplicationPage)this).ApplicationBar.Buttons)
			{
				IApplicationBarIconButton val = (IApplicationBarIconButton)((button is IApplicationBarIconButton) ? button : null);
				if (val != null)
				{
					if ("DONE" == ((IApplicationBarMenuItem)val).Text)
					{
						((IApplicationBarMenuItem)val).Text = ControlResources.DateTimePickerDoneText;
						((IApplicationBarMenuItem)val).Click += OnDoneButtonClick;
					}
					else if ("CANCEL" == ((IApplicationBarMenuItem)val).Text)
					{
						((IApplicationBarMenuItem)val).Text = ControlResources.DateTimePickerCancelText;
						((IApplicationBarMenuItem)val).Click += OnCancelButtonClick;
					}
				}
			}
		}
		SetupListItems(-90.0);
		PlaneProjection val2 = (PlaneProjection)((UIElement)HeaderTitle).Projection;
		if (val2 == null)
		{
			val2 = new PlaneProjection();
			((UIElement)HeaderTitle).Projection = (Projection)(object)val2;
		}
		val2.RotationX = -90.0;
		((UIElement)Picker).Opacity = 1.0;
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
		{
			IsOpen = true;
		});
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		((PhoneApplicationPage)this).OrientationChanged -= OnOrientationChanged;
	}

	private void SetupListItems(double degree)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)Picker).Items).Count; i++)
		{
			FrameworkElement val = (FrameworkElement)((ItemsControl)Picker).ItemContainerGenerator.ContainerFromIndex(i);
			if (val != null)
			{
				PlaneProjection val2 = (PlaneProjection)((UIElement)val).Projection;
				if (val2 == null)
				{
					val2 = (PlaneProjection)(object)(((UIElement)val).Projection = (Projection)new PlaneProjection());
				}
				val2.RotationX = degree;
			}
		}
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Page)this).OnNavigatedTo(e);
		if (((PhoneApplicationPage)this).State.ContainsKey("ListPickerPage_State_Value"))
		{
			((PhoneApplicationPage)this).State.Remove("ListPickerPage_State_Value");
			if (((Page)this).NavigationService.CanGoBack)
			{
				((Page)this).NavigationService.GoBack();
				return;
			}
		}
		if (HeaderText != null)
		{
			HeaderTitle.Text = HeaderText.ToUpper(CultureInfo.CurrentCulture);
		}
		((FrameworkElement)Picker).DataContext = Items;
		Picker.SelectionMode = SelectionMode;
		if (FullModeItemTemplate != null)
		{
			((ItemsControl)Picker).ItemTemplate = FullModeItemTemplate;
		}
		if ((int)SelectionMode == 0)
		{
			((PhoneApplicationPage)this).ApplicationBar.IsVisible = false;
			((Selector)Picker).SelectedItem = SelectedItem;
			return;
		}
		((PhoneApplicationPage)this).ApplicationBar.IsVisible = true;
		Picker.ItemContainerStyle = (Style)((FrameworkElement)this).Resources[(object)"ListBoxItemCheckedStyle"];
		foreach (object item in Items)
		{
			if (SelectedItems != null && SelectedItems.Contains(item))
			{
				Picker.SelectedItems.Add(item);
			}
		}
	}

	private void OnDoneButtonClick(object sender, EventArgs e)
	{
		SelectedItem = ((Selector)Picker).SelectedItem;
		SelectedItems = Picker.SelectedItems;
		ClosePickerPage();
	}

	private void OnCancelButtonClick(object sender, EventArgs e)
	{
		SelectedItem = null;
		SelectedItems = null;
		ClosePickerPage();
	}

	protected override void OnBackKeyPress(CancelEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		e.Cancel = true;
		SelectedItem = null;
		SelectedItems = null;
		ClosePickerPage();
	}

	private void ClosePickerPage()
	{
		IsOpen = false;
	}

	private void OnClosedStoryboardCompleted(object sender, EventArgs e)
	{
		((Page)this).NavigationService.GoBack();
	}

	protected override void OnNavigatedFrom(NavigationEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Page)this).OnNavigatedFrom(e);
		if (e.Uri.IsExternalNavigation())
		{
			((PhoneApplicationPage)this).State["ListPickerPage_State_Value"] = "ListPickerPage_State_Value";
		}
	}

	private void OnOrientationChanged(object sender, OrientationChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected I4, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Invalid comparison between Unknown and I4
		PageOrientation orientation = e.Orientation;
		RotateTransition rotateTransition = new RotateTransition();
		if (MainGrid != null)
		{
			PageOrientation val = orientation;
			switch (val - 1)
			{
			default:
				if ((int)val != 18)
				{
					if ((int)val == 34)
					{
						((FrameworkElement)HeaderTitle).Margin = new Thickness(20.0, 0.0, 0.0, 0.0);
						((FrameworkElement)Picker).Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
						rotateTransition.Mode = (((int)lastOrientation == 5) ? RotateTransitionMode.In90Counterclockwise : RotateTransitionMode.In180Clockwise);
					}
					break;
				}
				goto case 1;
			case 0:
			case 4:
				((FrameworkElement)HeaderTitle).Margin = new Thickness(20.0, 12.0, 12.0, 12.0);
				((FrameworkElement)Picker).Margin = new Thickness(8.0, 12.0, 0.0, 0.0);
				rotateTransition.Mode = (((int)lastOrientation == 18) ? RotateTransitionMode.In90Counterclockwise : RotateTransitionMode.In90Clockwise);
				break;
			case 1:
				((FrameworkElement)HeaderTitle).Margin = new Thickness(72.0, 0.0, 0.0, 0.0);
				((FrameworkElement)Picker).Margin = new Thickness(60.0, 0.0, 0.0, 0.0);
				rotateTransition.Mode = (((int)lastOrientation == 34) ? RotateTransitionMode.In180Counterclockwise : RotateTransitionMode.In90Clockwise);
				break;
			case 2:
			case 3:
				break;
			}
		}
		PhoneApplicationPage element = (PhoneApplicationPage)((ContentControl)(PhoneApplicationFrame)Application.Current.RootVisual).Content;
		ITransition transition = rotateTransition.GetTransition((UIElement)(object)element);
		transition.Completed += delegate
		{
			transition.Stop();
		};
		transition.Begin();
		lastOrientation = orientation;
	}

	private void UpdateVisualState(bool useTransitions)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (useTransitions)
		{
			if (!IsOpen)
			{
				SetupListItems(0.0);
			}
			Storyboard val = new Storyboard();
			Storyboard val2 = AnimationForElement((FrameworkElement)(object)HeaderTitle, 0);
			((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val2);
			IList<WeakReference> itemsInViewPort = ItemsControlExtensions.GetItemsInViewPort((ItemsControl)(object)Picker);
			for (int i = 0; i < itemsInViewPort.Count; i++)
			{
				FrameworkElement element = (FrameworkElement)itemsInViewPort[i].Target;
				Storyboard val3 = AnimationForElement(element, i + 1);
				((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val3);
			}
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)UpdateOutOfViewItems);
			if (!IsOpen)
			{
				((Timeline)val).Completed += OnClosedStoryboardCompleted;
			}
			val.Begin();
		}
		else if (!IsOpen)
		{
			OnClosedStoryboardCompleted(null, null);
		}
	}

	private Storyboard AnimationForElement(FrameworkElement element, int index)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		double num = 30.0;
		double value = (IsOpen ? 350 : 250);
		double value2 = (IsOpen ? (-45) : 0);
		double value3 = ((!IsOpen) ? 90 : 0);
		ExponentialEase val = new ExponentialEase();
		((EasingFunctionBase)val).EasingMode = (EasingMode)(!IsOpen);
		val.Exponent = 5.0;
		ExponentialEase easingFunction = val;
		DoubleAnimation val2 = new DoubleAnimation();
		((Timeline)val2).Duration = new Duration(TimeSpan.FromMilliseconds(value));
		val2.From = value2;
		val2.To = value3;
		val2.EasingFunction = (IEasingFunction)(object)easingFunction;
		DoubleAnimation val3 = val2;
		Storyboard.SetTarget((Timeline)(object)val3, (DependencyObject)(object)element);
		Storyboard.SetTargetProperty((Timeline)(object)val3, new PropertyPath("(UIElement.Projection).(PlaneProjection.RotationX)", new object[0]));
		Storyboard val4 = new Storyboard();
		((Timeline)val4).BeginTime = TimeSpan.FromMilliseconds(num * (double)index);
		((PresentationFrameworkCollection<Timeline>)(object)val4.Children).Add((Timeline)(object)val3);
		return val4;
	}

	private void UpdateOutOfViewItems()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		IList<WeakReference> itemsInViewPort = ItemsControlExtensions.GetItemsInViewPort((ItemsControl)(object)Picker);
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)Picker).Items).Count; i++)
		{
			FrameworkElement val = (FrameworkElement)((ItemsControl)Picker).ItemContainerGenerator.ContainerFromIndex(i);
			if (val == null)
			{
				continue;
			}
			bool flag = false;
			foreach (WeakReference item in itemsInViewPort)
			{
				if (item.Target == val)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				((UIElement)val).Opacity = (IsOpen ? 1 : 0);
				Projection projection = ((UIElement)val).Projection;
				PlaneProjection val2 = (PlaneProjection)(object)((projection is PlaneProjection) ? projection : null);
				if (val2 != null)
				{
					val2.RotationX = 0.0;
				}
			}
		}
	}

	private void OnPickerTapped(object sender, GestureEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)SelectionMode == 0)
		{
			SelectedItem = ((Selector)Picker).SelectedItem;
			ClosePickerPage();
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
			Application.LoadComponent((object)this, new Uri("/Microsoft.Phone.Controls.Toolkit;component/ListPicker/ListPickerPage.xaml", UriKind.Relative));
			MainGrid = (Grid)((FrameworkElement)this).FindName("MainGrid");
			HeaderTitle = (TextBlock)((FrameworkElement)this).FindName("HeaderTitle");
			Picker = (ListBox)((FrameworkElement)this).FindName("Picker");
		}
	}
}
