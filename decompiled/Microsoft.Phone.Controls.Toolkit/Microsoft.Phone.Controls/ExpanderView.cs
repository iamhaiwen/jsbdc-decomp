using System;
using System.Collections.Specialized;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Microsoft.Phone.Controls.Properties;

namespace Microsoft.Phone.Controls;

[TemplateVisualState(Name = "NonExpandable", GroupName = "ExpandabilityStates")]
[TemplatePart(Name = "CollapsedToExpandedKeyFrame", Type = typeof(EasingDoubleKeyFrame))]
[TemplatePart(Name = "ExpandedStateAnimation", Type = typeof(DoubleAnimation))]
[TemplatePart(Name = "Presenter", Type = typeof(ItemsPresenter))]
[TemplateVisualState(Name = "Collapsed", GroupName = "ExpansionStates")]
[TemplateVisualState(Name = "Expanded", GroupName = "ExpansionStates")]
[TemplatePart(Name = "ExpandedToCollapsedKeyFrame", Type = typeof(EasingDoubleKeyFrame))]
[TemplateVisualState(Name = "Expandable", GroupName = "ExpandabilityStates")]
[TemplatePart(Name = "ExpanderPanel", Type = typeof(Grid))]
public class ExpanderView : HeaderedItemsControl
{
	public const string ExpansionStates = "ExpansionStates";

	public const string ExpandabilityStates = "ExpandabilityStates";

	public const string CollapsedState = "Collapsed";

	public const string ExpandedState = "Expanded";

	public const string ExpandableState = "Expandable";

	public const string NonExpandableState = "NonExpandable";

	private const string Presenter = "Presenter";

	private const string ExpanderPanel = "ExpanderPanel";

	private const string ExpandedStateAnimation = "ExpandedStateAnimation";

	private const string CollapsedToExpandedKeyFrame = "CollapsedToExpandedKeyFrame";

	private const string ExpandedToCollapsedKeyFrame = "ExpandedToCollapsedKeyFrame";

	private const int KeyTimeStep = 35;

	private const int InitialKeyTime = 225;

	private const int FinalKeyTime = 250;

	private ItemsPresenter _presenter;

	private Canvas _itemsCanvas;

	private Grid _expanderPanel;

	private DoubleAnimation _expandedStateAnimation;

	private EasingDoubleKeyFrame _collapsedToExpandedFrame;

	private EasingDoubleKeyFrame _expandedToCollapsedFrame;

	private RoutedEventHandler m_Expanded;

	private RoutedEventHandler m_Collapsed;

	public static readonly DependencyProperty ExpanderProperty = DependencyProperty.Register("Expander", typeof(object), typeof(ExpanderView), new PropertyMetadata((object)null, new PropertyChangedCallback(OnExpanderPropertyChanged)));

	public static readonly DependencyProperty ExpanderTemplateProperty = DependencyProperty.Register("ExpanderTemplate", typeof(DataTemplate), typeof(ExpanderView), new PropertyMetadata((object)null, new PropertyChangedCallback(OnExpanderTemplatePropertyChanged)));

	public static readonly DependencyProperty NonExpandableHeaderProperty = DependencyProperty.Register("NonExpandableHeader", typeof(object), typeof(ExpanderView), new PropertyMetadata((object)null, new PropertyChangedCallback(OnNonExpandableHeaderPropertyChanged)));

	public static readonly DependencyProperty NonExpandableHeaderTemplateProperty = DependencyProperty.Register("NonExpandableHeaderTemplate", typeof(DataTemplate), typeof(ExpanderView), new PropertyMetadata((object)null, new PropertyChangedCallback(OnNonExpandableHeaderTemplatePropertyChanged)));

