using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Microsoft.Phone.Controls.Primitives;

public class RelativeAnimatingContentControl : ContentControl
{
	private enum DoubleAnimationDimension
	{
		Width,
		Height
	}

	private abstract class AnimationValueAdapter
	{
		public DoubleAnimationDimension Dimension { get; private set; }

		public AnimationValueAdapter(DoubleAnimationDimension dimension)
		{
			Dimension = dimension;
		}

		public abstract void UpdateWithNewDimension(double width, double height);
	}

	private abstract class GeneralAnimationValueAdapter<T> : AnimationValueAdapter
	{
		private double _ratio;

		protected T Instance { get; set; }

		protected double InitialValue { get; private set; }

		protected abstract double GetValue();

		protected abstract void SetValue(double newValue);

		public GeneralAnimationValueAdapter(DoubleAnimationDimension d, T instance)
			: base(d)
		{
			Instance = instance;
			InitialValue = StripMagicNumberOff(GetValue());
			_ratio = InitialValue / 100.0;
		}

		public double StripMagicNumberOff(double number)
		{
			if (base.Dimension != DoubleAnimationDimension.Width)
			{
				return number - 0.2;
			}
			return number - 0.1;
		}

		public static DoubleAnimationDimension? GetDimensionFromMagicNumber(double number)
		{
			double num = Math.Round(number);
			double num2 = Math.Abs(number - num);
			if (num2 >= 0.09999100000000001 && num2 <= 0.100009)
			{
				return DoubleAnimationDimension.Width;
			}
			if (num2 >= 0.199991 && num2 <= 0.20000900000000002)
			{
				return DoubleAnimationDimension.Height;
			}
			return null;
		}

		public override void UpdateWithNewDimension(double width, double height)
		{
			double sizeToUse = ((base.Dimension == DoubleAnimationDimension.Width) ? width : height);
			UpdateValue(sizeToUse);
		}

		private void UpdateValue(double sizeToUse)
		{
			SetValue(sizeToUse * _ratio);
		}
	}

	private class DoubleAnimationToAdapter : GeneralAnimationValueAdapter<DoubleAnimation>
	{
		protected override double GetValue()
		{
			return base.Instance.To.Value;
		}

		protected override void SetValue(double newValue)
		{
			base.Instance.To = newValue;
		}

		public DoubleAnimationToAdapter(DoubleAnimationDimension dimension, DoubleAnimation instance)
			: base(dimension, instance)
		{
		}
	}

	private class DoubleAnimationFromAdapter : GeneralAnimationValueAdapter<DoubleAnimation>
	{
		protected override double GetValue()
		{
			return base.Instance.From.Value;
		}

		protected override void SetValue(double newValue)
		{
			base.Instance.From = newValue;
		}

		public DoubleAnimationFromAdapter(DoubleAnimationDimension dimension, DoubleAnimation instance)
			: base(dimension, instance)
		{
		}
	}

	private class DoubleAnimationFrameAdapter : GeneralAnimationValueAdapter<DoubleKeyFrame>
	{
		protected override double GetValue()
		{
			return base.Instance.Value;
		}

		protected override void SetValue(double newValue)
		{
			base.Instance.Value = newValue;
		}

		public DoubleAnimationFrameAdapter(DoubleAnimationDimension dimension, DoubleKeyFrame frame)
			: base(dimension, frame)
		{
		}
	}

	private const double SimpleDoubleComparisonEpsilon = 9E-06;

	private double _knownWidth;

	private double _knownHeight;

	private List<AnimationValueAdapter> _specialAnimations;

	public RelativeAnimatingContentControl()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		((FrameworkElement)this).SizeChanged += new SizeChangedEventHandler(OnSizeChanged);
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (e == null)
		{
			return;
		}
		Size newSize = e.NewSize;
		if (((Size)(ref newSize)).Height > 0.0)
		{
			Size newSize2 = e.NewSize;
			if (((Size)(ref newSize2)).Width > 0.0)
			{
				Size newSize3 = e.NewSize;
				_knownWidth = ((Size)(ref newSize3)).Width;
				Size newSize4 = e.NewSize;
				_knownHeight = ((Size)(ref newSize4)).Height;
				RectangleGeometry val = new RectangleGeometry();
				val.Rect = new Rect(0.0, 0.0, _knownWidth, _knownHeight);
				((UIElement)this).Clip = (Geometry)(object)val;
				UpdateAnyAnimationValues();
			}
		}
	}

	private void UpdateAnyAnimationValues()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		if (!(_knownHeight > 0.0) || !(_knownWidth > 0.0))
		{
			return;
		}
		if (_specialAnimations == null)
		{
			_specialAnimations = new List<AnimationValueAdapter>();
			foreach (VisualStateGroup visualStateGroup in VisualStateManager.GetVisualStateGroups((FrameworkElement)(object)this))
			{
				VisualStateGroup val = visualStateGroup;
				if (val == null)
				{
					continue;
				}
				foreach (VisualState state in val.States)
				{
					VisualState val2 = state;
					if (val2 == null)
					{
						continue;
					}
					Storyboard storyboard = val2.Storyboard;
					if (storyboard == null)
					{
						continue;
					}
					foreach (Timeline item in (PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)
					{
						DoubleAnimation val3 = (DoubleAnimation)(object)((item is DoubleAnimation) ? item : null);
						DoubleAnimationUsingKeyFrames val4 = (DoubleAnimationUsingKeyFrames)(object)((item is DoubleAnimationUsingKeyFrames) ? item : null);
						if (val3 != null)
						{
							ProcessDoubleAnimation(val3);
						}
						else if (val4 != null)
						{
							ProcessDoubleAnimationWithKeys(val4);
						}
					}
				}
			}
		}
		UpdateKnownAnimations();
	}

	private void UpdateKnownAnimations()
	{
		foreach (AnimationValueAdapter specialAnimation in _specialAnimations)
		{
			specialAnimation.UpdateWithNewDimension(_knownWidth, _knownHeight);
		}
	}

	private void ProcessDoubleAnimationWithKeys(DoubleAnimationUsingKeyFrames da)
	{
		foreach (DoubleKeyFrame item in (PresentationFrameworkCollection<DoubleKeyFrame>)(object)da.KeyFrames)
		{
			DoubleAnimationDimension? dimensionFromMagicNumber = GeneralAnimationValueAdapter<DoubleKeyFrame>.GetDimensionFromMagicNumber(item.Value);
			if (dimensionFromMagicNumber.HasValue)
			{
				_specialAnimations.Add(new DoubleAnimationFrameAdapter(dimensionFromMagicNumber.Value, item));
			}
		}
	}

	private void ProcessDoubleAnimation(DoubleAnimation da)
	{
		if (da.To.HasValue)
		{
			DoubleAnimationDimension? dimensionFromMagicNumber = GeneralAnimationValueAdapter<DoubleAnimation>.GetDimensionFromMagicNumber(da.To.Value);
			if (dimensionFromMagicNumber.HasValue)
			{
				_specialAnimations.Add(new DoubleAnimationToAdapter(dimensionFromMagicNumber.Value, da));
			}
		}
		if (da.From.HasValue)
		{
			DoubleAnimationDimension? dimensionFromMagicNumber2 = GeneralAnimationValueAdapter<DoubleAnimation>.GetDimensionFromMagicNumber(da.To.Value);
			if (dimensionFromMagicNumber2.HasValue)
			{
				_specialAnimations.Add(new DoubleAnimationFromAdapter(dimensionFromMagicNumber2.Value, da));
			}
		}
	}
}
