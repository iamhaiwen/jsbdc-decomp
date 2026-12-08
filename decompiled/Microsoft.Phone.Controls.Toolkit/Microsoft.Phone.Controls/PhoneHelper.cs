using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Microsoft.Phone.Controls;

internal static class PhoneHelper
{
	public const double SipLandscapeHeight = 259.0;

	public const double SipPortraitHeight = 339.0;

	public const double SipTextCompletionHeight = 62.0;

	public static bool TryGetPhoneApplicationFrame(out PhoneApplicationFrame phoneApplicationFrame)
	{
		UIElement rootVisual = Application.Current.RootVisual;
		phoneApplicationFrame = (PhoneApplicationFrame)(object)((rootVisual is PhoneApplicationFrame) ? rootVisual : null);
		return phoneApplicationFrame != null;
	}

	public static bool IsPortrait(this PhoneApplicationFrame phoneApplicationFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		PageOrientation val = (PageOrientation)13;
		return (PageOrientation)(val & phoneApplicationFrame.Orientation) == phoneApplicationFrame.Orientation;
	}

	public static double GetUsefulWidth(this PhoneApplicationFrame phoneApplicationFrame)
	{
		if (!phoneApplicationFrame.IsPortrait())
		{
			return ((FrameworkElement)phoneApplicationFrame).ActualHeight;
		}
		return ((FrameworkElement)phoneApplicationFrame).ActualWidth;
	}

	public static double GetUsefulHeight(this PhoneApplicationFrame phoneApplicationFrame)
	{
		if (!phoneApplicationFrame.IsPortrait())
		{
			return ((FrameworkElement)phoneApplicationFrame).ActualWidth;
		}
		return ((FrameworkElement)phoneApplicationFrame).ActualHeight;
	}

	public static Size GetUsefulSize(this PhoneApplicationFrame phoneApplicationFrame)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new Size(phoneApplicationFrame.GetUsefulWidth(), phoneApplicationFrame.GetUsefulHeight());
	}

	private static bool TryGetFocusedTextBox(out TextBox textBox)
	{
		object focusedElement = FocusManager.GetFocusedElement();
		textBox = (TextBox)((focusedElement is TextBox) ? focusedElement : null);
		return textBox != null;
	}

	public static bool IsSipShown()
	{
		TextBox textBox;
		return TryGetFocusedTextBox(out textBox);
	}

	public static bool IsSipTextCompletionShown(this TextBox textBox)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		if (textBox.InputScope == null)
		{
			return false;
		}
		IList names = textBox.InputScope.Names;
		foreach (InputScopeName item in names)
		{
			InputScopeName val = item;
			InputScopeNameValue nameValue = val.NameValue;
			switch (nameValue - 49)
			{
			case 0:
			case 1:
				return true;
			}
		}
		return false;
	}

	public static Size GetSipCoveredSize(this PhoneApplicationFrame phoneApplicationFrame)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSipShown())
		{
			return new Size(0.0, 0.0);
		}
		double usefulWidth = phoneApplicationFrame.GetUsefulWidth();
		double num = (phoneApplicationFrame.IsPortrait() ? 339.0 : 259.0);
		if (TryGetFocusedTextBox(out var textBox) && textBox.IsSipTextCompletionShown())
		{
			num += 62.0;
		}
		return new Size(usefulWidth, num);
	}

	public static Size GetSipUncoveredSize(this PhoneApplicationFrame phoneApplicationFrame)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		double usefulWidth = phoneApplicationFrame.GetUsefulWidth();
		double usefulHeight = phoneApplicationFrame.GetUsefulHeight();
		Size sipCoveredSize = phoneApplicationFrame.GetSipCoveredSize();
		double num = usefulHeight - ((Size)(ref sipCoveredSize)).Height;
		return new Size(usefulWidth, num);
	}
}
