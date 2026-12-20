using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Divelements.SandRibbon;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class IntensityGraphColorScaleConfigureRibbonGroup : IntensityGraphRibbonGroupBase
{
	private Brush _recentColor = (Brush)new SolidColorBrush(Colors.Black);





	public IntensityGraphColorScaleConfigureRibbonGroup(XamlElement graphModel, IntensityGraphColorScaleViewModel colorScaleVM)
		: base(graphModel, colorScaleVM)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		InitializeComponent();
		((Shape)_colorRect).Fill = _recentColor;
		_colorPicker.BrushPicked += ColorPicker_BrushPicked;
	}

	private void ColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentColor = _colorPicker.Brush;
		((Shape)_colorRect).Fill = _recentColor;
	}

	private void RecentColor_Activate(object sender, ActivateEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (ColorScaleModel != null && ColorScaleModel.SelectedItem != null)
		{
			((ColorScaleMarkerViewModel)ColorScaleModel.SelectedItem).Color = ((SolidColorBrush)_recentColor).Color;
		}
	}

}
