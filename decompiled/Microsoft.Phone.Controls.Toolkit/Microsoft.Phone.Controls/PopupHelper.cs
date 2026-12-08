using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Microsoft.Phone.Controls;

internal class PopupHelper
{
	private const double PopupOffset = 2.0;

	private bool _hasControlLoaded;

	public bool UsesClosingVisualState { get; private set; }

	private Control Parent { get; set; }

	private Canvas OutsidePopupCanvas { get; set; }

	private Canvas PopupChildCanvas { get; set; }

	public double MaxDropDownHeight { get; set; }

	public Popup Popup { get; private set; }

	public bool IsOpen
	{
		get
		{
			return Popup.IsOpen;
		}
		set
		{
			Popup.IsOpen = value;
		}
	}

	private FrameworkElement PopupChild { get; set; }

	public event EventHandler Closed;

	public event EventHandler FocusChanged;

	public event EventHandler UpdateVisualStates;

	public PopupHelper(Control parent)
	{
		Parent = parent;
	}

	public PopupHelper(Control parent, Popup popup)
		: this(parent)
	{
		Popup = popup;
	}

	private MatrixTransform GetControlMatrixTransform()
	{
		try
		{
			GeneralTransform obj = ((UIElement)Parent).TransformToVisual((UIElement)null);
			return (MatrixTransform)(object)((obj is MatrixTransform) ? obj : null);
		}
		catch
		{
			OnClosed(EventArgs.Empty);
			return null;
		}
	}

