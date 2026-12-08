using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Phone.Controls;

[TemplateVisualState(GroupName = "SelectionStates", Name = "Selected")]
[TemplateVisualState(GroupName = "SelectionStates", Name = "Unselected")]
public class ListPickerItem : ContentControl
{
	private const string SelectionStatesGroupName = "SelectionStates";

	private const string SelectionStatesUnselectedStateName = "Unselected";

	private const string SelectionStatesSelectedStateName = "Selected";

	private bool _isSelected;

	internal bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			VisualStateManager.GoToState((Control)(object)this, _isSelected ? "Selected" : "Unselected", true);
		}
	}

	public ListPickerItem()
	{
		((Control)this).DefaultStyleKey = typeof(ListPickerItem);
	}

	public override void OnApplyTemplate()
	{
		((FrameworkElement)this).OnApplyTemplate();
		VisualStateManager.GoToState((Control)(object)this, IsSelected ? "Selected" : "Unselected", false);
	}
}
