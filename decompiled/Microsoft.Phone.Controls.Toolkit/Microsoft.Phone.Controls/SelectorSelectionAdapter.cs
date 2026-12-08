using System;
using System.Collections;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Microsoft.Phone.Controls;

public class SelectorSelectionAdapter : ISelectionAdapter
{
	private Selector _selector;

	private SelectionChangedEventHandler m_SelectionChanged;

	private RoutedEventHandler m_Commit;

	private RoutedEventHandler m_Cancel;

	private bool IgnoringSelectionChanged { get; set; }

	public Selector SelectorControl
	{
		get
		{
			return _selector;
		}
		set
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			if (_selector != null)
			{
				_selector.SelectionChanged -= new SelectionChangedEventHandler(OnSelectionChanged);
			}
			_selector = value;
			if (_selector != null)
			{
				_selector.SelectionChanged += new SelectionChangedEventHandler(OnSelectionChanged);
			}
		}
	}

	public object SelectedItem
	{
		get
		{
			if (SelectorControl != null)
			{
				return SelectorControl.SelectedItem;
			}
			return null;
		}
		set
		{
			IgnoringSelectionChanged = true;
			if (SelectorControl != null)
			{
				SelectorControl.SelectedItem = value;
			}
			if (value == null)
			{
				ResetScrollViewer();
			}
			IgnoringSelectionChanged = false;
		}
	}

	public IEnumerable ItemsSource
	{
		get
		{
			if (SelectorControl != null)
			{
				return ((ItemsControl)SelectorControl).ItemsSource;
			}
			return null;
		}
		set
		{
			if (SelectorControl != null)
			{
				((ItemsControl)SelectorControl).ItemsSource = value;
			}
		}
	}

	public event SelectionChangedEventHandler SelectionChanged
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SelectionChangedEventHandler val = this.m_SelectionChanged;
			SelectionChangedEventHandler val2;
			do
			{
				val2 = val;
				SelectionChangedEventHandler value2 = (SelectionChangedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_SelectionChanged, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SelectionChangedEventHandler val = this.m_SelectionChanged;
			SelectionChangedEventHandler val2;
			do
			{
				val2 = val;
				SelectionChangedEventHandler value2 = (SelectionChangedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_SelectionChanged, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedEventHandler Commit
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Commit;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Commit, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Commit;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Commit, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedEventHandler Cancel
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Cancel;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Cancel, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_Cancel;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Cancel, value2, val2);
			}
			while (val != val2);
		}
	}

	public SelectorSelectionAdapter()
	{
	}

	public SelectorSelectionAdapter(Selector selector)
	{
		SelectorControl = selector;
	}

	private void ResetScrollViewer()
	{
		if (SelectorControl != null)
		{
			ScrollViewer val = ((FrameworkElement)(object)SelectorControl).GetLogicalChildrenBreadthFirst().OfType<ScrollViewer>().FirstOrDefault();
			if (val != null)
			{
				val.ScrollToVerticalOffset(0.0);
			}
		}
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!IgnoringSelectionChanged)
		{
			SelectionChangedEventHandler selectionChanged = this.SelectionChanged;
			if (selectionChanged != null)
			{
				selectionChanged.Invoke(sender, e);
			}
			OnCommit();
		}
	}

	protected void SelectedIndexIncrement()
	{
		if (SelectorControl != null)
		{
			SelectorControl.SelectedIndex = ((SelectorControl.SelectedIndex + 1 >= ((PresentationFrameworkCollection<object>)(object)((ItemsControl)SelectorControl).Items).Count) ? (-1) : (SelectorControl.SelectedIndex + 1));
		}
	}

	protected void SelectedIndexDecrement()
	{
		if (SelectorControl != null)
		{
			int selectedIndex = SelectorControl.SelectedIndex;
			if (selectedIndex >= 0)
			{
				Selector selectorControl = SelectorControl;
				selectorControl.SelectedIndex -= 1;
			}
			else if (selectedIndex == -1)
			{
				SelectorControl.SelectedIndex = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)SelectorControl).Items).Count - 1;
			}
		}
	}

	public void HandleKeyDown(KeyEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		Key key = e.Key;
		if ((int)key != 3)
		{
			if ((int)key != 8)
			{
				switch (key - 15)
				{
				case 0:
					SelectedIndexDecrement();
					e.Handled = true;
					break;
				case 2:
					if ((1 & Keyboard.Modifiers) == 0)
					{
						SelectedIndexIncrement();
						e.Handled = true;
					}
					break;
				case 1:
					break;
				}
			}
			else
			{
				OnCancel();
				e.Handled = true;
			}
		}
		else
		{
			OnCommit();
			e.Handled = true;
		}
	}

	protected virtual void OnCommit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		OnCommit(this, new RoutedEventArgs());
	}

	private void OnCommit(object sender, RoutedEventArgs e)
	{
		RoutedEventHandler commit = this.Commit;
		if (commit != null)
		{
			commit.Invoke(sender, e);
		}
		AfterAdapterAction();
	}

	protected virtual void OnCancel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		OnCancel(this, new RoutedEventArgs());
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		RoutedEventHandler cancel = this.Cancel;
		if (cancel != null)
		{
			cancel.Invoke(sender, e);
		}
		AfterAdapterAction();
	}

	private void AfterAdapterAction()
	{
		IgnoringSelectionChanged = true;
		if (SelectorControl != null)
		{
			SelectorControl.SelectedItem = null;
			SelectorControl.SelectedIndex = -1;
		}
		IgnoringSelectionChanged = false;
	}

	public AutomationPeer CreateAutomationPeer()
	{
		if (_selector == null)
		{
			return null;
		}
		return FrameworkElementAutomationPeer.CreatePeerForElement((UIElement)(object)_selector);
	}
}
