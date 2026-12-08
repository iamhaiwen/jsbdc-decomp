using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Coding4Fun.Phone.Controls;

public class MovementMonitor
{
	protected Rectangle Monitor;

	private double _xOffsetStartValue;

	private double _yOffsetStartValue;

	public event EventHandler<MovementMonitorEventArgs> Movement;

	public void MonitorControl(Panel panel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		Rectangle val = new Rectangle();
		((Shape)val).Fill = (Brush)new SolidColorBrush(Color.FromArgb((byte)0, (byte)0, (byte)0, (byte)0));
		Monitor = val;
		((DependencyObject)Monitor).SetValue(Grid.RowProperty, (object)2147483646);
		((DependencyObject)Monitor).SetValue(Grid.ColumnProperty, (object)2147483646);
		((UIElement)Monitor).ManipulationStarted += MonitorManipulationStarted;
		((UIElement)Monitor).ManipulationDelta += MonitorManipulationDelta;
		((PresentationFrameworkCollection<UIElement>)(object)panel.Children).Add((UIElement)(object)Monitor);
	}

	private void MonitorManipulationDelta(object sender, ManipulationDeltaEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (this.Movement != null)
		{
			EventHandler<MovementMonitorEventArgs> movement = this.Movement;
			MovementMonitorEventArgs e2 = new MovementMonitorEventArgs();
			double xOffsetStartValue = _xOffsetStartValue;
			Point translation = e.CumulativeManipulation.Translation;
			e2.X = xOffsetStartValue + ((Point)(ref translation)).X;
			double yOffsetStartValue = _yOffsetStartValue;
			Point translation2 = e.CumulativeManipulation.Translation;
			e2.Y = yOffsetStartValue + ((Point)(ref translation2)).Y;
			movement(this, e2);
		}
		e.Handled = true;
	}

	private void MonitorManipulationStarted(object sender, ManipulationStartedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Point manipulationOrigin = e.ManipulationOrigin;
		_xOffsetStartValue = ((Point)(ref manipulationOrigin)).X;
		Point manipulationOrigin2 = e.ManipulationOrigin;
		_yOffsetStartValue = ((Point)(ref manipulationOrigin2)).Y;
		if (this.Movement != null)
		{
			this.Movement(this, new MovementMonitorEventArgs
			{
				X = _xOffsetStartValue,
				Y = _yOffsetStartValue
			});
		}
		e.Handled = true;
	}
}
