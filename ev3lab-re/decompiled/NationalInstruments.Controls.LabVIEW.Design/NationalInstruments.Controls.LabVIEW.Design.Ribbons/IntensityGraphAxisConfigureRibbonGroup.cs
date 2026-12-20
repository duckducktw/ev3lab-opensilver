using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class IntensityGraphAxisConfigureRibbonGroup : RibbonGroup
{
	public static readonly DependencyProperty IntensityGraphAxisSelectionObjectProperty = DependencyProperty.Register("IntensityGraphAxisSelectionObject", typeof(IntensityGraphAxisSelectionObject), typeof(IntensityGraphAxisConfigureRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnSelectionObjectChanged));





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

	public IntensityGraphAxisConfigureRibbonGroup(IntensityGraphAxisSelectionObject graphSelectionObject)
	{
		InitializeComponent();
		IntensityGraphAxisSelectionObject = graphSelectionObject;
	}

	private static void OnSelectionObjectChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is IntensityGraphAxisConfigureRibbonGroup intensityGraphAxisConfigureRibbonGroup)
		{
			((FrameworkElement)intensityGraphAxisConfigureRibbonGroup).DataContext = e.NewValue;
		}
	}

	[DebuggerNonUserCode]
	static IntensityGraphAxisConfigureRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
