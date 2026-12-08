using System;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Phone.Controls.Primitives;

namespace Microsoft.Phone.Controls;

[TemplatePart(Name = "HeadersListElement", Type = typeof(PivotHeadersControl))]
[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(PivotItem))]
[TemplatePart(Name = "PivotItemPresenter", Type = typeof(ItemsPresenter))]
public class LockablePivot : Pivot
{
	private struct HeaderAnimationInfo
	{
		public double opacity;

		public double originalX;

		public Microsoft.Phone.Controls.OpacityAnimator opacityAnimator;

		public Microsoft.Phone.Controls.TransformAnimator transformAnimator;

		public TranslateTransform transform;
	}

	private const string HeadersListElement = "HeadersListElement";

	private const string PivotItemPresenterElement = "PivotItemPresenter";

	internal const string ItemContainerStyleName = "ItemContainerStyle";

	private const double _animOffset = 20.0;

	private bool _isLocked;

	private bool _isUpdating;

	public static readonly DependencyProperty IsLockedProperty = DependencyProperty.Register("IsLocked", typeof(bool), typeof(LockablePivot), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsLockedPropertyChanged)));

	private PivotItem[] _savedItems;

	private HeaderAnimationInfo[] _animInfo;

	private PivotHeadersControl _header;

	private int _savedIndex;

	private static Duration _animTime = new Duration(TimeSpan.FromMilliseconds(200.0));

	public bool IsLocked
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsLockedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsLockedProperty, (object)value);
		}
	}

	private static void OnIsLockedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is LockablePivot lockablePivot)
		{
			lockablePivot.OnIsLockedChanged((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
	}

	public LockablePivot()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		base.SelectionChanged += new SelectionChangedEventHandler(OnSelectionChanged);
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		if (!_isUpdating)
		{
			if (_isLocked)
			{
				throw new InvalidOperationException("Pivot Items cannot be modified when locked");
			}
			_animInfo = null;
			base.OnItemsChanged(e);
		}
	}

	private PivotHeadersControl FindHeader(UIElement start)
	{
		UIElement val = null;
		int childrenCount = VisualTreeHelper.GetChildrenCount((DependencyObject)(object)start);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)start, i);
			UIElement val2 = (UIElement)(object)((child is UIElement) ? child : null);
			val = (UIElement)(object)((!(val2 is PivotHeadersControl)) ? FindHeader(val2) : ((PivotHeadersControl)(object)val2));
			if (val != null)
			{
				break;
			}
		}
		return val as PivotHeadersControl;
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		_animInfo = null;
	}

	private void OnIsLockedChanged(bool newValue)
	{
		_isLocked = newValue;
		_isUpdating = true;
		if (_isLocked)
		{
			_savedIndex = base.SelectedIndex;
			FadeOutHeaders();
			SaveAndRemoveItems();
		}
		else
		{
			RestoreItems();
			FadeInHeaders();
		}
		_isUpdating = false;
	}

	private void CreateAnimationInformation()
	{
		if (_animInfo != null)
		{
			return;
		}
		int count = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_header).Items).Count;
		_animInfo = new HeaderAnimationInfo[count - 1];
		int num = 0;
		foreach (PivotHeaderItem item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)_header).Items)
		{
			if (!item.IsSelected)
			{
				_animInfo[num].opacity = ((UIElement)item).Opacity;
				_animInfo[num].opacityAnimator = new Microsoft.Phone.Controls.OpacityAnimator((UIElement)(object)item);
				_animInfo[num].transform = Microsoft.Phone.Controls.TransformAnimator.GetTranslateTransform((UIElement)(object)item);
				_animInfo[num].transformAnimator = new Microsoft.Phone.Controls.TransformAnimator(_animInfo[num].transform);
				_animInfo[num].originalX = _animInfo[num].transform.X;
				num++;
			}
		}
	}

	private void SaveAndRemoveItems()
	{
		_savedItems = new PivotItem[((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count];
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).CopyTo((object[])_savedItems, 0);
		for (int num = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count - 1; num > _savedIndex; num--)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).RemoveAt(num);
		}
		for (int i = 0; i < _savedIndex; i++)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).RemoveAt(0);
		}
	}

	private void RestoreItems()
	{
		for (int i = 0; i < _savedIndex; i++)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Insert(i, (object)_savedItems[i]);
		}
		for (int j = _savedIndex + 1; j < _savedItems.Length; j++)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)_savedItems[j]);
		}
		_savedItems = null;
	}

	private void FadeOutHeaders()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (_header == null)
		{
			_header = FindHeader((UIElement)(object)this);
		}
		CreateAnimationInformation();
		HeaderAnimationInfo[] animInfo = _animInfo;
		for (int i = 0; i < animInfo.Length; i++)
		{
			HeaderAnimationInfo headerAnimationInfo = animInfo[i];
			headerAnimationInfo.opacityAnimator.GoTo(0.0, _animTime);
			headerAnimationInfo.transformAnimator.GoTo(20.0 + headerAnimationInfo.originalX, _animTime);
		}
	}

	private void FadeInHeaders()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		HeaderAnimationInfo[] animInfo = _animInfo;
		for (int i = 0; i < animInfo.Length; i++)
		{
			HeaderAnimationInfo headerAnimationInfo = animInfo[i];
			headerAnimationInfo.opacityAnimator.GoTo(headerAnimationInfo.opacity, _animTime);
			headerAnimationInfo.transformAnimator.GoTo(headerAnimationInfo.originalX, _animTime);
		}
	}
}
