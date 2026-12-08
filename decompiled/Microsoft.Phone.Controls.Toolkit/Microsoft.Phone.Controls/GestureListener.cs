using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Xna.Framework.Input.Touch;

namespace Microsoft.Phone.Controls;

public class GestureListener
{
	private static DispatcherTimer _timer;

	private static bool _isInTouch;

	private static List<UIElement> _elements;

	private static Point _gestureOrigin;

	private static bool _gestureOriginChanged;

	private static Orientation? _gestureOrientation;

	private static Point _cumulativeDelta;

	private static Point _cumulativeDelta2;

	private static Point _finalVelocity;

	private static Point _pinchOrigin;

	private static Point _pinchOrigin2;

	private static Point _lastSamplePosition;

	private static Point _lastSamplePosition2;

	private static bool _isPinching;

	private static bool _flicked;

	private static bool _isDragging;

	public event EventHandler<GestureEventArgs> GestureBegin;

	public event EventHandler<GestureEventArgs> GestureCompleted;

	public event EventHandler<GestureEventArgs> Tap;

	public event EventHandler<GestureEventArgs> DoubleTap;

	public event EventHandler<GestureEventArgs> Hold;

	public event EventHandler<DragStartedGestureEventArgs> DragStarted;

	public event EventHandler<DragDeltaGestureEventArgs> DragDelta;

	public event EventHandler<DragCompletedGestureEventArgs> DragCompleted;

	public event EventHandler<FlickGestureEventArgs> Flick;

	public event EventHandler<PinchStartedGestureEventArgs> PinchStarted;

	public event EventHandler<PinchGestureEventArgs> PinchDelta;

	public event EventHandler<PinchGestureEventArgs> PinchCompleted;

