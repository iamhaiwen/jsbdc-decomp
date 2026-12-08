using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Shapes;

namespace Microsoft.Phone.Controls;

[TemplatePart(Name = "OutterCover", Type = typeof(Grid))]
[TemplateVisualState(Name = "Closed", GroupName = "SelectionEnabledStates")]
[TemplatePart(Name = "OutterHintPanel", Type = typeof(Rectangle))]
[TemplatePart(Name = "InnerHintPanel", Type = typeof(Rectangle))]
[TemplateVisualState(Name = "Opened", GroupName = "SelectionEnabledStates")]
[TemplatePart(Name = "InfoPresenter", Type = typeof(ContentControl))]
[TemplateVisualState(Name = "Exposed", GroupName = "SelectionEnabledStates")]
public class MultiselectItem : ContentControl
{
	private const string SelectionEnabledStates = "SelectionEnabledStates";

	private const string Closed = "Closed";

	private const string Exposed = "Exposed";

	private const string Opened = "Opened";

	private const string SelectBox = "SelectBox";

	private const string OutterHintPanel = "OutterHintPanel";

	private const string InnerHintPanel = "InnerHintPanel";

	private const string OutterCover = "OutterCover";

	private const string InfoPresenter = "InfoPresenter";

	private const double _deltaLimitX = 0.0;

	private const double _deltaLimitY = 0.4;

	private Rectangle _outterHintPanel;

	private Rectangle _innerHintPanel;

	private Grid _outterCover;

	private ContentControl _infoPresenter;

	private MultiselectList _parent;

	private double _manipulationDeltaX;

	private double _manipulationDeltaY;

	internal bool _isBeingVirtualized;

	internal bool _canTriggerSelectionChanged = true;

	private RoutedEventHandler m_Selected;

	private RoutedEventHandler m_Unselected;

