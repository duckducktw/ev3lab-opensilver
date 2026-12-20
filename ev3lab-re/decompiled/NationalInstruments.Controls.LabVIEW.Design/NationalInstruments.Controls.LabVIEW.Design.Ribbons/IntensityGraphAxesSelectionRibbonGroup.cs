using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class IntensityGraphAxesSelectionRibbonGroup : RibbonGroup
{
	public static readonly DependencyProperty IntensityGraphAxisSelectionObjectProperty = DependencyProperty.Register("IntensityGraphAxisSelectionObject", typeof(IntensityGraphAxisSelectionObject), typeof(IntensityGraphAxesSelectionRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnSelectionObjectChanged));



	public IntensityGraphAxisSelectionObject IntensityGraphAxisSelectionObject
	{
		get
		{
			return (IntensityGraphAxisSelectionObject)((DependencyObject)this).GetValue(IntensityGraphAxisSelectionObjectProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IntensityGraphAxisSelectionObjectProperty, (object)value);
		}
	}

	public IntensityGraphAxesSelectionRibbonGroup(IntensityGraphAxisSelectionObject graphSelectionObject)
	{
		InitializeComponent();
		IntensityGraphAxisSelectionObject = graphSelectionObject;
		((Selector)_AxesList).SelectedIndex = 0;
	}

	private void AxesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)_AxesList).SelectedIndex == 0)
		{
			IntensityGraphAxisSelectionObject.SelectAxis(AxisSelection.XAxis);
		}
		else
		{
			IntensityGraphAxisSelectionObject.SelectAxis(AxisSelection.YAxis);
		}
	}

	private static void OnSelectionObjectChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is IntensityGraphAxesSelectionRibbonGroup intensityGraphAxesSelectionRibbonGroup)
		{
			((FrameworkElement)intensityGraphAxesSelectionRibbonGroup).DataContext = e.NewValue;
			((Selector)intensityGraphAxesSelectionRibbonGroup._AxesList).SelectedIndex = 0;
		}
	}

	[DebuggerNonUserCode]
	static IntensityGraphAxesSelectionRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
