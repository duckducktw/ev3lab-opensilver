using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class CasePickerItemView : UserControl
{


	public CasePickerItemViewModel ViewModel => ((FrameworkElement)this).DataContext as CasePickerItemViewModel;

	public CasePickerItemView()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		DesigntimeCanvas.AddMouseLeftButtonDown((DependencyObject)(object)this, OnMouseLeftButtonDown_Picker);
		DesignerEditControl.AddSelectedMouseButtonDownHandler((DependencyObject)(object)this, OnSelectedMouseButtonDown_Picker);
	}

	private void OnSelectedMouseButtonDown_Picker(object sender, RoutedEventArgs e)
	{
		SelectedMouseButtonDownEventArgs e2 = (SelectedMouseButtonDownEventArgs)(object)e;
		X3Log.DebugLog.Assert(e2.MouseButtonEventArgs.Handled, "Warning: args.MouseButtonEventArgs.Handled expected to always be true in OnSelectedMouseButtonDown_Picker");
		e2.MouseButtonEventArgs.Handled = false;
		OnMouseLeftButtonDown_Picker(sender, e2.MouseButtonEventArgs);
		e2.MouseButtonEventArgs.Handled = true;
	}

	private void OnMouseLeftButtonDown_Picker(object sender, MouseButtonEventArgs e)
	{
		ViewModel.MakeDiagramActive();
	}

}
