using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View.Palette;

public class X3SelectedItemControl : SelectedItemControl
{
	public X3SelectedItemControl()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(X3SelectedItemControl);
		((FrameworkElement)this).Loaded += X3SelectedItemControl_Loaded;
		((UIElement)this).MouseMove += X3SelectedItemControl_MouseMove;
	}

	private void X3SelectedItemControl_MouseMove(object sender, MouseEventArgs e)
	{
		if (((FrameworkElement)this).DataContext is PaletteElementLeafViewModel paletteElementLeafViewModel)
		{
			paletteElementLeafViewModel.Hilighted = false;
		}
	}

	private void X3SelectedItemControl_Loaded(object sender, RoutedEventArgs e)
	{
		((Control)this).ApplyTemplate();
	}
}
