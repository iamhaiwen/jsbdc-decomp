using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Coding4Fun.Phone.Controls;

public class RoundToggleButton : CheckBox
{
	private const string OpacityImageBrushName = "OpacityImageBrush";

	private const string ContentBodyName = "ContentBody";

	protected ImageBrush OpacityImageBrush;

	protected ContentControl ContentBody;

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(RoundToggleButton), new PropertyMetadata((object)(Orientation)0));

	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(RoundToggleButton), new PropertyMetadata(new PropertyChangedCallback(OnImageSource)));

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

	public ImageSource ImageSource
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceProperty, (object)value);
		}
	}

	public RoundToggleButton()
	{
		((Control)this).DefaultStyleKey = typeof(RoundToggleButton);
	}

	public override void OnApplyTemplate()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		((ToggleButton)this).OnApplyTemplate();
		ref ImageBrush opacityImageBrush = ref OpacityImageBrush;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("OpacityImageBrush");
		opacityImageBrush = (ImageBrush)(object)((templateChild is ImageBrush) ? templateChild : null);
		ref ContentControl contentBody = ref ContentBody;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("ContentBody");
		contentBody = (ContentControl)(object)((templateChild2 is ContentControl) ? templateChild2 : null);
		if (ImageSource == null)
		{
			ImageSource = (ImageSource)new BitmapImage(new Uri("/Coding4Fun.Phone.Controls;component/Media/icons/appbar.check.rest.png", UriKind.RelativeOrAbsolute));
		}
		else
		{
			SetImageBrush(ImageSource);
		}
		if (ContentBody != null)
		{
			double num = 0.0 - ((Control)ContentBody).FontSize / 8.0;
			double num2 = 0.0 - ((Control)ContentBody).FontSize / 2.0 - num;
			((FrameworkElement)ContentBody).Margin = new Thickness(0.0, num2, 0.0, num);
		}
	}

	private static void OnImageSource(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		if (o is RoundToggleButton roundToggleButton && ((DependencyPropertyChangedEventArgs)(ref e)).NewValue != ((DependencyPropertyChangedEventArgs)(ref e)).OldValue)
		{
			object newValue = ((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
			roundToggleButton.SetImageBrush((ImageSource)((newValue is ImageSource) ? newValue : null));
		}
	}

	private void SetImageBrush(ImageSource brush)
	{
		if (OpacityImageBrush != null)
		{
			OpacityImageBrush.ImageSource = brush;
		}
	}
}
