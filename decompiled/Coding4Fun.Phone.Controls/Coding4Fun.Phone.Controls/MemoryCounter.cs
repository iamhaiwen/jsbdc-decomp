using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Phone.Info;

namespace Coding4Fun.Phone.Controls;

public class MemoryCounter : Control
{
	private const float ByteToMega = 1048576f;

	private readonly DispatcherTimer _timer;

	private bool _threwException;

	public static readonly DependencyProperty UpdateIntervalProperty = DependencyProperty.Register("UpdateInterval", typeof(int), typeof(MemoryCounter), new PropertyMetadata((object)1000, new PropertyChangedCallback(OnUpdateIntervalChanged)));

	public static readonly DependencyProperty CurrentMemoryProperty = DependencyProperty.Register("CurrentMemory", typeof(string), typeof(MemoryCounter), new PropertyMetadata((object)"0"));

	public static readonly DependencyProperty PeakMemoryProperty = DependencyProperty.Register("PeakMemory", typeof(string), typeof(MemoryCounter), new PropertyMetadata((object)"0"));

	public int UpdateInterval
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(UpdateIntervalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UpdateIntervalProperty, (object)value);
		}
	}

	public string CurrentMemory
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(CurrentMemoryProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CurrentMemoryProperty, (object)value);
		}
	}

	public string PeakMemory
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(PeakMemoryProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PeakMemoryProperty, (object)value);
		}
	}

	public MemoryCounter()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (Debugger.IsAttached)
		{
			((Control)this).DefaultStyleKey = typeof(MemoryCounter);
			((FrameworkElement)this).DataContext = this;
			DispatcherTimer val = new DispatcherTimer();
			val.Interval = TimeSpan.FromMilliseconds(UpdateInterval);
			_timer = val;
			_timer.Tick += timer_Tick;
			_timer.Start();
		}
		else
		{
			((UIElement)this).Visibility = (Visibility)1;
		}
	}

	private static void OnUpdateIntervalChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		if (Debugger.IsAttached)
		{
			MemoryCounter memoryCounter = (MemoryCounter)(object)o;
			if (memoryCounter != null && memoryCounter._timer != null)
			{
				memoryCounter._timer.Interval = TimeSpan.FromMilliseconds((int)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
			}
		}
	}

	private void timer_Tick(object sender, EventArgs e)
	{
		if (Debugger.IsAttached || _threwException)
		{
			try
			{
				CurrentMemory = ((float)DeviceStatus.ApplicationCurrentMemoryUsage / 1048576f).ToString("#.00");
				PeakMemory = ((float)DeviceStatus.ApplicationPeakMemoryUsage / 1048576f).ToString("#.00");
			}
			catch (Exception)
			{
				_threwException = true;
				_timer.Stop();
			}
		}
	}
}
