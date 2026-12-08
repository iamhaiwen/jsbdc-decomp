using System.Windows;
using System.Windows.Data;

namespace Microsoft.Phone.Controls;

internal class BindingEvaluator<T> : FrameworkElement
{
	private Binding _binding;

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(T), typeof(BindingEvaluator<T>), new PropertyMetadata((object)default(T)));

	public T Value
	{
		get
		{
			return (T)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	public Binding ValueBinding
	{
		get
		{
			return _binding;
		}
		set
		{
			_binding = value;
			((FrameworkElement)this).SetBinding(ValueProperty, _binding);
		}
	}

	public BindingEvaluator()
	{
	}

	public BindingEvaluator(Binding binding)
	{
		((FrameworkElement)this).SetBinding(ValueProperty, binding);
	}

	public void ClearDataContext()
	{
		((FrameworkElement)this).DataContext = null;
	}

	public T GetDynamicValue(object o, bool clearDataContext)
	{
		((FrameworkElement)this).DataContext = o;
		T value = Value;
		if (clearDataContext)
		{
			((FrameworkElement)this).DataContext = null;
		}
		return value;
	}

	public T GetDynamicValue(object o)
	{
		((FrameworkElement)this).DataContext = o;
		return Value;
	}
}