	public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(MultiselectItem), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsSelectedPropertyChanged)));

	internal static readonly DependencyProperty StateProperty = DependencyProperty.Register("State", typeof(SelectionEnabledState), typeof(MultiselectItem), new PropertyMetadata((object)SelectionEnabledState.Closed, (PropertyChangedCallback)null));

	public static readonly DependencyProperty HintPanelHeightProperty = DependencyProperty.Register("HintPanelHeight", typeof(double), typeof(MultiselectItem), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)null));

	public static readonly DependencyProperty ContentInfoProperty = DependencyProperty.Register("ContentInfo", typeof(object), typeof(MultiselectItem), new PropertyMetadata((object)null, new PropertyChangedCallback(OnContentInfoPropertyChanged)));

	public static readonly DependencyProperty ContentInfoTemplateProperty = DependencyProperty.Register("ContentInfoTemplate", typeof(DataTemplate), typeof(MultiselectItem), new PropertyMetadata((object)null, new PropertyChangedCallback(OnContentInfoTemplatePropertyChanged)));

	public bool IsSelected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsSelectedProperty, (object)value);
		}
	}

	internal SelectionEnabledState State
	{
		get
		{
			return (SelectionEnabledState)((DependencyObject)this).GetValue(StateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StateProperty, (object)value);
		}
	}

	public double HintPanelHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(HintPanelHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HintPanelHeightProperty, (object)value);
		}
	}

	public object ContentInfo
	{
		get
		{
			return ((DependencyObject)this).GetValue(ContentInfoProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ContentInfoProperty, value);
		}
	}

	public DataTemplate ContentInfoTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ContentInfoTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ContentInfoTemplateProperty, (object)value);
		}
	}

	public event RoutedEventHandler Selected
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Selected;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Selected, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Selected;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Selected, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedEventHandler Unselected
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Unselected;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Unselected, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Unselected;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Unselected, value2, val2);
			}
			while (val != val2);
		}
	}

	private static void OnIsSelectedPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		MultiselectItem multiselectItem = (MultiselectItem)(object)obj;
		RoutedEventArgs e2 = new RoutedEventArgs();
		bool flag = (bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		if (flag)
		{
			multiselectItem.OnSelected(e2);
		}
		else
		{
			multiselectItem.OnUnselected(e2);
		}
		if (multiselectItem._parent == null || multiselectItem._isBeingVirtualized)
		{
			return;
		}
		if (flag)
		{
			multiselectItem._parent.SelectedItems.Add(((ContentControl)multiselectItem).Content);
			if (multiselectItem._canTriggerSelectionChanged)
			{
				multiselectItem._parent.OnSelectionChanged(new object[0], new object[1] { ((ContentControl)multiselectItem).Content });
			}
		}
		else
		{
			multiselectItem._parent.SelectedItems.Remove(((ContentControl)multiselectItem).Content);
			if (multiselectItem._canTriggerSelectionChanged)
			{
				multiselectItem._parent.OnSelectionChanged(new object[1] { ((ContentControl)multiselectItem).Content }, new object[0]);
			}
		}
	}

	private static void OnHintPanelHeightPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		MultiselectItem multiselectItem = (MultiselectItem)(object)obj;
		if (multiselectItem._outterHintPanel != null)
		{
			if (double.IsNaN((double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue))
			{
				((FrameworkElement)multiselectItem._outterHintPanel).VerticalAlignment = (VerticalAlignment)3;
			}
			else
			{
				((FrameworkElement)multiselectItem._outterHintPanel).VerticalAlignment = (VerticalAlignment)0;
			}
		}
		if (multiselectItem._innerHintPanel != null)
		{
			if (double.IsNaN(multiselectItem.HintPanelHeight))
			{
				((FrameworkElement)multiselectItem._innerHintPanel).VerticalAlignment = (VerticalAlignment)3;
			}
			else
			{
				((FrameworkElement)multiselectItem._innerHintPanel).VerticalAlignment = (VerticalAlignment)0;
			}
		}
	}

	private static void OnContentInfoPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		MultiselectItem multiselectItem = (MultiselectItem)(object)obj;
		multiselectItem.OnContentInfoChanged(((DependencyPropertyChangedEventArgs)(ref e)).OldValue, ((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private static void OnContentInfoTemplatePropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		MultiselectItem multiselectItem = (MultiselectItem)(object)obj;
		object oldValue = ((DependencyPropertyChangedEventArgs)(ref e)).OldValue;
		DataTemplate oldContentInfoTemplate = (DataTemplate)((oldValue is DataTemplate) ? oldValue : null);
		object newValue = ((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		DataTemplate newContentInfoTemplate = (DataTemplate)((newValue is DataTemplate) ? newValue : null);
		multiselectItem.OnContentInfoTemplateChanged(oldContentInfoTemplate, newContentInfoTemplate);
	}

	public override void OnApplyTemplate()
	{
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected O, but got Unknown
		_parent = ItemsControlExtensions.GetParentItemsControl<MultiselectList>((DependencyObject)(object)this);
		if (_innerHintPanel != null)
		{
			((UIElement)_innerHintPanel).ManipulationStarted -= HintPanel_ManipulationStarted;
			((UIElement)_innerHintPanel).ManipulationDelta -= HintPanel_ManipulationDelta;
			((UIElement)_innerHintPanel).ManipulationCompleted -= HintPanel_ManipulationCompleted;
		}
		if (_outterHintPanel != null)
		{
			((UIElement)_outterHintPanel).ManipulationStarted -= HintPanel_ManipulationStarted;
			((UIElement)_outterHintPanel).ManipulationDelta -= HintPanel_ManipulationDelta;
			((UIElement)_outterHintPanel).ManipulationCompleted -= HintPanel_ManipulationCompleted;
		}
		if (_outterCover != null)
		{
			((UIElement)_outterCover).Tap -= Cover_Tap;
		}
		ref Rectangle innerHintPanel = ref _innerHintPanel;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("InnerHintPanel");
		innerHintPanel = (Rectangle)(object)((templateChild is Rectangle) ? templateChild : null);
		ref Rectangle outterHintPanel = ref _outterHintPanel;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("OutterHintPanel");
		outterHintPanel = (Rectangle)(object)((templateChild2 is Rectangle) ? templateChild2 : null);
		ref Grid outterCover = ref _outterCover;
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("OutterCover");
		outterCover = (Grid)(object)((templateChild3 is Grid) ? templateChild3 : null);
		ref ContentControl infoPresenter = ref _infoPresenter;
		DependencyObject templateChild4 = ((Control)this).GetTemplateChild("InfoPresenter");
		infoPresenter = (ContentControl)(object)((templateChild4 is ContentControl) ? templateChild4 : null);
		((FrameworkElement)this).OnApplyTemplate();
		if (_innerHintPanel != null)
		{
			((UIElement)_innerHintPanel).ManipulationStarted += HintPanel_ManipulationStarted;
			((UIElement)_innerHintPanel).ManipulationDelta += HintPanel_ManipulationDelta;
			((UIElement)_innerHintPanel).ManipulationCompleted += HintPanel_ManipulationCompleted;
		}
		if (_outterHintPanel != null)
		{
			((UIElement)_outterHintPanel).ManipulationStarted += HintPanel_ManipulationStarted;
			((UIElement)_outterHintPanel).ManipulationDelta += HintPanel_ManipulationDelta;
			((UIElement)_outterHintPanel).ManipulationCompleted += HintPanel_ManipulationCompleted;
		}
		if (_outterCover != null)
		{
			((UIElement)_outterCover).Tap += Cover_Tap;
		}
		if (ContentInfo == null && _parent != null && _parent.ItemInfoTemplate != null)
		{
			_infoPresenter.ContentTemplate = _parent.ItemInfoTemplate;
			Binding val = new Binding();
			((FrameworkElement)this).SetBinding(ContentInfoProperty, val);
		}
		if (_outterHintPanel != null)
		{
			if (double.IsNaN(HintPanelHeight))
			{
				((FrameworkElement)_outterHintPanel).VerticalAlignment = (VerticalAlignment)3;
			}
			else
			{
				((FrameworkElement)_outterHintPanel).VerticalAlignment = (VerticalAlignment)0;
			}
		}
		if (_innerHintPanel != null)
		{
			if (double.IsNaN(HintPanelHeight))
			{
				((FrameworkElement)_innerHintPanel).VerticalAlignment = (VerticalAlignment)3;
			}
			else
			{
				((FrameworkElement)_innerHintPanel).VerticalAlignment = (VerticalAlignment)0;
			}
		}
		UpdateVisualState(useTransitions: false);
	}

	public MultiselectItem()
	{
		((Control)this).DefaultStyleKey = typeof(MultiselectItem);
	}

	internal void UpdateVisualState(bool useTransitions)
	{
		VisualStateManager.GoToState((Control)(object)this, State switch
		{
			SelectionEnabledState.Closed => "Closed", 
			SelectionEnabledState.Exposed => "Exposed", 
			SelectionEnabledState.Opened => "Opened", 
			_ => "Closed", 
		}, useTransitions);
	}

	private void RaiseEvent(RoutedEventHandler handler, RoutedEventArgs args)
	{
		if (handler != null)
		{
			handler.Invoke((object)this, args);
		}
	}

	protected virtual void OnSelected(RoutedEventArgs e)
	{
		if (_parent == null)
		{
			State = SelectionEnabledState.Opened;
			UpdateVisualState(useTransitions: true);
		}
		RaiseEvent(this.Selected, e);
	}

	protected virtual void OnUnselected(RoutedEventArgs e)
	{
		if (_parent == null)
		{
			State = SelectionEnabledState.Closed;
			UpdateVisualState(useTransitions: true);
		}
		RaiseEvent(this.Unselected, e);
	}

	protected virtual void OnContentInfoChanged(object oldContentInfo, object newContentInfo)
	{
	}

	protected virtual void OnContentInfoTemplateChanged(DataTemplate oldContentInfoTemplate, DataTemplate newContentInfoTemplate)
	{
	}

	private void HintPanel_ManipulationStarted(object sender, ManipulationStartedEventArgs e)
	{
		State = SelectionEnabledState.Exposed;
		UpdateVisualState(useTransitions: true);
	}

	private void HintPanel_ManipulationDelta(object sender, ManipulationDeltaEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Point translation = e.DeltaManipulation.Translation;
		_manipulationDeltaX = ((Point)(ref translation)).X;
		Point translation2 = e.DeltaManipulation.Translation;
		_manipulationDeltaY = ((Point)(ref translation2)).Y;
		if (_manipulationDeltaX < 0.0)
		{
			_manipulationDeltaX *= -1.0;
		}
		if (_manipulationDeltaY < 0.0)
		{
			_manipulationDeltaY *= -1.0;
		}
		if (_manipulationDeltaX > 0.0 || _manipulationDeltaY >= 0.4)
		{
			State = SelectionEnabledState.Closed;
			UpdateVisualState(useTransitions: true);
		}
	}

	private void HintPanel_ManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
	{
		if (_manipulationDeltaX == 0.0 && _manipulationDeltaY < 0.4)
		{
			IsSelected = true;
		}
		_manipulationDeltaX = 0.0;
		_manipulationDeltaY = 0.0;
	}

	private void Cover_Tap(object sender, GestureEventArgs e)
	{
		IsSelected = !IsSelected;
	}
}
