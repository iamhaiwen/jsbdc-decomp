using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Microsoft.Phone.Controls.Primitives;

[TemplatePart(Name = "PanningTransform", Type = typeof(TranslateTransform))]
[TemplatePart(Name = "ItemsPanel", Type = typeof(Panel))]
[TemplatePart(Name = "CenteringTransform", Type = typeof(TranslateTransform))]
public class LoopingSelector : Control
{
	private enum State
	{
		Normal,
		Expanded,
		Dragging,
		Snapping,
		Flicking
	}

	private const string ItemsPanelName = "ItemsPanel";

	private const string CenteringTransformName = "CenteringTransform";

	private const string PanningTransformName = "PanningTransform";

	private const double DragSensitivity = 12.0;

	private static readonly Duration _selectDuration = new Duration(TimeSpan.FromMilliseconds(500.0));

	private readonly IEasingFunction _selectEase;

	private static readonly Duration _panDuration = new Duration(TimeSpan.FromMilliseconds(100.0));

	private readonly IEasingFunction _panEase;

	private DoubleAnimation _panelAnimation;

	private Storyboard _panelStoryboard;

	private Panel _itemsPanel;

	private TranslateTransform _panningTransform;

	private TranslateTransform _centeringTransform;

	private bool _isSelecting;

	private LoopingSelectorItem _selectedItem;

	private Queue<LoopingSelectorItem> _temporaryItemsPool;

	private double _minimumPanelScroll;

	private double _maximumPanelScroll;

	private int _additionalItemsCount;

	private bool _isAnimating;

	private double _dragTarget;

	private bool _isAllowedToDragVertically;

	private bool _isDragging;

	private State _state;

	public static readonly DependencyProperty DataSourceProperty = DependencyProperty.Register("DataSource", typeof(ILoopingSelectorDataSource), typeof(LoopingSelector), new PropertyMetadata((object)null, new PropertyChangedCallback(OnDataModelChanged)));

