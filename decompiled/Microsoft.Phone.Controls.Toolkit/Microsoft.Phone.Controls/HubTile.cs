using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace Microsoft.Phone.Controls;

[TemplatePart(Name = "BackTitleBlock", Type = typeof(TextBlock))]
[TemplateVisualState(Name = "Semiexpanded", GroupName = "ImageState")]
[TemplateVisualState(Name = "Collapsed", GroupName = "ImageState")]
[TemplatePart(Name = "MessageBlock", Type = typeof(TextBlock))]
[TemplateVisualState(Name = "Expanded", GroupName = "ImageState")]
[TemplateVisualState(Name = "Flipped", GroupName = "ImageState")]
[TemplatePart(Name = "NotificationBlock", Type = typeof(TextBlock))]
public class HubTile : Control
{
	private const string ImageStates = "ImageState";

	private const string Expanded = "Expanded";

	private const string Semiexpanded = "Semiexpanded";

	private const string Collapsed = "Collapsed";

	private const string Flipped = "Flipped";

	private const string NotificationBlock = "NotificationBlock";

	private const string MessageBlock = "MessageBlock";

	private const string BackTitleBlock = "BackTitleBlock";

	private TextBlock _notificationBlock;

	private TextBlock _messageBlock;

	private TextBlock _backTitleBlock;

	internal int _stallingCounter;

	internal bool _canDrop;

	internal bool _canFlip;

	public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("Source", typeof(ImageSource), typeof(HubTile), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(HubTile), new PropertyMetadata((object)string.Empty, new PropertyChangedCallback(OnTitleChanged)));

	public static readonly DependencyProperty NotificationProperty = DependencyProperty.Register("Notification", typeof(string), typeof(HubTile), new PropertyMetadata((object)string.Empty, new PropertyChangedCallback(OnBackContentChanged)));

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(HubTile), new PropertyMetadata((object)string.Empty, new PropertyChangedCallback(OnBackContentChanged)));

	public static readonly DependencyProperty DisplayNotificationProperty = DependencyProperty.Register("DisplayNotification", typeof(bool), typeof(HubTile), new PropertyMetadata((object)false, new PropertyChangedCallback(OnBackContentChanged)));

	public static readonly DependencyProperty IsFrozenProperty = DependencyProperty.Register("IsFrozen", typeof(bool), typeof(HubTile), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsFrozenChanged)));

	public static readonly DependencyProperty GroupTagProperty = DependencyProperty.Register("GroupTag", typeof(string), typeof(HubTile), new PropertyMetadata((object)string.Empty));

	private static readonly DependencyProperty StateProperty = DependencyProperty.Register("State", typeof(ImageState), typeof(HubTile), new PropertyMetadata((object)ImageState.Expanded, new PropertyChangedCallback(OnImageStateChanged)));

	public ImageSource Source
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(SourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceProperty, (object)value);
		}
	}

	public string Title
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TitleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TitleProperty, (object)value);
		}
	}

	public string Notification
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(NotificationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NotificationProperty, (object)value);
		}
	}

	public string Message
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MessageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MessageProperty, (object)value);
		}
	}

	public bool DisplayNotification
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(DisplayNotificationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DisplayNotificationProperty, (object)value);
		}
	}

	public bool IsFrozen
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsFrozenProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsFrozenProperty, (object)value);
		}
	}

	public string GroupTag
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(GroupTagProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GroupTagProperty, (object)value);
		}
	}

	internal ImageState State
	{
		get
		{
			return (ImageState)((DependencyObject)this).GetValue(StateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StateProperty, (object)value);
		}
	}

	private static void OnTitleChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		HubTile hubTile = (HubTile)(object)obj;
		if (string.IsNullOrEmpty((string)((DependencyPropertyChangedEventArgs)(ref e)).NewValue))
		{
			hubTile._canDrop = false;
			hubTile.State = ImageState.Expanded;
		}
		else
		{
			hubTile._canDrop = true;
		}
	}

	private static void OnBackContentChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		HubTile hubTile = (HubTile)(object)obj;
		if ((!string.IsNullOrEmpty(hubTile.Notification) && hubTile.DisplayNotification) || (!string.IsNullOrEmpty(hubTile.Message) && !hubTile.DisplayNotification))
		{
			hubTile._canFlip = true;
			return;
		}
		hubTile._canFlip = false;
		hubTile.State = ImageState.Expanded;
	}

	private static void OnIsFrozenChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		HubTile tile = (HubTile)(object)obj;
		if ((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue)
		{
			HubTileService.FreezeHubTile(tile);
		}
		else
		{
			HubTileService.UnfreezeHubTile(tile);
		}
	}

	private static void OnImageStateChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		((HubTile)(object)obj).UpdateVisualState();
	}

	private void UpdateVisualState()
	{
		VisualStateManager.GoToState((Control)(object)this, State switch
		{
			ImageState.Expanded => "Expanded", 
			ImageState.Semiexpanded => "Semiexpanded", 
			ImageState.Collapsed => "Collapsed", 
			ImageState.Flipped => "Flipped", 
			_ => "Expanded", 
		}, true);
	}

	public override void OnApplyTemplate()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		((FrameworkElement)this).OnApplyTemplate();
		ref TextBlock notificationBlock = ref _notificationBlock;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("NotificationBlock");
		notificationBlock = (TextBlock)(object)((templateChild is TextBlock) ? templateChild : null);
		ref TextBlock messageBlock = ref _messageBlock;
		DependencyObject templateChild2 = ((Control)this).GetTemplateChild("MessageBlock");
		messageBlock = (TextBlock)(object)((templateChild2 is TextBlock) ? templateChild2 : null);
		ref TextBlock backTitleBlock = ref _backTitleBlock;
		DependencyObject templateChild3 = ((Control)this).GetTemplateChild("BackTitleBlock");
		backTitleBlock = (TextBlock)(object)((templateChild3 is TextBlock) ? templateChild3 : null);
		if (_notificationBlock != null)
		{
			Binding val = new Binding();
			val.Source = this;
			val.Path = new PropertyPath("DisplayNotification", new object[0]);
			val.Converter = (IValueConverter)(object)new VisibilityConverter();
			val.ConverterParameter = false;
			((FrameworkElement)_notificationBlock).SetBinding(UIElement.VisibilityProperty, val);
		}
		if (_messageBlock != null)
		{
			Binding val2 = new Binding();
			val2.Source = this;
			val2.Path = new PropertyPath("DisplayNotification", new object[0]);
			val2.Converter = (IValueConverter)(object)new VisibilityConverter();
			val2.ConverterParameter = true;
			((FrameworkElement)_messageBlock).SetBinding(UIElement.VisibilityProperty, val2);
		}
		if (_backTitleBlock != null)
		{
			Binding val3 = new Binding();
			val3.Source = this;
			val3.Path = new PropertyPath("Title", new object[0]);
			val3.Converter = (IValueConverter)(object)new MultipleToSingleLineStringConverter();
			((FrameworkElement)_backTitleBlock).SetBinding(TextBlock.TextProperty, val3);
		}
		UpdateVisualState();
	}

	public HubTile()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(HubTile);
		((FrameworkElement)this).Loaded += new RoutedEventHandler(HubTile_Loaded);
		((FrameworkElement)this).Unloaded += new RoutedEventHandler(HubTile_Unloaded);
	}

	private void HubTile_Loaded(object sender, RoutedEventArgs e)
	{
		HubTileService.InitializeReference(this);
	}

	private void HubTile_Unloaded(object sender, RoutedEventArgs e)
	{
		HubTileService.FinalizeReference(this);
	}
}
