using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.PropertyEditing.Design;

public static class ToolTipHelper
{
	public static readonly DependencyProperty ToolTipContentProperty = DependencyProperty.RegisterAttached("ToolTipContent", typeof(object), typeof(ToolTipHelper), new PropertyMetadata((PropertyChangedCallback)OnToolTipContentChanged));

	public static object GetToolTipContent(DependencyObject obj)
	{
		return obj.GetValue(ToolTipContentProperty);
	}

	public static void SetToolTipContent(DependencyObject obj, object value)
	{
		obj.SetValue(ToolTipContentProperty, value);
	}

	private static void OnToolTipContentChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		object toolTip = ToolTipService.GetToolTip(sender);
		ToolTip val = (ToolTip)((toolTip is ToolTip) ? toolTip : null);
		if (val != null)
		{
			((ContentControl)val).Content = e.NewValue;
		}
	}

	static ToolTipHelper()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