	private static Point MatrixTransformPoint(MatrixTransform matrixTransform, Thickness margin)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Matrix matrix = matrixTransform.Matrix;
		double num = ((Matrix)(ref matrix)).OffsetX + ((Thickness)(ref margin)).Left;
		Matrix matrix2 = matrixTransform.Matrix;
		double num2 = ((Matrix)(ref matrix2)).OffsetY + ((Thickness)(ref margin)).Top;
		return new Point(num, num2);
	}

	private Size GetControlSize(Thickness margin, Size? finalSize)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		double num;
		if (!finalSize.HasValue)
		{
			num = ((FrameworkElement)Parent).ActualWidth;
		}
		else
		{
			Size value = finalSize.Value;
			num = ((Size)(ref value)).Width;
		}
		double num2 = num - ((Thickness)(ref margin)).Left - ((Thickness)(ref margin)).Right;
		double num3;
		if (!finalSize.HasValue)
		{
			num3 = ((FrameworkElement)Parent).ActualHeight;
		}
		else
		{
			Size value2 = finalSize.Value;
			num3 = ((Size)(ref value2)).Height;
		}
		double num4 = num3 - ((Thickness)(ref margin)).Top - ((Thickness)(ref margin)).Bottom;
		return new Size(num2, num4);
	}

	private Thickness GetMargin()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Thickness? val = ((FrameworkElement)Popup).Resources[(object)"PhoneTouchTargetOverhang"] as Thickness?;
		if (val.HasValue)
		{
			return val.Value;
		}
		return new Thickness(0.0);
	}

	private static bool IsChildAbove(Size displaySize, Size controlSize, Point controlOffset)
	{
		double y = ((Point)(ref controlOffset)).Y;
		double num = ((Size)(ref displaySize)).Height - ((Size)(ref controlSize)).Height - y;
		return y > num;
	}

	private static double Min0(double x, double y)
	{
		return Math.Max(Math.Min(x, y), 0.0);
	}

	private Size AboveChildSize(Size controlSize, Point controlPoint)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		double width = ((Size)(ref controlSize)).Width;
		double x = ((Point)(ref controlPoint)).Y - 2.0;
		double maxDropDownHeight = MaxDropDownHeight;
		double num = Min0(x, maxDropDownHeight);
		return new Size(width, num);
	}

	private Size BelowChildSize(Size displaySize, Size controlSize, Point controlPoint)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		double width = ((Size)(ref controlSize)).Width;
		double x = ((Size)(ref displaySize)).Height - ((Size)(ref controlSize)).Height - ((Point)(ref controlPoint)).Y - 2.0;
		double maxDropDownHeight = MaxDropDownHeight;
		double num = Min0(x, maxDropDownHeight);
		return new Size(width, num);
	}

	private Point AboveChildPoint(Thickness margin)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		double left = ((Thickness)(ref margin)).Left;
		double num = ((Thickness)(ref margin)).Top - PopupChild.ActualHeight - 2.0;
		return new Point(left, num);
	}

	private static Point BelowChildPoint(Thickness margin, Size controlSize)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		double left = ((Thickness)(ref margin)).Left;
		double num = ((Thickness)(ref margin)).Top + ((Size)(ref controlSize)).Height + 2.0;
		return new Point(left, num);
	}

	public void Arrange(Size? finalSize)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		if (Popup == null || PopupChild == null || Application.Current == null || OutsidePopupCanvas == null || Application.Current.Host == null || Application.Current.Host.Content == null || !PhoneHelper.TryGetPhoneApplicationFrame(out var phoneApplicationFrame))
		{
			return;
		}
		Size usefulSize = phoneApplicationFrame.GetUsefulSize();
		Thickness margin = GetMargin();
		Size controlSize = GetControlSize(margin, finalSize);
		MatrixTransform controlMatrixTransform = GetControlMatrixTransform();
		if (controlMatrixTransform != null)
		{
			Point val = MatrixTransformPoint(controlMatrixTransform, margin);
			Size sipUncoveredSize = phoneApplicationFrame.GetSipUncoveredSize();
			bool flag = IsChildAbove(sipUncoveredSize, controlSize, val);
			Size val2 = (flag ? AboveChildSize(controlSize, val) : BelowChildSize(sipUncoveredSize, controlSize, val));
			if (((Size)(ref usefulSize)).Width != 0.0 && ((Size)(ref usefulSize)).Height != 0.0 && ((Size)(ref val2)).Height != 0.0)
			{
				Point val3 = (flag ? AboveChildPoint(margin) : BelowChildPoint(margin, controlSize));
				Popup.HorizontalOffset = 0.0;
				Popup.VerticalOffset = 0.0;
				FrameworkElement popupChild = PopupChild;
				FrameworkElement popupChild2 = PopupChild;
				double num = (PopupChild.MinWidth = ((Size)(ref controlSize)).Width);
				double width2 = (popupChild2.MaxWidth = num);
				popupChild.Width = width2;
				PopupChild.MinHeight = 0.0;
				PopupChild.MaxHeight = ((Size)(ref val2)).Height;
				PopupChild.HorizontalAlignment = (HorizontalAlignment)0;
				PopupChild.VerticalAlignment = (VerticalAlignment)0;
				Canvas.SetLeft((UIElement)(object)PopupChild, ((Point)(ref val3)).X);
				Canvas.SetTop((UIElement)(object)PopupChild, ((Point)(ref val3)).Y);
				((FrameworkElement)OutsidePopupCanvas).Width = ((Size)(ref controlSize)).Width;
				((FrameworkElement)OutsidePopupCanvas).Height = ((Size)(ref usefulSize)).Height;
				Matrix matrix = controlMatrixTransform.Matrix;
				matrix.Invert(out var outputMatrix);
				controlMatrixTransform.Matrix = outputMatrix;
				((UIElement)OutsidePopupCanvas).RenderTransform = (Transform)(object)controlMatrixTransform;
			}
		}
	}

	private void OnClosed(EventArgs e)
	{
		this.Closed?.Invoke(this, e);
	}

	private void OnPopupClosedStateChanged(object sender, VisualStateChangedEventArgs e)
	{
		if (e != null && e.NewState != null && e.NewState.Name == "PopupClosed")
		{
			if (Popup != null)
			{
				Popup.IsOpen = false;
			}
			OnClosed(EventArgs.Empty);
		}
	}

	public void BeforeOnApplyTemplate()
	{
		if (UsesClosingVisualState)
		{
			VisualStateGroup val = VisualStates.TryGetVisualStateGroup((DependencyObject)(object)Parent, "PopupStates");
			if (val != null)
			{
				val.CurrentStateChanged -= OnPopupClosedStateChanged;
				UsesClosingVisualState = false;
			}
		}
		if (Popup != null)
		{
			Popup.Closed -= Popup_Closed;
		}
	}

	public void AfterOnApplyTemplate()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		if (Popup != null)
		{
			Popup.Closed += Popup_Closed;
		}
		VisualStateGroup val = VisualStates.TryGetVisualStateGroup((DependencyObject)(object)Parent, "PopupStates");
		if (val != null)
		{
			val.CurrentStateChanged += OnPopupClosedStateChanged;
			UsesClosingVisualState = true;
		}
		if (Popup != null)
		{
			UIElement child = Popup.Child;
			PopupChild = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
			if (PopupChild != null && !_hasControlLoaded)
			{
				_hasControlLoaded = true;
				PopupChildCanvas = new Canvas();
				Popup.Child = (UIElement)(object)PopupChildCanvas;
				OutsidePopupCanvas = new Canvas();
				((Panel)OutsidePopupCanvas).Background = (Brush)new SolidColorBrush(Colors.Transparent);
				((UIElement)OutsidePopupCanvas).MouseLeftButtonDown += new MouseButtonEventHandler(OutsidePopup_MouseLeftButtonDown);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)PopupChildCanvas).Children).Add((UIElement)(object)OutsidePopupCanvas);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)PopupChildCanvas).Children).Add((UIElement)(object)PopupChild);
				((UIElement)PopupChild).GotFocus += new RoutedEventHandler(PopupChild_GotFocus);
				((UIElement)PopupChild).LostFocus += new RoutedEventHandler(PopupChild_LostFocus);
				((UIElement)PopupChild).MouseEnter += new MouseEventHandler(PopupChild_MouseEnter);
				((UIElement)PopupChild).MouseLeave += new MouseEventHandler(PopupChild_MouseLeave);
				PopupChild.SizeChanged += new SizeChangedEventHandler(PopupChild_SizeChanged);
			}
		}
	}

	private void PopupChild_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		Arrange(null);
	}

	private void OutsidePopup_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (Popup != null)
		{
			Popup.IsOpen = false;
		}
	}

	private void Popup_Closed(object sender, EventArgs e)
	{
		OnClosed(EventArgs.Empty);
	}

	private void OnFocusChanged(EventArgs e)
	{
		this.FocusChanged?.Invoke(this, e);
	}

	private void OnUpdateVisualStates(EventArgs e)
	{
		this.UpdateVisualStates?.Invoke(this, e);
	}

	private void PopupChild_GotFocus(object sender, RoutedEventArgs e)
	{
		OnFocusChanged(EventArgs.Empty);
	}

	private void PopupChild_LostFocus(object sender, RoutedEventArgs e)
	{
		OnFocusChanged(EventArgs.Empty);
	}

	private void PopupChild_MouseEnter(object sender, MouseEventArgs e)
	{
		OnUpdateVisualStates(EventArgs.Empty);
	}

	private void PopupChild_MouseLeave(object sender, MouseEventArgs e)
	{
		OnUpdateVisualStates(EventArgs.Empty);
	}
}
