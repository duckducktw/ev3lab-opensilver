using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace NationalInstruments.ShellControls;

public class GradientStopListBox : ListBox
{
	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		base.PrepareContainerForItemOverride(element, item);
		FrameworkElement val = (FrameworkElement)(object)((element is FrameworkElement) ? element : null);
		if (val != null)
		{
			Binding val2 = new Binding("Offset");
			val2.Source = val.DataContext;
			val2.Mode = (BindingMode)1;
			val.SetBinding(PercentCanvas.XPercentProperty, val2);
		}
	}
}