	static GestureListener()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		Touch.FrameReported += new TouchFrameEventHandler(OnTouchFrameReported);
		TouchPanel.EnabledGestures = (GestureType)999;
		DispatcherTimer val = new DispatcherTimer();
		val.Interval = TimeSpan.FromMilliseconds(100.0);
		_timer = val;
		_timer.Tick += OnTimerTick;
	}

	private static void OnTouchFrameReported(object sender, TouchFrameEventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		Point position = default(Point);
		((Point)(ref position))._002Ector(0.0, 0.0);
		foreach (TouchPoint item in (PresentationFrameworkCollection<TouchPoint>)(object)e.GetTouchPoints((UIElement)null))
		{
			if ((int)item.Action != 3)
			{
				position = item.Position;
				flag = true;
				break;
			}
		}
		if (!_isInTouch && flag)
		{
			_gestureOrigin = position;
			TouchStart();
		}
		else if (_isInTouch && !flag)
		{
			TouchComplete();
		}
		else if (_isInTouch)
		{
			TouchDelta();
		}
		else
		{
			TouchStart();
		}
		_isInTouch = flag;
	}

	private static void TouchStart()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		double num = (((Point)(ref _cumulativeDelta2)).Y = 0.0);
		double num3 = (((Point)(ref _cumulativeDelta2)).X = num);
		double x = (((Point)(ref _cumulativeDelta)).Y = num3);
		((Point)(ref _cumulativeDelta)).X = x;
		double x2 = (((Point)(ref _finalVelocity)).Y = 0.0);
		((Point)(ref _finalVelocity)).X = x2;
		_isDragging = (_flicked = false);
		_elements = new List<UIElement>(VisualTreeHelper.FindElementsInHostCoordinates(_gestureOrigin, Application.Current.RootVisual));
		_gestureOriginChanged = false;
		RaiseGestureEvent((GestureListener helper) => helper.GestureBegin, () => new GestureEventArgs(_gestureOrigin, _gestureOrigin), releaseMouseCapture: false);
		ProcessTouchPanelEvents();
		_timer.Start();
	}

	private static void TouchDelta()
	{
		ProcessTouchPanelEvents();
	}

	private static void TouchComplete()
	{
		ProcessTouchPanelEvents();
		RaiseGestureEvent((GestureListener helper) => helper.GestureCompleted, () => new GestureEventArgs(_gestureOrigin, _lastSamplePosition), releaseMouseCapture: false);
		_elements = null;
		_gestureOrientation = null;
		_timer.Stop();
	}

	private static void OnTimerTick(object sender, EventArgs e)
	{
		ProcessTouchPanelEvents();
	}

	private static void ProcessTouchPanelEvents()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Invalid comparison between Unknown and I4
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Invalid comparison between Unknown and I4
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected I4, but got Unknown
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Invalid comparison between Unknown and I4
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Invalid comparison between Unknown and I4
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Invalid comparison between Unknown and I4
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Invalid comparison between Unknown and I4
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		Point delta = default(Point);
		ref Point reference = ref delta;
		reference = new Point(0.0, 0.0);
		GeneralTransform deltaTransform = null;
		while (TouchPanel.IsGestureAvailable)
		{
			GestureSample val = TouchPanel.ReadGesture();
			Point samplePosition = ((GestureSample)(ref val)).Position.ToPoint();
			Point samplePosition2 = ((GestureSample)(ref val)).Position2.ToPoint();
			Point sampleDelta = ((GestureSample)(ref val)).Delta.ToPoint();
			GetTranslatedDelta(ref deltaTransform, ref sampleDelta, ref _cumulativeDelta, (int)((GestureSample)(ref val)).GestureType != 128);
			Point sampleDelta2 = ((GestureSample)(ref val)).Delta2.ToPoint();
			GetTranslatedDelta(ref deltaTransform, ref sampleDelta2, ref _cumulativeDelta2, (int)((GestureSample)(ref val)).GestureType != 128);
			if (_elements == null || _gestureOriginChanged)
			{
				_gestureOrigin = samplePosition;
				_elements = new List<UIElement>(VisualTreeHelper.FindElementsInHostCoordinates(_gestureOrigin, Application.Current.RootVisual));
				_gestureOriginChanged = false;
			}
			if (!_gestureOrientation.HasValue && (((Point)(ref sampleDelta)).X != 0.0 || ((Point)(ref sampleDelta)).Y != 0.0))
			{
				_gestureOrientation = (Orientation)((Math.Abs(((Point)(ref sampleDelta)).X) >= Math.Abs(((Point)(ref sampleDelta)).Y)) ? 1 : 0);
			}
			GestureType gestureType = ((GestureSample)(ref val)).GestureType;
			if ((int)gestureType <= 64)
			{
				switch (gestureType - 1)
				{
				case 0:
					RaiseGestureEvent((GestureListener helper) => helper.Tap, () => new GestureEventArgs(_gestureOrigin, samplePosition), releaseMouseCapture: false);
					continue;
				case 1:
					RaiseGestureEvent((GestureListener helper) => helper.DoubleTap, () => new GestureEventArgs(_gestureOrigin, samplePosition), releaseMouseCapture: false);
					continue;
				case 3:
					RaiseGestureEvent((GestureListener helper) => helper.Hold, () => new GestureEventArgs(_gestureOrigin, samplePosition), releaseMouseCapture: false);
					continue;
				case 2:
					continue;
				}
				if ((int)gestureType != 32)
				{
					if ((int)gestureType != 64)
					{
						continue;
					}
					if (!_isPinching)
					{
						_isPinching = true;
						_pinchOrigin = samplePosition;
						_pinchOrigin2 = samplePosition2;
						RaiseGestureEvent((GestureListener helper) => helper.PinchStarted, () => new PinchStartedGestureEventArgs(_pinchOrigin, _pinchOrigin2, _pinchOrigin, _pinchOrigin2), releaseMouseCapture: true);
					}
					_lastSamplePosition = samplePosition;
					_lastSamplePosition2 = samplePosition2;
					RaiseGestureEvent((GestureListener helper) => helper.PinchDelta, () => new PinchGestureEventArgs(_pinchOrigin, _pinchOrigin2, samplePosition, samplePosition2), releaseMouseCapture: false);
					continue;
				}
				if (((Point)(ref sampleDelta)).X == 0.0 && ((Point)(ref sampleDelta)).Y == 0.0)
				{
					continue;
				}
				if (!_isDragging)
				{
					RaiseGestureEvent((GestureListener helper) => helper.DragStarted, () => new DragStartedGestureEventArgs(_gestureOrigin, _gestureOrientation.Value), releaseMouseCapture: true);
					_isDragging = true;
				}
				ref Point reference2 = ref delta;
				((Point)(ref reference2)).X = ((Point)(ref reference2)).X + ((Point)(ref sampleDelta)).X;
				ref Point reference3 = ref delta;
				((Point)(ref reference3)).Y = ((Point)(ref reference3)).Y + ((Point)(ref sampleDelta)).Y;
				_lastSamplePosition = samplePosition;
			}
			else if ((int)gestureType != 128)
			{
				if ((int)gestureType != 256)
				{
					if ((int)gestureType == 512)
					{
						_isPinching = false;
						RaiseGestureEvent((GestureListener helper) => helper.PinchCompleted, () => new PinchGestureEventArgs(_pinchOrigin, _pinchOrigin2, _lastSamplePosition, _lastSamplePosition2), releaseMouseCapture: false);
						double num = (((Point)(ref _cumulativeDelta2)).Y = 0.0);
						double num3 = (((Point)(ref _cumulativeDelta2)).X = num);
						double x = (((Point)(ref _cumulativeDelta)).Y = num3);
						((Point)(ref _cumulativeDelta)).X = x;
						_gestureOriginChanged = true;
					}
					continue;
				}
				if (!_flicked && (((Point)(ref delta)).X != 0.0 || ((Point)(ref delta)).Y != 0.0))
				{
					RaiseGestureEvent((GestureListener helper) => helper.DragDelta, () => new DragDeltaGestureEventArgs(_gestureOrigin, samplePosition, delta, _gestureOrientation.Value), releaseMouseCapture: false);
					ref Point reference4 = ref delta;
					double x2 = (((Point)(ref delta)).Y = 0.0);
					((Point)(ref reference4)).X = x2;
				}
				if (_isDragging)
				{
					RaiseGestureEvent((GestureListener helper) => helper.DragCompleted, () => new DragCompletedGestureEventArgs(_gestureOrigin, _lastSamplePosition, _cumulativeDelta, _gestureOrientation.Value, _finalVelocity), releaseMouseCapture: false);
					ref Point reference5 = ref delta;
					double x3 = (((Point)(ref delta)).Y = 0.0);
					((Point)(ref reference5)).X = x3;
				}
				double x4 = (((Point)(ref _cumulativeDelta)).Y = 0.0);
				((Point)(ref _cumulativeDelta)).X = x4;
				_flicked = (_isDragging = false);
				_gestureOriginChanged = true;
			}
			else
			{
				_flicked = true;
				_finalVelocity = sampleDelta;
				RaiseGestureEvent((GestureListener helper) => helper.Flick, () => new FlickGestureEventArgs(_gestureOrigin, sampleDelta), releaseMouseCapture: true);
			}
		}
		if (!_flicked && (((Point)(ref delta)).X != 0.0 || ((Point)(ref delta)).Y != 0.0))
		{
			RaiseGestureEvent((GestureListener helper) => helper.DragDelta, () => new DragDeltaGestureEventArgs(_gestureOrigin, _lastSamplePosition, delta, _gestureOrientation.Value), releaseMouseCapture: false);
		}
	}

	private static void GetTranslatedDelta(ref GeneralTransform deltaTransform, ref Point sampleDelta, ref Point cumulativeDelta, bool addToCumulative)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (((Point)(ref sampleDelta)).X == 0.0 && ((Point)(ref sampleDelta)).Y == 0.0)
		{
			return;
		}
		if (deltaTransform == null && Application.Current.RootVisual != null)
		{
			deltaTransform = GetInverseRootTransformNoOffset();
		}
		if (deltaTransform != null)
		{
			sampleDelta = deltaTransform.Transform(sampleDelta);
			if (addToCumulative)
			{
				((Point)(ref cumulativeDelta)).X = ((Point)(ref cumulativeDelta)).X + ((Point)(ref sampleDelta)).X;
				((Point)(ref cumulativeDelta)).Y = ((Point)(ref cumulativeDelta)).Y + ((Point)(ref sampleDelta)).Y;
			}
		}
	}

	private static GeneralTransform GetInverseRootTransformNoOffset()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform inverse = Application.Current.RootVisual.TransformToVisual((UIElement)null).Inverse;
		MatrixTransform val = (MatrixTransform)(object)((inverse is MatrixTransform) ? inverse : null);
		if (val != null)
		{
			Matrix matrix = val.Matrix;
			double offsetX = (((Matrix)(ref matrix)).OffsetY = 0.0);
			((Matrix)(ref matrix)).OffsetX = offsetX;
			val.Matrix = matrix;
		}
		return inverse;
	}

	private static void RaiseGestureEvent<T>(Func<GestureListener, EventHandler<T>> eventGetter, Func<T> argsGetter, bool releaseMouseCapture) where T : GestureEventArgs
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		T args = null;
		FrameworkElement originalSource = null;
		bool flag = false;
		foreach (FrameworkElement element in _elements)
		{
			FrameworkElement val = element;
			if (releaseMouseCapture)
			{
				((UIElement)val).ReleaseMouseCapture();
			}
			if (flag)
			{
				continue;
			}
			if (originalSource == null)
			{
				originalSource = val;
			}
			GestureListener gestureListenerInternal = GestureService.GetGestureListenerInternal((DependencyObject)(object)val, createIfMissing: false);
			if (gestureListenerInternal != null)
			{
				Microsoft.Phone.Controls.SafeRaise.Raise(eventGetter(gestureListenerInternal), val, delegate
				{
					if (args == null)
					{
						args = argsGetter();
						ref T reference = ref args;
						FrameworkElement originalSource2 = originalSource;
						reference.OriginalSource = originalSource2;
					}
					return args;
				});
			}
			if (args != null && args.Handled)
			{
				flag = true;
			}
		}
	}
}
