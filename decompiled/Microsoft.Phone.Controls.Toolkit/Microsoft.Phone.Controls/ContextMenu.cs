using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Phone.Controls.Primitives;
using Microsoft.Phone.Shell;

namespace Microsoft.Phone.Controls;

[TemplateVisualState(GroupName = "VisibilityStates", Name = "OpenLandscape")]
[TemplateVisualState(GroupName = "VisibilityStates", Name = "OpenReversed")]
[TemplateVisualState(GroupName = "VisibilityStates", Name = "Closed")]
[TemplateVisualState(GroupName = "VisibilityStates", Name = "OpenLandscapeReversed")]
[TemplateVisualState(GroupName = "VisibilityStates", Name = "Open")]
public class ContextMenu : MenuBase
{
	private const double LandscapeWidth = 480.0;

	private const double SystemTrayLandscapeWidth = 72.0;

	private const double ApplicationBarLandscapeWidth = 72.0;

	private const double TotalBorderWidth = 8.0;

	private const string VisibilityGroupName = "VisibilityStates";

	private const string OpenVisibilityStateName = "Open";

	private const string OpenReversedVisibilityStateName = "OpenReversed";

	private const string ClosedVisibilityStateName = "Closed";

	private const string OpenLandscapeVisibilityStateName = "OpenLandscape";

	private const string OpenLandscapeReversedVisibilityStateName = "OpenLandscapeReversed";

	private StackPanel _outerPanel;

	private Grid _innerGrid;

	private PhoneApplicationPage _page;

	private readonly List<ApplicationBarIconButton> _applicationBarIconButtons = new List<ApplicationBarIconButton>();

	private Storyboard _backgroundResizeStoryboard;

	private List<Storyboard> _openingStoryboard;

	private bool _openingStoryboardPlaying;

	private DateTime _openingStoryboardReleaseThreshold;

	private PhoneApplicationFrame _rootVisual;

	private Point _mousePosition;

	private DependencyObject _owner;

	private Popup _popup;

	private Panel _overlay;

	private Point _popupAlignmentPoint;

	private bool _settingIsOpen;

	private bool _reversed;

	public static readonly DependencyProperty IsZoomEnabledProperty = DependencyProperty.Register("IsZoomEnabled", typeof(bool), typeof(ContextMenu), new PropertyMetadata((object)true));

	public static readonly DependencyProperty IsFadeEnabledProperty = DependencyProperty.Register("IsFadeEnabled", typeof(bool), typeof(ContextMenu), new PropertyMetadata((object)true));

	public static readonly DependencyProperty VerticalOffsetProperty = DependencyProperty.Register("VerticalOffset", typeof(double), typeof(ContextMenu), new PropertyMetadata((object)0.0, new PropertyChangedCallback(OnVerticalOffsetChanged)));

