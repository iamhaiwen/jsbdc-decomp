using System;
using System.Windows.Controls;

namespace Microsoft.Phone.Controls;

public class DatePicker : DateTimePickerBase
{
	public DatePicker()
	{
		((Control)this).DefaultStyleKey = typeof(DatePicker);
		base.Value = DateTime.Now.Date;
	}
}
