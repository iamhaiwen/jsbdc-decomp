using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Phone.Controls.Properties;

namespace Microsoft.Phone.Controls;

public class WrapPanel : Panel
{
	private bool _ignorePropertyChange;

	public static readonly DependencyProperty ItemHeightProperty = DependencyProperty.Register("ItemHeight", typeof(double), typeof(WrapPanel), new PropertyMetadata((object)double.NaN, new PropertyChangedCallback(OnItemHeightOrWidthPropertyChanged)));

	public static readonly DependencyProperty ItemWidthProperty = DependencyProperty.Register("ItemWidth", typeof(double), typeof(WrapPanel), new PropertyMetadata((object)double.NaN, new PropertyChangedCallback(OnItemHeightOrWidthPropertyChanged)));

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(WrapPanel), new PropertyMetadata((object)(Orientation)1, new PropertyChangedCallback(OnOrientationPropertyChanged)));

	[TypeConverter(typeof(LengthConverter))]
	public double ItemHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ItemHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemHeightProperty, (object)value);
		}
	}

	[TypeConverter(typeof(LengthConverter))]
	public double ItemWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ItemWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemWidthProperty, (object)value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(OrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OrientationProperty, (object)value);
		}
	}

	private static void OnOrientationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		WrapPanel wrapPanel = (WrapPanel)(object)d;
		Orientation val = (Orientation)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		if (wrapPanel._ignorePropertyChange)
		{
			wrapPanel._ignorePropertyChange = false;
			return;
		}
		if ((int)val != 1 && (int)val != 0)
		{
			wrapPanel._ignorePropertyChange = true;
			((DependencyObject)wrapPanel).SetValue(OrientationProperty, (object)(Orientation)((DependencyPropertyChangedEventArgs)(ref e)).OldValue);
			string message = string.Format(CultureInfo.InvariantCulture, Microsoft.Phone.Controls.Properties.Resources.WrapPanel_OnOrientationPropertyChanged_InvalidValue, new object[1] { val });
			throw new ArgumentException(message, "value");
		}
		((UIElement)wrapPanel).InvalidateMeasure();
	}

	private static void OnItemHeightOrWidthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WrapPanel wrapPanel = (WrapPanel)(object)d;
		double num = (double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		if (wrapPanel._ignorePropertyChange)
		{
			wrapPanel._ignorePropertyChange = false;
			return;
		}
		if (!num.IsNaN() && (num <= 0.0 || double.IsPositiveInfinity(num)))
		{
			wrapPanel._ignorePropertyChange = true;
			((DependencyObject)wrapPanel).SetValue(((DependencyPropertyChangedEventArgs)(ref e)).Property, (object)(double)((DependencyPropertyChangedEventArgs)(ref e)).OldValue);
			string message = string.Format(CultureInfo.InvariantCulture, Microsoft.Phone.Controls.Properties.Resources.WrapPanel_OnItemHeightOrWidthPropertyChanged_InvalidValue, new object[1] { num });
			throw new ArgumentException(message, "value");
		}
		((UIElement)wrapPanel).InvalidateMeasure();
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		Orientation orientation = Orientation;
		OrientedSize orientedSize = new OrientedSize(orientation);
		OrientedSize orientedSize2 = new OrientedSize(orientation);
		OrientedSize orientedSize3 = new OrientedSize(orientation, ((Size)(ref constraint)).Width, ((Size)(ref constraint)).Height);
		double itemWidth = ItemWidth;
		double itemHeight = ItemHeight;
		bool flag = !itemWidth.IsNaN();
		bool flag2 = !itemHeight.IsNaN();
		Size val = default(Size);
		((Size)(ref val))._002Ector(flag ? itemWidth : ((Size)(ref constraint)).Width, flag2 ? itemHeight : ((Size)(ref constraint)).Height);
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item.Measure(val);
			double width;
			if (!flag)
			{
				Size desiredSize = item.DesiredSize;
				width = ((Size)(ref desiredSize)).Width;
			}
			else
			{
				width = itemWidth;
			}
			double height;
			if (!flag2)
			{
				Size desiredSize2 = item.DesiredSize;
				height = ((Size)(ref desiredSize2)).Height;
			}
			else
			{
				height = itemHeight;
			}
			OrientedSize orientedSize4 = new OrientedSize(orientation, width, height);
			if (NumericExtensions.IsGreaterThan(orientedSize.Direct + orientedSize4.Direct, orientedSize3.Direct))
			{
				orientedSize2.Direct = Math.Max(orientedSize.Direct, orientedSize2.Direct);
				orientedSize2.Indirect += orientedSize.Indirect;
				orientedSize = orientedSize4;
				if (NumericExtensions.IsGreaterThan(orientedSize4.Direct, orientedSize3.Direct))
				{
					orientedSize2.Direct = Math.Max(orientedSize4.Direct, orientedSize2.Direct);
					orientedSize2.Indirect += orientedSize4.Indirect;
					orientedSize = new OrientedSize(orientation);
				}
			}
			else
			{
				orientedSize.Direct += orientedSize4.Direct;
				orientedSize.Indirect = Math.Max(orientedSize.Indirect, orientedSize4.Indirect);
			}
		}
		orientedSize2.Direct = Math.Max(orientedSize.Direct, orientedSize2.Direct);
		orientedSize2.Indirect += orientedSize.Indirect;
		return new Size(orientedSize2.Width, orientedSize2.Height);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		Orientation orientation = Orientation;
		OrientedSize orientedSize = new OrientedSize(orientation);
		OrientedSize orientedSize2 = new OrientedSize(orientation, ((Size)(ref finalSize)).Width, ((Size)(ref finalSize)).Height);
		double itemWidth = ItemWidth;
		double itemHeight = ItemHeight;
		bool flag = !itemWidth.IsNaN();
		bool flag2 = !itemHeight.IsNaN();
		double num = 0.0;
		double? directDelta = (((int)orientation != 1) ? (flag2 ? new double?(itemHeight) : ((double?)null)) : (flag ? new double?(itemWidth) : ((double?)null)));
		UIElementCollection children = ((Panel)this).Children;
		int count = ((PresentationFrameworkCollection<UIElement>)(object)children).Count;
		int num2 = 0;
		for (int i = 0; i < count; i++)
		{
			UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)children)[i];
			double width;
			if (!flag)
			{
				Size desiredSize = val.DesiredSize;
				width = ((Size)(ref desiredSize)).Width;
			}
			else
			{
				width = itemWidth;
			}
			double height;
			if (!flag2)
			{
				Size desiredSize2 = val.DesiredSize;
				height = ((Size)(ref desiredSize2)).Height;
			}
			else
			{
				height = itemHeight;
			}
			OrientedSize orientedSize3 = new OrientedSize(orientation, width, height);
			if (NumericExtensions.IsGreaterThan(orientedSize.Direct + orientedSize3.Direct, orientedSize2.Direct))
			{
				ArrangeLine(num2, i, directDelta, num, orientedSize.Indirect);
				num += orientedSize.Indirect;
				orientedSize = orientedSize3;
				if (NumericExtensions.IsGreaterThan(orientedSize3.Direct, orientedSize2.Direct))
				{
					ArrangeLine(i, ++i, directDelta, num, orientedSize3.Indirect);
					num += orientedSize.Indirect;
					orientedSize = new OrientedSize(orientation);
				}
				num2 = i;
			}
			else
			{
				orientedSize.Direct += orientedSize3.Direct;
				orientedSize.Indirect = Math.Max(orientedSize.Indirect, orientedSize3.Indirect);
			}
		}
		if (num2 < count)
		{
			ArrangeLine(num2, count, directDelta, num, orientedSize.Indirect);
		}
		return finalSize;
	}

	private void ArrangeLine(int lineStart, int lineEnd, double? directDelta, double indirectOffset, double indirectGrowth)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		Orientation orientation = Orientation;
		bool flag = (int)orientation == 1;
		UIElementCollection children = ((Panel)this).Children;
		for (int i = lineStart; i < lineEnd; i++)
		{
			UIElement val = ((PresentationFrameworkCollection<UIElement>)(object)children)[i];
			Size desiredSize = val.DesiredSize;
			double width = ((Size)(ref desiredSize)).Width;
			Size desiredSize2 = val.DesiredSize;
			OrientedSize orientedSize = new OrientedSize(orientation, width, ((Size)(ref desiredSize2)).Height);
			double num2 = (directDelta.HasValue ? directDelta.Value : orientedSize.Direct);
			Rect val2 = (flag ? new Rect(num, indirectOffset, num2, indirectGrowth) : new Rect(indirectOffset, num, indirectGrowth, num2));
			val.Arrange(val2);
			num += num2;
		}
	}
}