	public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register("IsExpanded", typeof(bool), typeof(ExpanderView), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsExpandedPropertyChanged)));

	public static readonly DependencyProperty HasItemsProperty = DependencyProperty.Register("HasItems", typeof(bool), typeof(ExpanderView), new PropertyMetadata((object)false, (PropertyChangedCallback)null));

	public static readonly DependencyProperty IsNonExpandableProperty = DependencyProperty.Register("IsNonExpandable", typeof(bool), typeof(ExpanderView), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsNonExpandablePropertyChanged)));

	public object Expander
	{
		get
		{
			return ((DependencyObject)this).GetValue(ExpanderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ExpanderProperty, value);
		}
	}

	public DataTemplate ExpanderTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ExpanderTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ExpanderTemplateProperty, (object)value);
		}
	}

	public object NonExpandableHeader
	{
		get
		{
			return ((DependencyObject)this).GetValue(NonExpandableHeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NonExpandableHeaderProperty, value);
		}
	}

	public DataTemplate NonExpandableHeaderTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(NonExpandableHeaderTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NonExpandableHeaderTemplateProperty, (object)value);
		}
	}

	public bool IsExpanded
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsExpandedProperty);
		}
		set
		{
			if (!IsNonExpandable)
			{
				((DependencyObject)this).SetValue(IsExpandedProperty, (object)value);
				return;
			}
			throw new InvalidOperationException(Microsoft.Phone.Controls.Properties.Resources.InvalidExpanderViewOperation);
		}
	}

	public bool HasItems
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(HasItemsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HasItemsProperty, (object)value);
		}
	}

	public bool IsNonExpandable
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsNonExpandableProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsNonExpandableProperty, (object)value);
		}
	}

	public event RoutedEventHandler Expanded
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Expanded;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Expanded, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Expanded;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Expanded, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedEventHandler Collapsed
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Collapsed;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Collapsed, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Collapsed;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Collapsed, value2, val2);
			}
			while (val != val2);
		}
	}

	private static void OnExpanderPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		ExpanderView expanderView = (ExpanderView)(object)obj;
		expanderView.OnExpanderChanged(((DependencyPropertyChangedEventArgs)(ref e)).OldValue, ((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private static void OnExpanderTemplatePropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0025: Expected O, but got Unknown
		ExpanderView expanderView = (ExpanderView)(object)obj;
		expanderView.OnExpanderTemplateChanged((DataTemplate)((DependencyPropertyChangedEventArgs)(ref e)).OldValue, (DataTemplate)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private static void OnNonExpandableHeaderPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		ExpanderView expanderView = (ExpanderView)(object)obj;
		expanderView.OnNonExpandableHeaderChanged(((DependencyPropertyChangedEventArgs)(ref e)).OldValue, ((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private static void OnNonExpandableHeaderTemplatePropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0025: Expected O, but got Unknown
		ExpanderView expanderView = (ExpanderView)(object)obj;
		expanderView.OnNonExpandableHeaderTemplateChanged((DataTemplate)((DependencyPropertyChangedEventArgs)(ref e)).OldValue, (DataTemplate)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private static void OnIsExpandedPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		ExpanderView expanderView = (ExpanderView)(object)obj;
		RoutedEventArgs e2 = new RoutedEventArgs();
		if ((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue)
		{
			expanderView.OnExpanded(e2);
		}
		else
		{
			expanderView.OnCollapsed(e2);
		}
		expanderView.UpdateVisualState(useTransitions: true);
	}

	private static void OnIsNonExpandablePropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		ExpanderView expanderView = (ExpanderView)(object)obj;
		if ((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue && expanderView.IsExpanded)
		{
			expanderView.IsExpanded = false;
		}
		expanderView.UpdateVisualState(useTransitions: true);
	}

	public override void OnApplyTemplate()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		if (_expanderPanel != null)
		{
			((UIElement)_expanderPanel).Tap -= OnExpanderPanelTap;
		}
		base.OnApplyTemplate();
		ref Grid expanderPanel = ref _expanderPanel;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("ExpanderPanel");
		expanderPanel = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		ref DoubleAnimation expandedStateAnimation = ref _expandedStateAnimation;
		Timeline obj = ((PresentationFrameworkCollection<Timeline>)(object)((VisualState)/*isinst with value type is only supported in some contexts*/).Storyboard.Children)[0];
		expandedStateAnimation = (DoubleAnimation)(object)((obj is DoubleAnimation) ? obj : null);
		ref EasingDoubleKeyFrame expandedToCollapsedFrame = ref _expandedToCollapsedFrame;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("ExpandedToCollapsedKeyFrame");
		expandedToCollapsedFrame = (EasingDoubleKeyFrame)(object)((templateChild2 is EasingDoubleKeyFrame) ? templateChild2 : null);
		ref EasingDoubleKeyFrame collapsedToExpandedFrame = ref _collapsedToExpandedFrame;
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("CollapsedToExpandedKeyFrame");
		collapsedToExpandedFrame = (EasingDoubleKeyFrame)(object)((templateChild3 is EasingDoubleKeyFrame) ? templateChild3 : null);
		ref Canvas itemsCanvas = ref _itemsCanvas;
		DependencyObject templateChild4 = ((Control)this).GetTemplateChild("ItemsCanvas");
		itemsCanvas = (Canvas)(object)((templateChild4 is Canvas) ? templateChild4 : null);
		ref ItemsPresenter presenter = ref _presenter;
		DependencyObject templateChild5 = ((Control)this).GetTemplateChild("Presenter");
		presenter = (ItemsPresenter)(object)((templateChild5 is ItemsPresenter) ? templateChild5 : null);
		((FrameworkElement)_presenter).SizeChanged += new SizeChangedEventHandler(OnPresenterSizeChanged);
		if (_expanderPanel != null)
		{
			((UIElement)_expanderPanel).Tap += OnExpanderPanelTap;
		}
		UpdateVisualState(useTransitions: false);
	}

	public ExpanderView()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(ExpanderView);
		((FrameworkElement)this).SizeChanged += new SizeChangedEventHandler(OnSizeChanged);
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (_presenter != null)
		{
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)_presenter);
			UIElement val = (UIElement)(object)((parent is UIElement) ? parent : null);
			while (!(val is ExpanderView))
			{
				DependencyObject parent2 = VisualTreeHelper.GetParent((DependencyObject)(object)val);
				val = (UIElement)(object)((parent2 is UIElement) ? parent2 : null);
			}
			GeneralTransform val2 = val.TransformToVisual((UIElement)(object)_presenter);
			Point val3 = val2.Transform(new Point(0.0, 0.0));
			ItemsPresenter presenter = _presenter;
			Size renderSize = val.RenderSize;
			((FrameworkElement)presenter).Width = ((Size)(ref renderSize)).Width + ((Point)(ref val3)).X;
		}
	}

	private void OnPresenterSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (_itemsCanvas != null && _presenter != null && IsExpanded)
		{
			Canvas itemsCanvas = _itemsCanvas;
			Size desiredSize = ((UIElement)_presenter).DesiredSize;
			((FrameworkElement)itemsCanvas).Height = ((Size)(ref desiredSize)).Height;
		}
	}

	internal virtual void UpdateVisualState(bool useTransitions)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (_presenter != null)
		{
			if (_expandedStateAnimation != null)
			{
				DoubleAnimation expandedStateAnimation = _expandedStateAnimation;
				Size desiredSize = ((UIElement)_presenter).DesiredSize;
				expandedStateAnimation.To = ((Size)(ref desiredSize)).Height;
			}
			if (_collapsedToExpandedFrame != null)
			{
				EasingDoubleKeyFrame collapsedToExpandedFrame = _collapsedToExpandedFrame;
				Size desiredSize2 = ((UIElement)_presenter).DesiredSize;
				((DoubleKeyFrame)collapsedToExpandedFrame).Value = ((Size)(ref desiredSize2)).Height;
			}
			if (_expandedToCollapsedFrame != null)
			{
				EasingDoubleKeyFrame expandedToCollapsedFrame = _expandedToCollapsedFrame;
				Size desiredSize3 = ((UIElement)_presenter).DesiredSize;
				((DoubleKeyFrame)expandedToCollapsedFrame).Value = ((Size)(ref desiredSize3)).Height;
			}
		}
		string text;
		if (IsExpanded)
		{
			text = "Expanded";
			if (useTransitions)
			{
				AnimateContainerDropDown();
			}
		}
		else
		{
			text = "Collapsed";
		}
		VisualStateManager.GoToState((Control)(object)this, text, useTransitions);
		string text2 = ((!IsNonExpandable) ? "Expandable" : "NonExpandable");
		VisualStateManager.GoToState((Control)(object)this, text2, useTransitions);
	}

	private void RaiseEvent(RoutedEventHandler handler, RoutedEventArgs args)
	{
		if (handler != null)
		{
			handler.Invoke((object)this, args);
		}
	}

	internal void AnimateContainerDropDown()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected O, but got Unknown
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count; i++)
		{
			DependencyObject obj = ((ItemsControl)this).ItemContainerGenerator.ContainerFromIndex(i);
			FrameworkElement val = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
			if (val == null)
			{
				break;
			}
			Storyboard val2 = new Storyboard();
			QuadraticEase val3 = new QuadraticEase();
			((EasingFunctionBase)val3).EasingMode = (EasingMode)0;
			IEasingFunction easingFunction = (IEasingFunction)(object)val3;
			int num = 225 + 35 * i;
			int num2 = 250 + 35 * i;
			TranslateTransform val4 = (TranslateTransform)(object)(((UIElement)val).RenderTransform = (Transform)new TranslateTransform());
			DoubleAnimationUsingKeyFrames val6 = new DoubleAnimationUsingKeyFrames();
			EasingDoubleKeyFrame val7 = new EasingDoubleKeyFrame();
			val7.EasingFunction = easingFunction;
			((DoubleKeyFrame)val7).KeyTime = KeyTime.op_Implicit(TimeSpan.FromMilliseconds(0.0));
			((DoubleKeyFrame)val7).Value = -150.0;
			EasingDoubleKeyFrame val8 = new EasingDoubleKeyFrame();
			val8.EasingFunction = easingFunction;
			((DoubleKeyFrame)val8).KeyTime = KeyTime.op_Implicit(TimeSpan.FromMilliseconds(num));
			((DoubleKeyFrame)val8).Value = 0.0;
			EasingDoubleKeyFrame val9 = new EasingDoubleKeyFrame();
			val9.EasingFunction = easingFunction;
			((DoubleKeyFrame)val9).KeyTime = KeyTime.op_Implicit(TimeSpan.FromMilliseconds(num2));
			((DoubleKeyFrame)val9).Value = 0.0;
			((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val6.KeyFrames).Add((DoubleKeyFrame)(object)val7);
			((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val6.KeyFrames).Add((DoubleKeyFrame)(object)val8);
			((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val6.KeyFrames).Add((DoubleKeyFrame)(object)val9);
			Storyboard.SetTarget((Timeline)(object)val6, (DependencyObject)(object)val4);
			Storyboard.SetTargetProperty((Timeline)(object)val6, new PropertyPath((object)TranslateTransform.YProperty));
			((PresentationFrameworkCollection<Timeline>)(object)val2.Children).Add((Timeline)(object)val6);
			DoubleAnimationUsingKeyFrames val10 = new DoubleAnimationUsingKeyFrames();
			EasingDoubleKeyFrame val11 = new EasingDoubleKeyFrame();
			val11.EasingFunction = easingFunction;
			((DoubleKeyFrame)val11).KeyTime = KeyTime.op_Implicit(TimeSpan.FromMilliseconds(0.0));
			((DoubleKeyFrame)val11).Value = 0.0;
			EasingDoubleKeyFrame val12 = new EasingDoubleKeyFrame();
			val12.EasingFunction = easingFunction;
			((DoubleKeyFrame)val12).KeyTime = KeyTime.op_Implicit(TimeSpan.FromMilliseconds(num - 150));
			((DoubleKeyFrame)val12).Value = 0.0;
			EasingDoubleKeyFrame val13 = new EasingDoubleKeyFrame();
			val13.EasingFunction = easingFunction;
			((DoubleKeyFrame)val13).KeyTime = KeyTime.op_Implicit(TimeSpan.FromMilliseconds(num2));
			((DoubleKeyFrame)val13).Value = 1.0;
			((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val10.KeyFrames).Add((DoubleKeyFrame)(object)val11);
			((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val10.KeyFrames).Add((DoubleKeyFrame)(object)val12);
			((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val10.KeyFrames).Add((DoubleKeyFrame)(object)val13);
			Storyboard.SetTarget((Timeline)(object)val10, (DependencyObject)(object)val);
			Storyboard.SetTargetProperty((Timeline)(object)val10, new PropertyPath((object)UIElement.OpacityProperty));
			((PresentationFrameworkCollection<Timeline>)(object)val2.Children).Add((Timeline)(object)val10);
			val2.Begin();
		}
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		((ItemsControl)this).OnItemsChanged(e);
		HasItems = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count > 0;
	}

	private void OnExpanderPanelTap(object sender, GestureEventArgs e)
	{
		if (!IsNonExpandable)
		{
			IsExpanded = !IsExpanded;
		}
	}

	protected virtual void OnExpanderChanged(object oldExpander, object newExpander)
	{
	}

	protected virtual void OnExpanderTemplateChanged(DataTemplate oldTemplate, DataTemplate newTemplate)
	{
	}

	protected virtual void OnNonExpandableHeaderChanged(object oldHeader, object newHeader)
	{
	}

	protected virtual void OnNonExpandableHeaderTemplateChanged(DataTemplate oldTemplate, DataTemplate newTemplate)
	{
	}

	protected virtual void OnExpanded(RoutedEventArgs e)
	{
		RaiseEvent(this.Expanded, e);
	}

	protected virtual void OnCollapsed(RoutedEventArgs e)
	{
		RaiseEvent(this.Collapsed, e);
	}
}
