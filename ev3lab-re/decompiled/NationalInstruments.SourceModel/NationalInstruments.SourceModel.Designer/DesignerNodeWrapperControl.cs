using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Designer;

public class DesignerNodeWrapperControl : ContentControl
{
	public DesignerNodeWrapperControl()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		DesignerEditControl.AddModelVisualAddedHandler((DependencyObject)(object)this, HandleModelVisualChanged);
		DesignerEditControl.AddModelVisualRemovingHandler((DependencyObject)(object)this, HandleModelVisualChanged);
	}

	private void HandleModelVisualChanged(object sender, RoutedEventArgs e)
	{
		// OpenSilver port: RoutedEventArgs already exposes Handled directly
		e.Handled = true;
	}
}