	public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(LoopingSelector), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register("IsExpanded", typeof(bool), typeof(LoopingSelector), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsExpandedChanged)));

	private DependencyPropertyChangedEventHandler m_IsExpandedChanged;

	public ILoopingSelectorDataSource DataSource
	{
		get
		{
			return (ILoopingSelectorDataSource)((DependencyObject)this).GetValue(DataSourceProperty);
		}
		set
		{
			if (DataSource != null)
			{
				DataSource.SelectionChanged -= value_SelectionChanged;
			}
			((DependencyObject)this).SetValue(DataSourceProperty, (object)value);
			if (value != null)
			{
				value.SelectionChanged += value_SelectionChanged;
			}
		}
	}

	public DataTemplate ItemTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ItemTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemTemplateProperty, (object)value);
		}
	}

	public Size ItemSize { get; set; }

	public Thickness ItemMargin { get; set; }

	public bool IsExpanded
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsExpandedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsExpandedProperty, (object)value);
		}
	}

	private bool IsReady
	{
		get
		{
			if (((FrameworkElement)this).ActualHeight > 0.0 && DataSource != null)
			{
				return _itemsPanel != null;
			}
			return false;
		}
	}

	private double ActualItemWidth
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			Thickness padding = ((Control)this).Padding;
			double left = ((Thickness)(ref padding)).Left;
			Thickness padding2 = ((Control)this).Padding;
			double num = left + ((Thickness)(ref padding2)).Right;
			Size itemSize = ItemSize;
			return num + ((Size)(ref itemSize)).Width;
		}
	}

	private double ActualItemHeight
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			Thickness padding = ((Control)this).Padding;
			double top = ((Thickness)(ref padding)).Top;
			Thickness padding2 = ((Control)this).Padding;
			double num = top + ((Thickness)(ref padding2)).Bottom;
			Size itemSize = ItemSize;
			return num + ((Size)(ref itemSize)).Height;
		}
	}

	public event DependencyPropertyChangedEventHandler IsExpandedChanged
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			DependencyPropertyChangedEventHandler val = this.m_IsExpandedChanged;
			DependencyPropertyChangedEventHandler val2;
			do
			{
				val2 = val;
				DependencyPropertyChangedEventHandler value2 = (DependencyPropertyChangedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_IsExpandedChanged, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			DependencyPropertyChangedEventHandler val = this.m_IsExpandedChanged;
			DependencyPropertyChangedEventHandler val2;
			do
			{
				val2 = val;
				DependencyPropertyChangedEventHandler value2 = (DependencyPropertyChangedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_IsExpandedChanged, value2, val2);
			}
			while (val != val2);
		}
	}

	private void value_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!IsReady || _isSelecting || e.AddedItems.Count != 1)
		{
			return;
		}
		object obj = e.AddedItems[0];
		foreach (LoopingSelectorItem item in (PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children)
		{
			if (((FrameworkElement)item).DataContext == obj)
			{
				SelectAndSnapTo(item);
				return;
			}
		}
		UpdateData();
	}

	private static void OnDataModelChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		LoopingSelector loopingSelector = (LoopingSelector)(object)obj;
		loopingSelector.UpdateData();
	}

	private void DataModel_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!IsReady || _isSelecting || e.AddedItems.Count != 1)
		{
			return;
		}
		object obj = e.AddedItems[0];
		foreach (LoopingSelectorItem item in (PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children)
		{
			if (((FrameworkElement)item).DataContext == obj)
			{
				SelectAndSnapTo(item);
				break;
			}
		}
		UpdateData();
	}

	public LoopingSelector()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ExponentialEase val = new ExponentialEase();
		((EasingFunctionBase)val).EasingMode = (EasingMode)2;
		_selectEase = (IEasingFunction)(object)val;
		_panEase = (IEasingFunction)new ExponentialEase();
		_minimumPanelScroll = -3.4028234663852886E+38;
		_maximumPanelScroll = 3.4028234663852886E+38;
		_isAllowedToDragVertically = true;
		((Control)this)._002Ector();
		((Control)this).DefaultStyleKey = typeof(LoopingSelector);
		CreateEventHandlers();
	}

	private static void OnIsExpandedChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		LoopingSelector loopingSelector = (LoopingSelector)sender;
		loopingSelector.UpdateItemState();
		if (!loopingSelector.IsExpanded)
		{
			loopingSelector.SelectAndSnapToClosest();
		}
		if (loopingSelector._state == State.Normal || loopingSelector._state == State.Expanded)
		{
			loopingSelector._state = (loopingSelector.IsExpanded ? State.Expanded : State.Normal);
		}
		DependencyPropertyChangedEventHandler isExpandedChanged = loopingSelector.IsExpandedChanged;
		if (isExpandedChanged != null)
		{
			isExpandedChanged.Invoke((object)loopingSelector, e);
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)this).OnApplyTemplate();
		ref Panel itemsPanel = ref _itemsPanel;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("ItemsPanel");
		itemsPanel = (Panel)(((object)((templateChild is Panel) ? templateChild : null)) ?? ((object)new Canvas()));
		ref TranslateTransform centeringTransform = ref _centeringTransform;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("CenteringTransform");
		centeringTransform = (TranslateTransform)(((object)((templateChild2 is TranslateTransform) ? templateChild2 : null)) ?? ((object)new TranslateTransform()));
		ref TranslateTransform panningTransform = ref _panningTransform;
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("PanningTransform");
		panningTransform = (TranslateTransform)(((object)((templateChild3 is TranslateTransform) ? templateChild3 : null)) ?? ((object)new TranslateTransform()));
		CreateVisuals();
	}

	private void LoopingSelector_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (_isAnimating)
		{
			double y = _panningTransform.Y;
			StopAnimation();
			_panningTransform.Y = y;
			_isAnimating = false;
			_state = State.Dragging;
		}
	}

	private void LoopingSelector_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (_selectedItem != sender && _state == State.Dragging && !_isAnimating)
		{
			SelectAndSnapToClosest();
			_state = State.Expanded;
		}
	}

	private void OnTap(object sender, GestureEventArgs e)
	{
		if (_panningTransform != null)
		{
			SelectAndSnapToClosest();
			e.Handled = true;
		}
	}

	private void OnManipulationStarted(object sender, ManipulationStartedEventArgs e)
	{
		_isAllowedToDragVertically = true;
		_isDragging = false;
	}

	private void OnManipulationDelta(object sender, ManipulationDeltaEventArgs e)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (_isDragging)
		{
			Duration panDuration = _panDuration;
			IEasingFunction panEase = _panEase;
			double dragTarget = _dragTarget;
			Point translation = e.DeltaManipulation.Translation;
			AnimatePanel(panDuration, panEase, _dragTarget = dragTarget + ((Point)(ref translation)).Y);
			e.Handled = true;
			return;
		}
		Point translation2 = e.CumulativeManipulation.Translation;
		if (Math.Abs(((Point)(ref translation2)).X) > 12.0)
		{
			_isAllowedToDragVertically = false;
		}
		else
		{
			if (!_isAllowedToDragVertically)
			{
				return;
			}
			Point translation3 = e.CumulativeManipulation.Translation;
			if (Math.Abs(((Point)(ref translation3)).Y) > 12.0)
			{
				_isDragging = true;
				_state = State.Dragging;
				e.Handled = true;
				_selectedItem = null;
				if (!IsExpanded)
				{
					IsExpanded = true;
				}
				_dragTarget = _panningTransform.Y;
				UpdateItemState();
			}
		}
	}

	private void OnManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (!_isDragging)
		{
			return;
		}
		if (e.IsInertial)
		{
			_state = State.Flicking;
			_selectedItem = null;
			if (!IsExpanded)
			{
				IsExpanded = true;
			}
			Point linearVelocity = e.FinalVelocities.LinearVelocity;
			Point initialVelocity = default(Point);
			((Point)(ref initialVelocity))._002Ector(0.0, ((Point)(ref linearVelocity)).Y);
			double stopTime = PhysicsConstants.GetStopTime(initialVelocity);
			Point stopPoint = PhysicsConstants.GetStopPoint(initialVelocity);
			IEasingFunction easingFunction = PhysicsConstants.GetEasingFunction(stopTime);
			AnimatePanel(new Duration(TimeSpan.FromSeconds(stopTime)), easingFunction, _panningTransform.Y + ((Point)(ref stopPoint)).Y);
			e.Handled = true;
			_selectedItem = null;
			UpdateItemState();
		}
		if (_state == State.Dragging)
		{
			SelectAndSnapToClosest();
		}
		_state = State.Expanded;
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		TranslateTransform centeringTransform = _centeringTransform;
		Size newSize = e.NewSize;
		centeringTransform.Y = Math.Round(((Size)(ref newSize)).Height / 2.0);
		RectangleGeometry val = new RectangleGeometry();
		Size newSize2 = e.NewSize;
		double width = ((Size)(ref newSize2)).Width;
		Size newSize3 = e.NewSize;
		val.Rect = new Rect(0.0, 0.0, width, ((Size)(ref newSize3)).Height);
		((UIElement)this).Clip = (Geometry)(object)val;
		UpdateData();
	}

	private void OnWrapperClick(object sender, EventArgs e)
	{
		if (_state == State.Normal)
		{
			_state = State.Expanded;
			IsExpanded = true;
		}
		else if (_state == State.Expanded)
		{
			if (!_isAnimating && sender == _selectedItem)
			{
				_state = State.Normal;
				IsExpanded = false;
			}
			else if (sender != _selectedItem && !_isAnimating)
			{
				SelectAndSnapTo((LoopingSelectorItem)sender);
			}
		}
	}

	private void SelectAndSnapTo(LoopingSelectorItem item)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			return;
		}
		if (_selectedItem != null)
		{
			_selectedItem.SetState(IsExpanded ? LoopingSelectorItem.State.Expanded : LoopingSelectorItem.State.Normal, useTransitions: true);
		}
		if (_selectedItem != item)
		{
			_selectedItem = item;
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)delegate
			{
				_isSelecting = true;
				DataSource.SelectedItem = ((FrameworkElement)item).DataContext;
				_isSelecting = false;
			});
		}
		_selectedItem.SetState(LoopingSelectorItem.State.Selected, useTransitions: true);
		TranslateTransform transform = item.Transform;
		if (transform != null)
		{
			double num = 0.0 - transform.Y - Math.Round(((FrameworkElement)item).ActualHeight / 2.0);
			if (_panningTransform.Y != num)
			{
				AnimatePanel(_selectDuration, _selectEase, num);
			}
		}
	}

	private void UpdateData()
	{
		if (!IsReady)
		{
			return;
		}
		_temporaryItemsPool = new Queue<LoopingSelectorItem>(((PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children).Count);
		foreach (LoopingSelectorItem item in (PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children)
		{
			if (item.GetState() == LoopingSelectorItem.State.Selected)
			{
				item.SetState(LoopingSelectorItem.State.Normal, useTransitions: false);
			}
			_temporaryItemsPool.Enqueue(item);
			item.Remove();
		}
		((PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children).Clear();
		StopAnimation();
		_panningTransform.Y = 0.0;
		_minimumPanelScroll = -3.4028234663852886E+38;
		_maximumPanelScroll = 3.4028234663852886E+38;
		Balance();
	}

	private void AnimatePanel(Duration duration, IEasingFunction ease, double to)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(_minimumPanelScroll, Math.Min(_maximumPanelScroll, to));
		if (to != num)
		{
			double num2 = Math.Abs(_panningTransform.Y - to);
			double num3 = Math.Abs(_panningTransform.Y - num);
			double num4 = num3 / num2;
			((Duration)(ref duration))._002Ector(TimeSpan.FromMilliseconds((double)((Duration)(ref duration)).TimeSpan.Milliseconds * num4));
			to = num;
		}
		double y = _panningTransform.Y;
		StopAnimation();
		CompositionTarget.Rendering += AnimationPerFrameCallback;
		((Timeline)_panelAnimation).Duration = duration;
		_panelAnimation.EasingFunction = ease;
		_panelAnimation.From = y;
		_panelAnimation.To = to;
		_panelStoryboard.Begin();
		_panelStoryboard.SeekAlignedToLastTick(TimeSpan.Zero);
		_isAnimating = true;
	}

	private void StopAnimation()
	{
		_panelStoryboard.Stop();
		CompositionTarget.Rendering -= AnimationPerFrameCallback;
	}

	private void Brake(double newStoppingPoint)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		double num = _panelAnimation.To.Value - _panelAnimation.From.Value;
		double num2 = newStoppingPoint - _panningTransform.Y;
		double num3 = num2 / num;
		Duration duration = ((Timeline)_panelAnimation).Duration;
		Duration duration2 = default(Duration);
		((Duration)(ref duration2))._002Ector(TimeSpan.FromMilliseconds((double)((Duration)(ref duration)).TimeSpan.Milliseconds * num3));
		AnimatePanel(duration2, _panelAnimation.EasingFunction, newStoppingPoint);
	}

	private void Balance()
	{
		if (!IsReady)
		{
			return;
		}
		double actualItemWidth = ActualItemWidth;
		double actualItemHeight = ActualItemHeight;
		_additionalItemsCount = (int)Math.Round(((FrameworkElement)this).ActualHeight * 1.5 / actualItemHeight);
		LoopingSelectorItem loopingSelectorItem = null;
		int num = -1;
		if (((PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children).Count == 0)
		{
			num = 0;
			loopingSelectorItem = (_selectedItem = CreateAndAddItem(_itemsPanel, DataSource.SelectedItem));
			loopingSelectorItem.Transform.Y = (0.0 - actualItemHeight) / 2.0;
			loopingSelectorItem.Transform.X = (((FrameworkElement)this).ActualWidth - actualItemWidth) / 2.0;
			loopingSelectorItem.SetState(LoopingSelectorItem.State.Selected, useTransitions: false);
		}
		else
		{
			num = GetClosestItem();
			loopingSelectorItem = (LoopingSelectorItem)(object)((PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children)[num];
		}
		int i;
		LoopingSelectorItem loopingSelectorItem2 = GetFirstItem(loopingSelectorItem, out i);
		int j;
		LoopingSelectorItem loopingSelectorItem3 = GetLastItem(loopingSelectorItem, out j);
		if (i < j || i < _additionalItemsCount)
		{
			for (; i < _additionalItemsCount; i++)
			{
				object previous = DataSource.GetPrevious(((FrameworkElement)loopingSelectorItem2).DataContext);
				if (previous == null)
				{
					_maximumPanelScroll = 0.0 - loopingSelectorItem2.Transform.Y - actualItemHeight / 2.0;
					if (_isAnimating && _panelAnimation.To.Value > _maximumPanelScroll)
					{
						Brake(_maximumPanelScroll);
					}
					break;
				}
				LoopingSelectorItem loopingSelectorItem4 = null;
				if (j > _additionalItemsCount)
				{
					loopingSelectorItem4 = loopingSelectorItem3;
					loopingSelectorItem3 = loopingSelectorItem3.Previous;
					loopingSelectorItem4.Remove();
					LoopingSelectorItem loopingSelectorItem5 = loopingSelectorItem4;
					object content = (((FrameworkElement)loopingSelectorItem4).DataContext = previous);
					((ContentControl)loopingSelectorItem5).Content = content;
				}
				else
				{
					loopingSelectorItem4 = CreateAndAddItem(_itemsPanel, previous);
					loopingSelectorItem4.Transform.X = (((FrameworkElement)this).ActualWidth - actualItemWidth) / 2.0;
				}
				loopingSelectorItem4.Transform.Y = loopingSelectorItem2.Transform.Y - actualItemHeight;
				loopingSelectorItem4.InsertBefore(loopingSelectorItem2);
				loopingSelectorItem2 = loopingSelectorItem4;
			}
		}
		if (j < i || j < _additionalItemsCount)
		{
			for (; j < _additionalItemsCount; j++)
			{
				object next = DataSource.GetNext(((FrameworkElement)loopingSelectorItem3).DataContext);
				if (next == null)
				{
					_minimumPanelScroll = 0.0 - loopingSelectorItem3.Transform.Y - actualItemHeight / 2.0;
					if (_isAnimating && _panelAnimation.To.Value < _minimumPanelScroll)
					{
						Brake(_minimumPanelScroll);
					}
					break;
				}
				LoopingSelectorItem loopingSelectorItem6 = null;
				if (i > _additionalItemsCount)
				{
					loopingSelectorItem6 = loopingSelectorItem2;
					loopingSelectorItem2 = loopingSelectorItem2.Next;
					loopingSelectorItem6.Remove();
					LoopingSelectorItem loopingSelectorItem7 = loopingSelectorItem6;
					object content2 = (((FrameworkElement)loopingSelectorItem6).DataContext = next);
					((ContentControl)loopingSelectorItem7).Content = content2;
				}
				else
				{
					loopingSelectorItem6 = CreateAndAddItem(_itemsPanel, next);
					loopingSelectorItem6.Transform.X = (((FrameworkElement)this).ActualWidth - actualItemWidth) / 2.0;
				}
				loopingSelectorItem6.Transform.Y = loopingSelectorItem3.Transform.Y + actualItemHeight;
				loopingSelectorItem6.InsertAfter(loopingSelectorItem3);
				loopingSelectorItem3 = loopingSelectorItem6;
			}
		}
		_temporaryItemsPool = null;
	}

	private static LoopingSelectorItem GetFirstItem(LoopingSelectorItem item, out int count)
	{
		count = 0;
		while (item.Previous != null)
		{
			count++;
			item = item.Previous;
		}
		return item;
	}

	private static LoopingSelectorItem GetLastItem(LoopingSelectorItem item, out int count)
	{
		count = 0;
		while (item.Next != null)
		{
			count++;
			item = item.Next;
		}
		return item;
	}

	private void AnimationPerFrameCallback(object sender, EventArgs e)
	{
		Balance();
	}

	private int GetClosestItem()
	{
		if (!IsReady)
		{
			return -1;
		}
		double actualItemHeight = ActualItemHeight;
		int count = ((PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children).Count;
		double y = _panningTransform.Y;
		double num = actualItemHeight / 2.0;
		int result = -1;
		double num2 = double.MaxValue;
		for (int i = 0; i < count; i++)
		{
			LoopingSelectorItem loopingSelectorItem = (LoopingSelectorItem)(object)((PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children)[i];
			double num3 = Math.Abs(loopingSelectorItem.Transform.Y + num + y);
			if (num3 <= num)
			{
				result = i;
				break;
			}
			if (num2 > num3)
			{
				num2 = num3;
				result = i;
			}
		}
		return result;
	}

	private void PanelStoryboardCompleted(object sender, EventArgs e)
	{
		CompositionTarget.Rendering -= AnimationPerFrameCallback;
		_isAnimating = false;
		if (_state != State.Dragging)
		{
			SelectAndSnapToClosest();
		}
	}

	private void SelectAndSnapToClosest()
	{
		if (IsReady)
		{
			int closestItem = GetClosestItem();
			if (closestItem != -1)
			{
				LoopingSelectorItem item = (LoopingSelectorItem)(object)((PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children)[closestItem];
				SelectAndSnapTo(item);
			}
		}
	}

	private void UpdateItemState()
	{
		if (!IsReady)
		{
			return;
		}
		bool isExpanded = IsExpanded;
		foreach (LoopingSelectorItem item in (PresentationFrameworkCollection<UIElement>)(object)_itemsPanel.Children)
		{
			if (item == _selectedItem)
			{
				item.SetState(LoopingSelectorItem.State.Selected, useTransitions: true);
			}
			else
			{
				item.SetState(isExpanded ? LoopingSelectorItem.State.Expanded : LoopingSelectorItem.State.Normal, useTransitions: true);
			}
		}
	}

	private void CreateVisuals()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		_panelAnimation = new DoubleAnimation();
		Storyboard.SetTarget((Timeline)(object)_panelAnimation, (DependencyObject)(object)_panningTransform);
		Storyboard.SetTargetProperty((Timeline)(object)_panelAnimation, new PropertyPath("Y", new object[0]));
		_panelStoryboard = new Storyboard();
		((PresentationFrameworkCollection<Timeline>)(object)_panelStoryboard.Children).Add((Timeline)(object)_panelAnimation);
		((Timeline)_panelStoryboard).Completed += PanelStoryboardCompleted;
	}

	private void CreateEventHandlers()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		((FrameworkElement)this).SizeChanged += new SizeChangedEventHandler(OnSizeChanged);
		((UIElement)this).ManipulationStarted += OnManipulationStarted;
		((UIElement)this).ManipulationCompleted += OnManipulationCompleted;
		((UIElement)this).ManipulationDelta += OnManipulationDelta;
		((UIElement)this).Tap += OnTap;
		((UIElement)this).AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(LoopingSelector_MouseLeftButtonDown), true);
		((UIElement)this).AddHandler(UIElement.MouseLeftButtonUpEvent, (Delegate)new MouseButtonEventHandler(LoopingSelector_MouseLeftButtonUp), true);
	}

	private LoopingSelectorItem CreateAndAddItem(Panel parent, object content)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		bool flag = _temporaryItemsPool != null && _temporaryItemsPool.Count > 0;
		LoopingSelectorItem loopingSelectorItem = (flag ? _temporaryItemsPool.Dequeue() : new LoopingSelectorItem());
		if (!flag)
		{
			((ContentControl)loopingSelectorItem).ContentTemplate = ItemTemplate;
			Size itemSize = ItemSize;
			((FrameworkElement)loopingSelectorItem).Width = ((Size)(ref itemSize)).Width;
			Size itemSize2 = ItemSize;
			((FrameworkElement)loopingSelectorItem).Height = ((Size)(ref itemSize2)).Height;
			((Control)loopingSelectorItem).Padding = ItemMargin;
			loopingSelectorItem.Click += OnWrapperClick;
		}
		object dataContext = (((ContentControl)loopingSelectorItem).Content = content);
		((FrameworkElement)loopingSelectorItem).DataContext = dataContext;
		((PresentationFrameworkCollection<UIElement>)(object)parent.Children).Add((UIElement)(object)loopingSelectorItem);
		if (!flag)
		{
			((Control)loopingSelectorItem).ApplyTemplate();
		}
		return loopingSelectorItem;
	}
}
