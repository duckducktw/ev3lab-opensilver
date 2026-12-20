using System.Windows;

namespace NationalInstruments.X3.X3VI.Design.View.OverlayHelp;

public class OverlayHelp : DependencyObject
{
	public static readonly DependencyProperty IdProperty = DependencyProperty.RegisterAttached("Id", typeof(int), typeof(OverlayHelp), new PropertyMetadata((object)0));

	public static int GetId(DependencyObject obj)
	{
		return (int)obj.GetValue(IdProperty);
	}

	public static void SetId(DependencyObject obj, int value)
	{
		obj.SetValue(IdProperty, (object)value);
	}

	static OverlayHelp()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
	}
}
