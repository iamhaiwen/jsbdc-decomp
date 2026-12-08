using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace Coding4Fun.Phone.Controls;

public class MetroFlow : ItemsControl
{
	private const string LayoutRootName = "LayoutRoot";

	private GridLength _minimizedGridLength = new GridLength(48.0);

	private readonly GridLength _maximizedGridLength = new GridLength(1.0, (GridUnitType)2);

	private Storyboard _animationBoard;

	private Grid _layoutGrid;

	private int _minimizingColumnIndex;

	public static readonly DependencyProperty AnimationDurationProperty = DependencyProperty.Register("AnimationDuration", typeof(TimeSpan), typeof(MetroFlow), new PropertyMetadata((object)TimeSpan.FromMilliseconds(100.0)));

	public static readonly DependencyProperty SelectedColumnIndexProperty = DependencyProperty.Register("SelectedColumnIndex", typeof(int), typeof(MetroFlow), new PropertyMetadata((object)0, new PropertyChangedCallback(SelectedColumnIndexChanged)));

	public static readonly DependencyProperty ExpandingWidthProperty = DependencyProperty.Register("ExpandingWidth", typeof(double), typeof(MetroFlow), new PropertyMetadata(new PropertyChangedCallback(ColumnGrowWidthChanged)));

	public static readonly DependencyProperty CollapsingWidthProperty = DependencyProperty.Register("CollapsingWidth", typeof(double), typeof(MetroFlow), new PropertyMetadata(new PropertyChangedCallback(ColumnShrinkWidthChanged)));

	public TimeSpan AnimationDuration
	{
		get
		{
			return (TimeSpan)((DependencyObject)this).GetValue(AnimationDurationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AnimationDurationProperty, (object)value);
		}
	}