	public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register("IsOpen", typeof(bool), typeof(ContextMenu), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsOpenChanged)));

	public static readonly DependencyProperty RegionOfInterestProperty = DependencyProperty.Register("RegionOfInterest", typeof(Rect?), typeof(ContextMenu), (PropertyMetadata)null);

	private RoutedEventHandler m_Opened;

	private RoutedEventHandler m_Closed;

	private static readonly DependencyProperty ApplicationBarMirrorProperty = DependencyProperty.Register("ApplicationBarMirror", typeof(IApplicationBar), typeof(ContextMenu), new PropertyMetadata(new PropertyChangedCallback(OnApplicationBarMirrorChanged)));

	public DependencyObject Owner
	{
		get
		{
			return _owner;
		}
		internal set
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected O, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected O, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected O, but got Unknown
			if (_owner != null)
			{
				DependencyObject owner = _owner;
				FrameworkElement val = (FrameworkElement)(object)((owner is FrameworkElement) ? owner : null);
				if (val != null)
				{
					((UIElement)val).Hold -= OnOwnerHold;
					val.Loaded -= new RoutedEventHandler(OnOwnerLoaded);
					val.Unloaded -= new RoutedEventHandler(OnOwnerUnloaded);
					OnOwnerUnloaded(null, null);
				}
			}
			_owner = value;
			if (_owner == null)
			{
				return;
			}
			DependencyObject owner2 = _owner;
			FrameworkElement val2 = (FrameworkElement)(object)((owner2 is FrameworkElement) ? owner2 : null);
			if (val2 == null)
			{
				return;
			}
			((UIElement)val2).Hold += OnOwnerHold;
			val2.Loaded += new RoutedEventHandler(OnOwnerLoaded);
			val2.Unloaded += new RoutedEventHandler(OnOwnerUnloaded);
			DependencyObject val3 = (DependencyObject)(object)val2;
			while (val3 != null)
			{
				val3 = VisualTreeHelper.GetParent(val3);
				if (val3 != null && (object)val3 == _rootVisual)
				{
					OnOwnerLoaded(null, null);
					break;
				}
			}
		}
	}

	public bool IsZoomEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsZoomEnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsZoomEnabledProperty, (object)value);
		}
	}

	public bool IsFadeEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsFadeEnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsFadeEnabledProperty, (object)value);
		}
	}

	[TypeConverter(typeof(LengthConverter))]
	public double VerticalOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(VerticalOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalOffsetProperty, (object)value);
		}
	}

	public bool IsOpen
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

	public Rect? RegionOfInterest
	{
		get
		{
			return (Rect?)((DependencyObject)this).GetValue(RegionOfInterestProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RegionOfInterestProperty, (object)value);
		}
	}

	public event RoutedEventHandler Opened
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Opened;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Opened, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Opened;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Opened, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedEventHandler Closed
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Closed;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Closed, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Closed;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Closed, value2, val2);
			}
			while (val != val2);
		}
	}

	private static void OnVerticalOffsetChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((ContextMenu)(object)o).UpdateContextMenuPlacement();
	}

	private static void OnIsOpenChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((ContextMenu)(object)o).OnIsOpenChanged((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnIsOpenChanged(bool newValue)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (!_settingIsOpen)
		{
			if (newValue)
			{
				OpenPopup(_mousePosition);
			}
			else
			{
				ClosePopup();
			}
		}
	}

	protected virtual void OnOpened(RoutedEventArgs e)
	{
		UpdateContextMenuPlacement();
		SetRenderTransform();
		UpdateVisualStates(useTransitions: true);
		RoutedEventHandler opened = this.Opened;
		if (opened != null)
		{
			opened.Invoke((object)this, e);
		}
	}

	private void SetRenderTransform()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		if (DesignerProperties.IsInDesignTool || _rootVisual.Orientation.IsPortrait())
		{
			double num = 0.5;
			num = ((Point)(ref _popupAlignmentPoint)).X / ((FrameworkElement)this).Width;
			if (_outerPanel != null)
			{
				((UIElement)_outerPanel).RenderTransformOrigin = new Point(num, 0.0);
			}
			if (_innerGrid != null)
			{
				double num2 = (_reversed ? 1 : 0);
				((UIElement)_innerGrid).RenderTransformOrigin = new Point(0.0, num2);
			}
		}
		else
		{
			if (_outerPanel != null)
			{
				((UIElement)_outerPanel).RenderTransformOrigin = new Point(0.0, 0.5);
			}
			if (_innerGrid != null)
			{
				double num3 = (_reversed ? 1 : 0);
				((UIElement)_innerGrid).RenderTransformOrigin = new Point(num3, 0.0);
			}
		}
	}

	protected virtual void OnClosed(RoutedEventArgs e)
	{
		UpdateVisualStates(useTransitions: true);
		RoutedEventHandler closed = this.Closed;
		if (closed != null)
		{
			closed.Invoke((object)this, e);
		}
	}

	public ContextMenu()
	{
		((Control)this).DefaultStyleKey = typeof(ContextMenu);
		_openingStoryboard = new List<Storyboard>();
		((FrameworkElement)this).LayoutUpdated += OnLayoutUpdated;
	}

	public override void OnApplyTemplate()
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		if (_openingStoryboard != null)
		{
			foreach (Storyboard item in _openingStoryboard)
			{
				((Timeline)item).Completed -= OnStoryboardCompleted;
			}
			_openingStoryboard.Clear();
		}
		_openingStoryboardPlaying = false;
		((FrameworkElement)this).OnApplyTemplate();
		SetDefaultStyle();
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
					if (("Open" == val3.Name || "OpenLandscape" == val3.Name || "OpenReversed" == val3.Name || "OpenLandscapeReversed" == val3.Name) && val3.Storyboard != null)
					{
						_openingStoryboard.Add(val3.Storyboard);
						((Timeline)val3.Storyboard).Completed += OnStoryboardCompleted;
					}
				}
			}
		}
		ref StackPanel outerPanel = ref _outerPanel;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("OuterPanel");
		outerPanel = (StackPanel)(object)((templateChild is StackPanel) ? templateChild : null);
		ref Grid innerGrid = ref _innerGrid;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("InnerGrid");
		innerGrid = (Grid)(object)((templateChild2 is Grid) ? templateChild2 : null);
		bool flag = DesignerProperties.IsInDesignTool || _rootVisual.Orientation.IsPortrait();
		SetRenderTransform();
		if (IsOpen)
		{
			if (_innerGrid != null)
			{
				((FrameworkElement)_innerGrid).MinHeight = (flag ? 0.0 : ((FrameworkElement)_rootVisual).ActualWidth);
			}
			UpdateVisualStates(useTransitions: true);
		}
	}

	private void SetDefaultStyle()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		SolidColorBrush val;
		SolidColorBrush val2;
		if (DesignerProperties.IsInDesignTool || ((FrameworkElement)this).Resources.IsDarkThemeActive())
		{
			val = new SolidColorBrush(Colors.White);
			val2 = new SolidColorBrush(Colors.Black);
		}
		else
		{
			val = new SolidColorBrush(Colors.Black);
			val2 = new SolidColorBrush(Colors.White);
		}
		Style val3 = new Style(typeof(ContextMenu));
		Setter val4 = new Setter(Control.BackgroundProperty, (object)val);
		Setter val5 = new Setter(Control.BorderBrushProperty, (object)val2);
		if (((FrameworkElement)this).Style == null)
		{
			((PresentationFrameworkCollection<SetterBase>)(object)val3.Setters).Add((SetterBase)(object)val4);
			((PresentationFrameworkCollection<SetterBase>)(object)val3.Setters).Add((SetterBase)(object)val5);
		}
		else
		{
			bool flag = false;
			bool flag2 = false;
			foreach (Setter item in (PresentationFrameworkCollection<SetterBase>)(object)((FrameworkElement)this).Style.Setters)
			{
				Setter val6 = item;
				if (val6.Property == Control.BackgroundProperty)
				{
					flag = true;
				}
				else if (val6.Property == Control.BorderBrushProperty)
				{
					flag2 = true;
				}
				((PresentationFrameworkCollection<SetterBase>)(object)val3.Setters).Add((SetterBase)new Setter(val6.Property, val6.Value));
			}
			if (!flag)
			{
				((PresentationFrameworkCollection<SetterBase>)(object)val3.Setters).Add((SetterBase)(object)val4);
			}
			if (!flag2)
			{
				((PresentationFrameworkCollection<SetterBase>)(object)val3.Setters).Add((SetterBase)(object)val5);
			}
		}
		((FrameworkElement)this).Style = val3;
	}

	private void OnStoryboardCompleted(object sender, EventArgs e)
	{
		_openingStoryboardPlaying = false;
	}

	private void UpdateVisualStates(bool useTransitions)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		string text;
		if (IsOpen)
		{
			if (_openingStoryboard != null)
			{
				_openingStoryboardPlaying = true;
				_openingStoryboardReleaseThreshold = DateTime.UtcNow.AddSeconds(0.3);
			}
			if (_rootVisual != null && _rootVisual.Orientation.IsPortrait())
			{
				if (_outerPanel != null)
				{
					_outerPanel.Orientation = (Orientation)0;
				}
				text = (_reversed ? "OpenReversed" : "Open");
			}
			else
			{
				if (_outerPanel != null)
				{
					_outerPanel.Orientation = (Orientation)1;
				}
				text = (_reversed ? "OpenLandscapeReversed" : "OpenLandscape");
			}
			if (_backgroundResizeStoryboard != null)
			{
				_backgroundResizeStoryboard.Begin();
			}
		}
		else
		{
			text = "Closed";
		}
		VisualStateManager.GoToState((Control)(object)this, text, useTransitions);
	}

	private bool PositionIsOnScreenRight(double position)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between I4 and Unknown
		if (18 != (int)_rootVisual.Orientation)
		{
			return position < ((FrameworkElement)_rootVisual).ActualHeight / 2.0;
		}
		return position > ((FrameworkElement)_rootVisual).ActualHeight / 2.0;
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		e.Handled = true;
		((Control)this).OnMouseLeftButtonDown(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		Key key = e.Key;
		if ((int)key != 8)
		{
			switch (key - 15)
			{
			case 0:
				FocusNextItem(down: false);
				e.Handled = true;
				break;
			case 2:
				FocusNextItem(down: true);
				e.Handled = true;
				break;
			}
		}
		else
		{
			ClosePopup();
			e.Handled = true;
		}
		((Control)this).OnKeyDown(e);
	}

	private void OnLayoutUpdated(object sender, EventArgs e)
	{
		if (Application.Current.RootVisual != null)
		{
			InitializeRootVisual();
			((FrameworkElement)this).LayoutUpdated -= OnLayoutUpdated;
		}
	}

	private void OnRootVisualMouseMove(object sender, MouseEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_mousePosition = e.GetPosition((UIElement)null);
	}

	private void OnRootVisualManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
	{
		if (_openingStoryboardPlaying && DateTime.UtcNow <= _openingStoryboardReleaseThreshold)
		{
			IsOpen = false;
		}
	}

	private void OnOwnerHold(object sender, GestureEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsOpen)
		{
			OpenPopup(e.GetPosition((UIElement)null));
			e.Handled = true;
		}
	}

	private static void OnApplicationBarMirrorChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0023: Expected O, but got Unknown
		((ContextMenu)(object)o).OnApplicationBarMirrorChanged((IApplicationBar)((DependencyPropertyChangedEventArgs)(ref e)).OldValue, (IApplicationBar)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnApplicationBarMirrorChanged(IApplicationBar oldValue, IApplicationBar newValue)
	{
		if (oldValue != null)
		{
			oldValue.StateChanged -= OnEventThatClosesContextMenu;
		}
		if (newValue != null)
		{
			newValue.StateChanged += OnEventThatClosesContextMenu;
		}
	}

	private void OnEventThatClosesContextMenu(object sender, EventArgs e)
	{
		IsOpen = false;
	}

	private void OnOwnerLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		if (_page != null)
		{
			return;
		}
		InitializeRootVisual();
		if (_rootVisual != null)
		{
			ref PhoneApplicationPage page = ref _page;
			object content = ((ContentControl)_rootVisual).Content;
			page = (PhoneApplicationPage)((content is PhoneApplicationPage) ? content : null);
			if (_page != null)
			{
				_page.BackKeyPress += OnPageBackKeyPress;
				DependencyProperty applicationBarMirrorProperty = ApplicationBarMirrorProperty;
				Binding val = new Binding();
				val.Source = _page;
				val.Path = new PropertyPath("ApplicationBar", new object[0]);
				((FrameworkElement)this).SetBinding(applicationBarMirrorProperty, val);
			}
		}
	}

	private void OnOwnerUnloaded(object sender, RoutedEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (_rootVisual != null)
		{
			((UIElement)_rootVisual).MouseMove -= new MouseEventHandler(OnRootVisualMouseMove);
			((UIElement)_rootVisual).ManipulationCompleted -= OnRootVisualManipulationCompleted;
			_rootVisual.OrientationChanged -= OnEventThatClosesContextMenu;
		}
		if (_page != null)
		{
			_page.BackKeyPress -= OnPageBackKeyPress;
			((DependencyObject)this).ClearValue(ApplicationBarMirrorProperty);
			_page = null;
		}
	}

	private void OnPageBackKeyPress(object sender, CancelEventArgs e)
	{
		if (IsOpen)
		{
			IsOpen = false;
			e.Cancel = true;
		}
	}

	private static GeneralTransform SafeTransformToVisual(UIElement element, UIElement visual)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return element.TransformToVisual(visual);
		}
		catch (ArgumentException)
		{
			return (GeneralTransform)new TranslateTransform();
		}
	}

	private void InitializeRootVisual()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (_rootVisual == null)
		{
			ref PhoneApplicationFrame rootVisual = ref _rootVisual;
			UIElement rootVisual2 = Application.Current.RootVisual;
			rootVisual = (PhoneApplicationFrame)(object)((rootVisual2 is PhoneApplicationFrame) ? rootVisual2 : null);
			if (_rootVisual != null)
			{
				((UIElement)_rootVisual).MouseMove -= new MouseEventHandler(OnRootVisualMouseMove);
				((UIElement)_rootVisual).MouseMove += new MouseEventHandler(OnRootVisualMouseMove);
				((UIElement)_rootVisual).ManipulationCompleted -= OnRootVisualManipulationCompleted;
				((UIElement)_rootVisual).ManipulationCompleted += OnRootVisualManipulationCompleted;
				_rootVisual.OrientationChanged -= OnEventThatClosesContextMenu;
				_rootVisual.OrientationChanged += OnEventThatClosesContextMenu;
			}
		}
	}

	private void FocusNextItem(bool down)
	{
		int count = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count;
		int num = (down ? (-1) : count);
		if (FocusManager.GetFocusedElement() is MenuItem menuItem && this == menuItem.ParentMenuBase)
		{
			num = ((ItemsControl)this).ItemContainerGenerator.IndexFromContainer((DependencyObject)(object)menuItem);
		}
		int num2 = num;
		do
		{
			num2 = (num2 + count + (down ? 1 : (-1))) % count;
		}
		while ((!(((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(num2) is MenuItem menuItem2) || !((Control)menuItem2).IsEnabled || !((Control)menuItem2).Focus()) && num2 != num);
	}

	internal void ChildMenuItemClicked()
	{
		ClosePopup();
	}

	private void OnContextMenuOrRootVisualSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateContextMenuPlacement();
	}

	private void OnOverlayMouseButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		List<UIElement> list = VisualTreeHelper.FindElementsInHostCoordinates(((MouseEventArgs)e).GetPosition((UIElement)null), (UIElement)(object)_rootVisual) as List<UIElement>;
		if (!list.Contains((UIElement)(object)this))
		{
			ClosePopup();
		}
		e.Handled = true;
	}

	private void UpdateContextMenuPlacement()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		if (_rootVisual == null || _overlay == null)
		{
			return;
		}
		Point popupAlignmentPoint = default(Point);
		((Point)(ref popupAlignmentPoint))._002Ector(((Point)(ref _popupAlignmentPoint)).X, ((Point)(ref _popupAlignmentPoint)).Y);
		bool flag = _rootVisual.Orientation.IsPortrait();
		double num = (flag ? ((FrameworkElement)_rootVisual).ActualWidth : ((FrameworkElement)_rootVisual).ActualHeight);
		double num2 = (flag ? ((FrameworkElement)_rootVisual).ActualHeight : ((FrameworkElement)_rootVisual).ActualWidth);
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(0.0, 0.0, num, num2);
		if (_page != null)
		{
			val = SafeTransformToVisual((UIElement)(object)_page, (UIElement)(object)_rootVisual).TransformBounds(new Rect(0.0, 0.0, ((FrameworkElement)_page).ActualWidth, ((FrameworkElement)_page).ActualHeight));
		}
		if (flag && _rootVisual != null)
		{
			double y;
			double num3;
			if (RegionOfInterest.HasValue)
			{
				Rect value = RegionOfInterest.Value;
				y = ((Rect)(ref value)).Y;
				Rect value2 = RegionOfInterest.Value;
				num3 = ((Rect)(ref value2)).Height;
			}
			else if (Owner is FrameworkElement)
			{
				FrameworkElement val2 = (FrameworkElement)Owner;
				GeneralTransform val3 = ((UIElement)val2).TransformToVisual((UIElement)(object)_rootVisual);
				Point val4 = val3.Transform(new Point(0.0, 0.0));
				y = ((Point)(ref val4)).Y;
				num3 = val2.ActualHeight;
			}
			else
			{
				y = ((Point)(ref _popupAlignmentPoint)).Y;
				num3 = 0.0;
			}
			((Point)(ref popupAlignmentPoint)).Y = y + num3;
			_reversed = false;
			if (((Point)(ref popupAlignmentPoint)).Y > ((Rect)(ref val)).Bottom - ((FrameworkElement)this).ActualHeight)
			{
				((Point)(ref popupAlignmentPoint)).Y = y - ((FrameworkElement)this).ActualHeight;
				_reversed = true;
				if (((Point)(ref popupAlignmentPoint)).Y < ((Rect)(ref val)).Top)
				{
					popupAlignmentPoint = _popupAlignmentPoint;
					_reversed = false;
					if (((Point)(ref popupAlignmentPoint)).Y > ((Rect)(ref val)).Bottom - ((FrameworkElement)this).ActualHeight)
					{
						_reversed = true;
						if (((Point)(ref popupAlignmentPoint)).Y < ((Rect)(ref val)).Top)
						{
							((Point)(ref popupAlignmentPoint)).Y = ((Rect)(ref val)).Bottom - ((FrameworkElement)this).ActualHeight;
							_reversed = true;
						}
					}
				}
			}
		}
		double x = ((Point)(ref popupAlignmentPoint)).X;
		double y2 = ((Point)(ref popupAlignmentPoint)).Y;
		y2 += VerticalOffset;
		if (flag)
		{
			x = ((Rect)(ref val)).Left;
			((FrameworkElement)this).Width = ((Rect)(ref val)).Width;
			if (_innerGrid != null)
			{
				((FrameworkElement)_innerGrid).Width = ((FrameworkElement)this).Width;
			}
		}
		else
		{
			if (PositionIsOnScreenRight(y2))
			{
				((FrameworkElement)this).Width = (SystemTray.IsVisible ? 408.0 : 480.0);
				x = (SystemTray.IsVisible ? 72.0 : 0.0);
				_reversed = true;
			}
			else
			{
				((FrameworkElement)this).Width = ((_page.ApplicationBar != null && _page.ApplicationBar.IsVisible) ? 408.0 : 480.0);
				x = ((Rect)(ref val)).Width - ((FrameworkElement)this).Width + (SystemTray.IsVisible ? 72.0 : 0.0);
				_reversed = false;
			}
			if (_innerGrid != null)
			{
				((FrameworkElement)_innerGrid).Width = ((FrameworkElement)this).Width - 8.0;
			}
			y2 = 0.0;
		}
		x = Math.Max(x, 0.0);
		Canvas.SetLeft((UIElement)(object)this, x);
		Canvas.SetTop((UIElement)(object)this, y2);
		((FrameworkElement)_overlay).Width = num;
		((FrameworkElement)_overlay).Height = num2;
	}

	private void OpenPopup(Point position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Expected O, but got Unknown
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Invalid comparison between Unknown and I4
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Expected O, but got Unknown
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Expected O, but got Unknown
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Expected O, but got Unknown
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Expected O, but got Unknown
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Invalid comparison between Unknown and I4
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Expected O, but got Unknown
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Expected O, but got Unknown
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Expected O, but got Unknown
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected O, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected O, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected O, but got Unknown
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Expected O, but got Unknown
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Expected O, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Expected O, but got Unknown
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Expected O, but got Unknown
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Expected O, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected O, but got Unknown
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Expected O, but got Unknown
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Expected O, but got Unknown
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected O, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected O, but got Unknown
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Expected O, but got Unknown
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Expected O, but got Unknown
		_popupAlignmentPoint = position;
		InitializeRootVisual();
		bool flag = _rootVisual.Orientation.IsPortrait();
		if (flag)
		{
			if (_innerGrid != null)
			{
				((FrameworkElement)_innerGrid).MinHeight = 0.0;
			}
		}
		else if (_innerGrid != null)
		{
			((FrameworkElement)_innerGrid).MinHeight = ((FrameworkElement)_rootVisual).ActualWidth;
		}
		Canvas val = new Canvas();
		((Panel)val).Background = (Brush)new SolidColorBrush(Colors.Transparent);
		_overlay = (Panel)(object)val;
		((UIElement)_overlay).MouseLeftButtonUp += new MouseButtonEventHandler(OnOverlayMouseButtonUp);
		if (IsZoomEnabled && _rootVisual != null)
		{
			double num = (flag ? ((FrameworkElement)_rootVisual).ActualWidth : ((FrameworkElement)_rootVisual).ActualHeight);
			double num2 = (flag ? ((FrameworkElement)_rootVisual).ActualHeight : ((FrameworkElement)_rootVisual).ActualWidth);
			Rectangle val2 = new Rectangle();
			((FrameworkElement)val2).Width = num;
			((FrameworkElement)val2).Height = num2;
			((Shape)val2).Fill = (Brush)Application.Current.Resources[(object)"PhoneBackgroundBrush"];
			((UIElement)val2).CacheMode = (CacheMode)new BitmapCache();
			UIElement val3 = (UIElement)(object)val2;
			((PresentationFrameworkCollection<UIElement>)(object)_overlay.Children).Insert(0, val3);
			DependencyObject owner = _owner;
			FrameworkElement val4 = (FrameworkElement)(object)((owner is FrameworkElement) ? owner : null);
			if (val4 != null)
			{
				((UIElement)val4).Opacity = 0.0;
			}
			WriteableBitmap val5 = new WriteableBitmap((int)num, (int)num2);
			val5.Render((UIElement)(object)_rootVisual, (Transform)null);
			val5.Invalidate();
			ScaleTransform val6 = new ScaleTransform();
			val6.CenterX = num / 2.0;
			val6.CenterY = num2 / 2.0;
			Transform val7 = (Transform)(object)val6;
			Image val8 = new Image();
			val8.Source = (ImageSource)(object)val5;
			((UIElement)val8).RenderTransform = val7;
			((UIElement)val8).CacheMode = (CacheMode)new BitmapCache();
			UIElement val9 = (UIElement)(object)val8;
			((PresentationFrameworkCollection<UIElement>)(object)_overlay.Children).Insert(1, val9);
			Rectangle val10 = new Rectangle();
			((FrameworkElement)val10).Width = num;
			((FrameworkElement)val10).Height = num2;
			((Shape)val10).Fill = (Brush)Application.Current.Resources[(object)"PhoneBackgroundBrush"];
			((UIElement)val10).Opacity = 0.0;
			((UIElement)val10).CacheMode = (CacheMode)new BitmapCache();
			UIElement val11 = (UIElement)(object)val10;
			((PresentationFrameworkCollection<UIElement>)(object)_overlay.Children).Insert(2, val11);
			if (val4 != null)
			{
				((UIElement)(FrameworkElement)Owner).Opacity = 1.0;
				Point val12 = SafeTransformToVisual((UIElement)(object)val4, (UIElement)(object)_rootVisual).Transform(default(Point));
				Rectangle val13 = new Rectangle();
				((FrameworkElement)val13).Width = val4.ActualWidth;
				((FrameworkElement)val13).Height = val4.ActualHeight;
				((Shape)val13).Fill = (Brush)new SolidColorBrush(Colors.Transparent);
				((UIElement)val13).CacheMode = (CacheMode)new BitmapCache();
				UIElement val14 = (UIElement)(object)val13;
				Canvas.SetLeft(val14, ((Point)(ref val12)).X);
				Canvas.SetTop(val14, ((Point)(ref val12)).Y);
				((PresentationFrameworkCollection<UIElement>)(object)_overlay.Children).Insert(3, val14);
				Image val15 = new Image();
				val15.Source = (ImageSource)new WriteableBitmap((UIElement)(object)val4, (Transform)null);
				UIElement val16 = (UIElement)(object)val15;
				Canvas.SetLeft(val16, ((Point)(ref val12)).X);
				Canvas.SetTop(val16, ((Point)(ref val12)).Y);
				((PresentationFrameworkCollection<UIElement>)(object)_overlay.Children).Insert(4, val16);
			}
			double value = 1.0;
			double value2 = 0.94;
			TimeSpan timeSpan = TimeSpan.FromSeconds(0.42);
			ExponentialEase val17 = new ExponentialEase();
			((EasingFunctionBase)val17).EasingMode = (EasingMode)2;
			IEasingFunction easingFunction = (IEasingFunction)(object)val17;
			_backgroundResizeStoryboard = new Storyboard();
			DoubleAnimation val18 = new DoubleAnimation();
			val18.From = value;
			val18.To = value2;
			((Timeline)val18).Duration = Duration.op_Implicit(timeSpan);
			val18.EasingFunction = easingFunction;
			DoubleAnimation val19 = val18;
			Storyboard.SetTarget((Timeline)(object)val19, (DependencyObject)(object)val7);
			Storyboard.SetTargetProperty((Timeline)(object)val19, new PropertyPath((object)ScaleTransform.ScaleXProperty));
			((PresentationFrameworkCollection<Timeline>)(object)_backgroundResizeStoryboard.Children).Add((Timeline)(object)val19);
			DoubleAnimation val20 = new DoubleAnimation();
			val20.From = value;
			val20.To = value2;
			((Timeline)val20).Duration = Duration.op_Implicit(timeSpan);
			val20.EasingFunction = easingFunction;
			DoubleAnimation val21 = val20;
			Storyboard.SetTarget((Timeline)(object)val21, (DependencyObject)(object)val7);
			Storyboard.SetTargetProperty((Timeline)(object)val21, new PropertyPath((object)ScaleTransform.ScaleYProperty));
			((PresentationFrameworkCollection<Timeline>)(object)_backgroundResizeStoryboard.Children).Add((Timeline)(object)val21);
			if (IsFadeEnabled)
			{
				DoubleAnimation val22 = new DoubleAnimation();
				val22.From = 0.0;
				val22.To = 0.3;
				((Timeline)val22).Duration = Duration.op_Implicit(timeSpan);
				val22.EasingFunction = easingFunction;
				DoubleAnimation val23 = val22;
				Storyboard.SetTarget((Timeline)(object)val23, (DependencyObject)(object)val11);
				Storyboard.SetTargetProperty((Timeline)(object)val23, new PropertyPath((object)UIElement.OpacityProperty));
				((PresentationFrameworkCollection<Timeline>)(object)_backgroundResizeStoryboard.Children).Add((Timeline)(object)val23);
			}
		}
		TransformGroup val24 = new TransformGroup();
		if (_rootVisual != null)
		{
			PageOrientation orientation = _rootVisual.Orientation;
			if ((int)orientation != 18)
			{
				if ((int)orientation == 34)
				{
					TransformCollection children = val24.Children;
					RotateTransform val25 = new RotateTransform();
					val25.Angle = -90.0;
					((PresentationFrameworkCollection<Transform>)(object)children).Add((Transform)(object)val25);
					TransformCollection children2 = val24.Children;
					TranslateTransform val26 = new TranslateTransform();
					val26.Y = ((FrameworkElement)_rootVisual).ActualHeight;
					((PresentationFrameworkCollection<Transform>)(object)children2).Add((Transform)(object)val26);
				}
			}
			else
			{
				TransformCollection children3 = val24.Children;
				RotateTransform val27 = new RotateTransform();
				val27.Angle = 90.0;
				((PresentationFrameworkCollection<Transform>)(object)children3).Add((Transform)(object)val27);
				TransformCollection children4 = val24.Children;
				TranslateTransform val28 = new TranslateTransform();
				val28.X = ((FrameworkElement)_rootVisual).ActualWidth;
				((PresentationFrameworkCollection<Transform>)(object)children4).Add((Transform)(object)val28);
			}
		}
		((UIElement)_overlay).RenderTransform = (Transform)(object)val24;
		if (_page != null && _page.ApplicationBar != null && _page.ApplicationBar.Buttons != null)
		{
			foreach (object button in _page.ApplicationBar.Buttons)
			{
				ApplicationBarIconButton val29 = (ApplicationBarIconButton)((button is ApplicationBarIconButton) ? button : null);
				if (val29 != null)
				{
					val29.Click += OnEventThatClosesContextMenu;
					_applicationBarIconButtons.Add(val29);
				}
			}
		}
		((PresentationFrameworkCollection<UIElement>)(object)_overlay.Children).Add((UIElement)(object)this);
		Popup val30 = new Popup();
		val30.Child = (UIElement)(object)_overlay;
		_popup = val30;
		_popup.Opened += delegate
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			OnOpened(new RoutedEventArgs());
		};
		((FrameworkElement)this).SizeChanged += new SizeChangedEventHandler(OnContextMenuOrRootVisualSizeChanged);
		if (_rootVisual != null)
		{
			((FrameworkElement)_rootVisual).SizeChanged += new SizeChangedEventHandler(OnContextMenuOrRootVisualSizeChanged);
		}
		UpdateContextMenuPlacement();
		if (((DependencyObject)this).ReadLocalValue(FrameworkElement.DataContextProperty) == DependencyProperty.UnsetValue)
		{
			DependencyObject source = (DependencyObject)(((object)Owner) ?? ((object)_rootVisual));
			DependencyProperty dataContextProperty = FrameworkElement.DataContextProperty;
			Binding val31 = new Binding("DataContext");
			val31.Source = source;
			((FrameworkElement)this).SetBinding(dataContextProperty, val31);
		}
		_popup.IsOpen = true;
		((Control)this).Focus();
		_settingIsOpen = true;
		IsOpen = true;
		_settingIsOpen = false;
	}

	private void ClosePopup()
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		if (_backgroundResizeStoryboard != null)
		{
			foreach (DoubleAnimation item in (PresentationFrameworkCollection<Timeline>)(object)_backgroundResizeStoryboard.Children)
			{
				DoubleAnimation val = item;
				double value = val.From.Value;
				val.From = val.To;
				val.To = value;
			}
			Popup popup = _popup;
			Panel overlay = _overlay;
			((Timeline)_backgroundResizeStoryboard).Completed += delegate
			{
				if (popup != null)
				{
					popup.IsOpen = false;
					popup.Child = null;
				}
				if (overlay != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)overlay.Children).Clear();
				}
			};
			_backgroundResizeStoryboard.Begin();
			_backgroundResizeStoryboard = null;
			_popup = null;
			_overlay = null;
		}
		else
		{
			if (_popup != null)
			{
				_popup.IsOpen = false;
				_popup.Child = null;
				_popup = null;
			}
			if (_overlay != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)_overlay.Children).Clear();
				_overlay = null;
			}
		}
		((FrameworkElement)this).SizeChanged -= new SizeChangedEventHandler(OnContextMenuOrRootVisualSizeChanged);
		if (_rootVisual != null)
		{
			((FrameworkElement)_rootVisual).SizeChanged -= new SizeChangedEventHandler(OnContextMenuOrRootVisualSizeChanged);
		}
		foreach (ApplicationBarIconButton applicationBarIconButton in _applicationBarIconButtons)
		{
			applicationBarIconButton.Click -= OnEventThatClosesContextMenu;
		}
		_applicationBarIconButtons.Clear();
		_settingIsOpen = true;
		IsOpen = false;
		_settingIsOpen = false;
		OnClosed(new RoutedEventArgs());
	}
}
