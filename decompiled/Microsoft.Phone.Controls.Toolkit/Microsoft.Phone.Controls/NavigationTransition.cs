using System;
using System.Threading;
using System.Windows;

namespace Microsoft.Phone.Controls;

public class NavigationTransition : DependencyObject
{
	public static readonly DependencyProperty BackwardProperty = DependencyProperty.Register("Backward", typeof(TransitionElement), typeof(NavigationTransition), (PropertyMetadata)null);

	public static readonly DependencyProperty ForwardProperty = DependencyProperty.Register("Forward", typeof(TransitionElement), typeof(NavigationTransition), (PropertyMetadata)null);

	private RoutedEventHandler m_BeginTransition;

	private RoutedEventHandler m_EndTransition;

	public TransitionElement Backward
	{
		get
		{
			return (TransitionElement)((DependencyObject)this).GetValue(BackwardProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BackwardProperty, (object)value);
		}
	}

	public TransitionElement Forward
	{
		get
		{
			return (TransitionElement)((DependencyObject)this).GetValue(ForwardProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ForwardProperty, (object)value);
		}
	}

	public event RoutedEventHandler BeginTransition
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_BeginTransition;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_BeginTransition, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_BeginTransition;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_BeginTransition, value2, val2);
			}
			while (val != val2);
		}
	}

	public event RoutedEventHandler EndTransition
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_EndTransition;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_EndTransition, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			RoutedEventHandler val = this.m_EndTransition;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_EndTransition, value2, val2);
			}
			while (val != val2);
		}
	}

	internal void OnBeginTransition()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		if (this.BeginTransition != null)
		{
			this.BeginTransition.Invoke((object)this, new RoutedEventArgs());
		}
	}

	internal void OnEndTransition()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		if (this.EndTransition != null)
		{
			this.EndTransition.Invoke((object)this, new RoutedEventArgs());
		}
	}
}