	public int SelectedColumnIndex
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(SelectedColumnIndexProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedColumnIndexProperty, (object)value);
		}
	}

	public double ExpandingWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ExpandingWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ExpandingWidthProperty, (object)value);
		}
	}

	public double CollapsingWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CollapsingWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CollapsingWidthProperty, (object)value);
		}
	}

	public event EventHandler<SelectionChangedEventArgs> SelectionChanged;

	public event EventHandler<SelectionTapEventArgs> SelectionTap;

	public MetroFlow()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		((Control)this).DefaultStyleKey = typeof(MetroFlow);
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		((ItemsControl)this).OnItemsChanged(e);
		if (_layoutGrid != null)
		{
			if (SelectedColumnIndex >= ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count)
			{
				SelectedColumnIndex = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count - 1;
			}
			else if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count > 0 && SelectedColumnIndex < 0)
			{
				SelectedColumnIndex = 0;
			}
			ControlLoaded();
		}
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is MetroFlowData;
	}

	public override void OnApplyTemplate()
	{
		((FrameworkElement)this).OnApplyTemplate();
		ref Grid layoutGrid = ref _layoutGrid;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("LayoutRoot");
		layoutGrid = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		if (_layoutGrid != null && (!DesignerProperties.IsInDesignTool || ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count > 0))
		{
			ControlLoaded();
		}
	}

	private static void SelectedColumnIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MetroFlow metroFlow && ((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			metroFlow.SelectionIndexChanged((int)((DependencyPropertyChangedEventArgs)(ref e)).OldValue);
		}
	}

	private void SelectionIndexChanged(int oldIndex)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		_minimizingColumnIndex = oldIndex;
		VerifyMinimizingColumnIndex();
		if (this.SelectionChanged != null)
		{
			MetroFlowData item = ((((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count > 0 && SelectedColumnIndex >= 0) ? ((MetroFlowData)((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[SelectedColumnIndex]) : null);
			MetroFlowData item2 = ((((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count > 0 && _minimizingColumnIndex >= 0) ? ((MetroFlowData)((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[_minimizingColumnIndex]) : null);
			List<MetroFlowData> list = new List<MetroFlowData>();
			list.Add(item2);
			SelectionChangedEventArgs e = new SelectionChangedEventArgs((IList)list, (IList)new List<MetroFlowData> { item });
			this.SelectionChanged(this, e);
		}
		CreateSb(_layoutGrid, oldIndex);
	}

	private static void ColumnGrowWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MetroFlow { _layoutGrid: var layoutGrid } metroFlow && ((PresentationFrameworkCollection<ColumnDefinition>)(object)layoutGrid.ColumnDefinitions).Count > 1)
		{
			ChangeColumnWidth(((PresentationFrameworkCollection<ColumnDefinition>)(object)layoutGrid.ColumnDefinitions)[metroFlow.SelectedColumnIndex], (double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
	}

	private static void ColumnShrinkWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MetroFlow metroFlow)
		{
			metroFlow.VerifyMinimizingColumnIndex();
			Grid layoutGrid = metroFlow._layoutGrid;
			if (((PresentationFrameworkCollection<ColumnDefinition>)(object)layoutGrid.ColumnDefinitions).Count > 1)
			{
				ChangeColumnWidth(((PresentationFrameworkCollection<ColumnDefinition>)(object)layoutGrid.ColumnDefinitions)[metroFlow._minimizingColumnIndex], (double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
			}
		}
	}

	private void VerifyMinimizingColumnIndex()
	{
		if (_minimizingColumnIndex >= ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count)
		{
			_minimizingColumnIndex = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count - 1;
			if (SelectedColumnIndex == _minimizingColumnIndex)
			{
				_minimizingColumnIndex--;
			}
			if (_minimizingColumnIndex < 0)
			{
				_minimizingColumnIndex = 0;
			}
		}
	}

	private static void ChangeColumnWidth(ColumnDefinition target, double value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (target != null)
		{
			target.Width = new GridLength(value);
		}
	}

	private void ControlLoaded()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		Grid layoutGrid = _layoutGrid;
		if (_layoutGrid == null || ((ItemsControl)this).Items == null)
		{
			return;
		}
		((PresentationFrameworkCollection<ColumnDefinition>)(object)layoutGrid.ColumnDefinitions).Clear();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)layoutGrid).Children).Clear();
		int num = 0;
		foreach (MetroFlowData item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)
		{
			bool flag = num == SelectedColumnIndex;
			ColumnDefinition val = new ColumnDefinition();
			val.Width = (GridLength)((!flag) ? _minimizedGridLength : new GridLength(1.0, (GridUnitType)2));
			ColumnDefinition val2 = val;
			((PresentationFrameworkCollection<ColumnDefinition>)(object)layoutGrid.ColumnDefinitions).Add(val2);
			MetroFlowItem metroFlowItem = new MetroFlowItem();
			metroFlowItem.ItemIndex = num + 1;
			metroFlowItem.ItemIndexOpacity = ((!flag) ? 1 : 0);
			metroFlowItem.ItemIndexVisibility = (Visibility)(flag ? 1 : 0);
			metroFlowItem.ImageSource = (ImageSource)new BitmapImage(item.ImageUri);
			metroFlowItem.ImageOpacity = (flag ? 1 : 0);
			metroFlowItem.ImageVisibility = (Visibility)(!flag);
			metroFlowItem.Title = item.Title;
			metroFlowItem.TitleOpacity = (flag ? 1 : 0);
			metroFlowItem.TitleVisibility = (Visibility)(!flag);
			MetroFlowItem metroFlowItem2 = metroFlowItem;
			((DependencyObject)metroFlowItem2).SetValue(Grid.ColumnProperty, (object)num);
			((UIElement)metroFlowItem2).Tap += ItemTap;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)layoutGrid).Children).Add((UIElement)(object)metroFlowItem2);
			num++;
		}
	}

	private void ItemTap(object sender, GestureEventArgs e)
	{
		if (sender is MetroFlowItem element)
		{
			int selectedColumnIndex = SelectedColumnIndex;
			SelectedColumnIndex = GetColumnIndex((DependencyObject)(object)element);
			if (selectedColumnIndex == SelectedColumnIndex && this.SelectionTap != null)
			{
				this.SelectionTap(this, new SelectionTapEventArgs
				{
					Index = SelectedColumnIndex,
					Data = (MetroFlowData)((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)[SelectedColumnIndex]
				});
			}
		}
	}

	private void HandleStoppingAnimation(int targetIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (_animationBoard != null && (int)_animationBoard.GetCurrentState() == 0)
		{
			_animationBoard.Stop();
			AnimationCompleted(targetIndex);
		}
	}

	private void CreateSb(Grid target, int oldIndex)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (target != null && ((PresentationFrameworkCollection<ColumnDefinition>)(object)target.ColumnDefinitions).Count >= SelectedColumnIndex)
		{
			HandleStoppingAnimation(oldIndex);
			Storyboard val = new Storyboard();
			MetroFlowItem metroFlowItem = GetMetroFlowItem((Panel)(object)target, SelectedColumnIndex);
			MetroFlowItem metroFlowItem2 = GetMetroFlowItem((Panel)(object)target, oldIndex);
			if (metroFlowItem != null)
			{
				metroFlowItem.ImageVisibility = (Visibility)0;
				metroFlowItem.TitleVisibility = (Visibility)0;
				CreateDoubleAnimations(val, (DependencyObject)(object)metroFlowItem, "ImageOpacity", 1.0, metroFlowItem.ImageOpacity);
				CreateDoubleAnimations(val, (DependencyObject)(object)metroFlowItem, "TitleOpacity", 1.0, metroFlowItem.TitleOpacity);
				CreateDoubleAnimations(val, (DependencyObject)(object)metroFlowItem, "ItemIndexOpacity", 0.0, metroFlowItem.ItemIndexOpacity);
			}
			if (metroFlowItem2 != null)
			{
				metroFlowItem2.ItemIndexVisibility = (Visibility)0;
				CreateDoubleAnimations(val, (DependencyObject)(object)metroFlowItem2, "ImageOpacity", 0.0, metroFlowItem2.ImageOpacity);
				CreateDoubleAnimations(val, (DependencyObject)(object)metroFlowItem2, "TitleOpacity", 0.0, metroFlowItem2.TitleOpacity);
				CreateDoubleAnimations(val, (DependencyObject)(object)metroFlowItem2, "ItemIndexOpacity", 1.0, metroFlowItem2.ItemIndexOpacity);
			}
			double value = ((GridLength)(ref _minimizedGridLength)).Value;
			string propertyPath = "CollapsingWidth";
			DoubleAnimation val2 = CreateDoubleAnimations(val, (DependencyObject)(object)this, propertyPath, value);
			double value2 = ((GridLength)(ref _minimizedGridLength)).Value;
			string propertyPath2 = "ExpandingWidth";
			DoubleAnimation val3 = CreateDoubleAnimations(val, (DependencyObject)(object)this, propertyPath2, 0.0, value2);
			((Timeline)val).Completed += delegate
			{
				AnimationCompleted();
			};
			if (metroFlowItem2 != null)
			{
				double actualWidth = ((FrameworkElement)metroFlowItem2).ActualWidth;
				val3.To = actualWidth;
				val2.From = actualWidth;
			}
			((UIElement)this).UpdateLayout();
			_animationBoard = val;
			_animationBoard.Begin();
		}
	}

	private DoubleAnimation CreateDoubleAnimations(Storyboard sb, DependencyObject target, string propertyPath, double toValue = 0.0, double fromValue = 0.0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		DoubleAnimation val = new DoubleAnimation();
		val.To = toValue;
		val.From = fromValue;
		((Timeline)val).Duration = Duration.op_Implicit(AnimationDuration);
		DoubleAnimation val2 = val;
		Storyboard.SetTarget((Timeline)(object)val2, target);
		Storyboard.SetTargetProperty((Timeline)(object)val2, new PropertyPath(propertyPath, new object[0]));
		((PresentationFrameworkCollection<Timeline>)(object)sb.Children).Add((Timeline)(object)val2);
		return val2;
	}

	private static MetroFlowItem GetMetroFlowItem(Panel target, int index)
	{
		return ((IEnumerable<UIElement>)target.Children).Where((UIElement item) => GetColumnIndex((DependencyObject)(object)item) == index).SingleOrDefault() as MetroFlowItem;
	}

	private static int GetColumnIndex(DependencyObject element)
	{
		return (int)element.GetValue(Grid.ColumnProperty);
	}

	private void AnimationCompleted()
	{
		AnimationCompleted(SelectedColumnIndex);
	}

	private void AnimationCompleted(int column)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < ((PresentationFrameworkCollection<ColumnDefinition>)(object)_layoutGrid.ColumnDefinitions).Count; i++)
		{
			((PresentationFrameworkCollection<ColumnDefinition>)(object)_layoutGrid.ColumnDefinitions)[i].Width = ((i != column) ? _minimizedGridLength : _maximizedGridLength);
		}
		foreach (MetroFlowItem item in ((IEnumerable<UIElement>)((Panel)_layoutGrid).Children).Select((UIElement t) => t as MetroFlowItem))
		{
			SetMetroFlowControlItemProperties(item, GetColumnIndex((DependencyObject)(object)item) == column);
		}
		((UIElement)this).UpdateLayout();
	}

	private static void SetMetroFlowControlItemProperties(MetroFlowItem item, bool isLarge)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (item != null)
		{
			bool num = !isLarge;
			Visibility imageVisibility = (Visibility)num;
			item.TitleVisibility = (Visibility)num;
			item.ImageVisibility = imageVisibility;
			double titleOpacity = (item.ImageOpacity = (isLarge ? 1 : 0));
			item.TitleOpacity = titleOpacity;
			item.ItemIndexVisibility = (Visibility)(isLarge ? 1 : 0);
			item.ItemIndexOpacity = ((!isLarge) ? 1 : 0);
		}
	}
}
