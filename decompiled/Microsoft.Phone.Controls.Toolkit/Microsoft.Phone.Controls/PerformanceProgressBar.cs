using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace Microsoft.Phone.Controls;

[TemplateVisualState(GroupName = "VisibilityStates", Name = "Normal")]
[TemplatePart(Name = "EmbeddedProgressBar", Type = typeof(ProgressBar))]
[TemplateVisualState(GroupName = "VisibilityStates", Name = "Hidden")]
public class PerformanceProgressBar : Control
{
	private const string EmbeddedProgressBarName = "EmbeddedProgressBar";

	private const string VisualStateGroupName = "VisibilityStates";

	private const string NormalState = "Normal";

	private const string HiddenState = "Hidden";

	private ProgressBar _progressBar;

	private static readonly PropertyPath ActualIsIndeterminatePath = new PropertyPath("ActualIsIndeterminate", new object[0]);

	private VisualStateGroup _visualStateGroup;

	private bool _cachedIsIndeterminate;

	private BindingExpression _cachedIsIndeterminateBindingExpression;

	public static readonly DependencyProperty ActualIsIndeterminateProperty = DependencyProperty.Register("ActualIsIndeterminate", typeof(bool), typeof(PerformanceProgressBar), new PropertyMetadata((object)false));

	public static readonly DependencyProperty IsIndeterminateProperty = DependencyProperty.Register("IsIndeterminate", typeof(bool), typeof(PerformanceProgressBar), new PropertyMetadata((object)false, new PropertyChangedCallback(OnIsIndeterminatePropertyChanged)));

	public bool ActualIsIndeterminate
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ActualIsIndeterminateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ActualIsIndeterminateProperty, (object)value);
		}
	}

	public bool IsIndeterminate
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsIndeterminateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsIndeterminateProperty, (object)value);
		}
	}

	private static void OnIsIndeterminatePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is PerformanceProgressBar performanceProgressBar)
		{
			performanceProgressBar.OnIsIndeterminateChanged((bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue);
		}
	}

	public PerformanceProgressBar()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		((Control)this).DefaultStyleKey = typeof(PerformanceProgressBar);
		((FrameworkElement)this).Unloaded += new RoutedEventHandler(OnUnloaded);
		((FrameworkElement)this).Loaded += new RoutedEventHandler(OnLoaded);
	}

	public override void OnApplyTemplate()
	{
		if (_visualStateGroup != null)
		{
			_visualStateGroup.CurrentStateChanged -= OnVisualStateChanged;
		}
		((FrameworkElement)this).OnApplyTemplate();
		_visualStateGroup = VisualStates.TryGetVisualStateGroup((DependencyObject)(object)this, "VisibilityStates");
		if (_visualStateGroup != null)
		{
			_visualStateGroup.CurrentStateChanged += OnVisualStateChanged;
		}
		ref ProgressBar progressBar = ref _progressBar;
		DependencyObject templateChild = ((Control)this).GetTemplateChild("EmbeddedProgressBar");
		progressBar = (ProgressBar)(object)((templateChild is ProgressBar) ? templateChild : null);
		_cachedIsIndeterminateBindingExpression = ((FrameworkElement)this).GetBindingExpression(IsIndeterminateProperty);
		UpdateVisualStates(useTransitions: false);
	}

	private void OnVisualStateChanged(object sender, VisualStateChangedEventArgs e)
	{
		if (ActualIsIndeterminate && e != null && e.NewState != null && e.NewState.Name == "Hidden" && !IsIndeterminate)
		{
			ActualIsIndeterminate = false;
		}
	}

	private void OnIsIndeterminateChanged(bool newValue)
	{
		if (newValue)
		{
			ActualIsIndeterminate = true;
			_cachedIsIndeterminate = true;
		}
		else if (ActualIsIndeterminate && _visualStateGroup == null)
		{
			ActualIsIndeterminate = false;
			_cachedIsIndeterminate = false;
		}
		UpdateVisualStates(useTransitions: true);
	}

	private void UpdateVisualStates(bool useTransitions)
	{
		VisualStateManager.GoToState((Control)(object)this, IsIndeterminate ? "Normal" : "Hidden", useTransitions);
	}

	private void OnUnloaded(object sender, RoutedEventArgs ea)
	{
		if (_progressBar != null)
		{
			_cachedIsIndeterminate = IsIndeterminate;
			_cachedIsIndeterminateBindingExpression = ((FrameworkElement)this).GetBindingExpression(IsIndeterminateProperty);
			_progressBar.IsIndeterminate = false;
		}
	}

	private void OnLoaded(object sender, RoutedEventArgs ea)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		if (_progressBar != null)
		{
			if (_cachedIsIndeterminateBindingExpression != null)
			{
				((FrameworkElement)this).SetBinding(IsIndeterminateProperty, _cachedIsIndeterminateBindingExpression.ParentBinding);
			}
			else
			{
				IsIndeterminate = _cachedIsIndeterminate;
			}
			ProgressBar progressBar = _progressBar;
			DependencyProperty isIndeterminateProperty = ProgressBar.IsIndeterminateProperty;
			Binding val = new Binding();
			val.Source = this;
			val.Path = ActualIsIndeterminatePath;
			((FrameworkElement)progressBar).SetBinding(isIndeterminateProperty, val);
		}
	}

	private static T FindFirstChildOfType<T>(DependencyObject root) where T : class
	{
		Queue<DependencyObject> queue = new Queue<DependencyObject>();
		queue.Enqueue(root);
		while (0 < queue.Count)
		{
			DependencyObject val = queue.Dequeue();
			int num = VisualTreeHelper.GetChildrenCount(val) - 1;
			while (0 <= num)
			{
				DependencyObject child = VisualTreeHelper.GetChild(val, num);
				if (child is T result)
				{
					return result;
				}
				queue.Enqueue(child);
				num--;
			}
		}
		return null;
	}
}
