using System;
using System.Collections.Specialized;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Phone.Controls.Primitives;

namespace Microsoft.Phone.Controls;

[TemplateVisualState(Name = "Disabled", GroupName = "CommonStates")]
[TemplateVisualState(Name = "Unfocused", GroupName = "FocusStates")]
[TemplateVisualState(Name = "Focused", GroupName = "FocusStates")]
[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(MenuItem))]
[TemplateVisualState(Name = "Normal", GroupName = "CommonStates")]
public class MenuItem : HeaderedItemsControl
{
	private RoutedEventHandler m_Click;

	private bool _isFocused;

	public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(MenuItem), new PropertyMetadata((object)null, new PropertyChangedCallback(OnCommandChanged)));

	public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(MenuItem), new PropertyMetadata((object)null, new PropertyChangedCallback(OnCommandParameterChanged)));

	internal MenuBase ParentMenuBase { get; set; }

	public ICommand Command
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(CommandProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CommandProperty, (object)value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return ((DependencyObject)this).GetValue(CommandParameterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CommandParameterProperty, value);
		}
	}

	public event RoutedEventHandler Click
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Click;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Click, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Click;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Click, value2, val2);
			}
			while (val != val2);
		}
	}

	private static void OnCommandChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((MenuItem)(object)o).OnCommandChanged((ICommand)((DependencyPropertyChangedEventArgs)(ref e)).OldValue, (ICommand)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
	}

	private void OnCommandChanged(ICommand oldValue, ICommand newValue)
	{
		if (oldValue != null)
		{
			oldValue.CanExecuteChanged -= OnCanExecuteChanged;
		}
		if (newValue != null)
		{
			newValue.CanExecuteChanged += OnCanExecuteChanged;
		}
		UpdateIsEnabled(changeVisualState: true);
	}

	private static void OnCommandParameterChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		((MenuItem)(object)o).OnCommandParameterChanged();
	}

	private void OnCommandParameterChanged()
	{
		UpdateIsEnabled(changeVisualState: true);
	}

	public MenuItem()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(MenuItem);
		((Control)this).IsEnabledChanged += new DependencyPropertyChangedEventHandler(OnIsEnabledChanged);
		((DependencyObject)this).SetValue(TiltEffect.IsTiltEnabledProperty, (object)true);
		((FrameworkElement)this).Loaded += new RoutedEventHandler(OnLoaded);
		UpdateIsEnabled(changeVisualState: false);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ChangeVisualState(useTransitions: false);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		((Control)this).OnGotFocus(e);
		_isFocused = true;
		ChangeVisualState(useTransitions: true);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		((Control)this).OnLostFocus(e);
		_isFocused = false;
		ChangeVisualState(useTransitions: true);
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		((Control)this).OnMouseEnter(e);
		((Control)this).Focus();
		ChangeVisualState(useTransitions: true);
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		((Control)this).OnMouseLeave(e);
		if (ParentMenuBase != null)
		{
			((Control)ParentMenuBase).Focus();
		}
		ChangeVisualState(useTransitions: true);
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (!e.Handled)
		{
			OnClick();
			e.Handled = true;
		}
		((Control)this).OnMouseLeftButtonUp(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between I4 and Unknown
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (!e.Handled && 3 == (int)e.Key)
		{
			OnClick();
			e.Handled = true;
		}
		((Control)this).OnKeyDown(e);
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnClick()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (ParentMenuBase is ContextMenu contextMenu)
		{
			contextMenu.ChildMenuItemClicked();
		}
		RoutedEventHandler click = this.Click;
		if (click != null)
		{
			click.Invoke((object)this, new RoutedEventArgs());
		}
		if (Command != null && Command.CanExecute(CommandParameter))
		{
			Command.Execute(CommandParameter);
		}
	}

	private void OnCanExecuteChanged(object sender, EventArgs e)
	{
		UpdateIsEnabled(changeVisualState: true);
	}

	private void UpdateIsEnabled(bool changeVisualState)
	{
		((Control)this).IsEnabled = Command == null || Command.CanExecute(CommandParameter);
		if (changeVisualState)
		{
			ChangeVisualState(useTransitions: true);
		}
	}

	private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		ChangeVisualState(useTransitions: true);
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		ChangeVisualState(useTransitions: false);
	}

	protected virtual void ChangeVisualState(bool useTransitions)
	{
		if (!((Control)this).IsEnabled)
		{
			VisualStateManager.GoToState((Control)(object)this, "Disabled", useTransitions);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Normal", useTransitions);
		}
		if (_isFocused && ((Control)this).IsEnabled)
		{
			VisualStateManager.GoToState((Control)(object)this, "Focused", useTransitions);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Unfocused", useTransitions);
		}
	}
}
