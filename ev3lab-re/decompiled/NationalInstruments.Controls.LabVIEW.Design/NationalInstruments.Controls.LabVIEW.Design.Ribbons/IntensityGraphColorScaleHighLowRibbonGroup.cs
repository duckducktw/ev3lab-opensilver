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

public partial class IntensityGraphColorScaleHighLowRibbonGroup : IntensityGraphRibbonGroupBase
{
	private Brush _recentHighColor = (Brush)new SolidColorBrush(Colors.White);

	private Brush _recentLowColor = (Brush)new SolidColorBrush(Colors.Black);







	public IntensityGraphColorScaleHighLowRibbonGroup(XamlElement graphModel, IntensityGraphColorScaleViewModel colorScaleVM)
		: base(graphModel, colorScaleVM)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		InitializeComponent();
		ColorScaleModel = colorScaleVM;
		((Shape)_highColorRect).Fill = _recentHighColor;
		_highColorPicker.BrushPicked += HighColorPicker_BrushPicked;
		((Shape)_lowColorRect).Fill = _recentLowColor;
		_lowColorPicker.BrushPicked += LowColorPicker_BrushPicked;
	}

	private void HighColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentHighColor = _highColorPicker.Brush;
		((Shape)_highColorRect).Fill = _recentHighColor;
	}

	private void LowColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentLowColor = _lowColorPicker.Brush;
		((Shape)_lowColorRect).Fill = _recentLowColor;
	}

	private void RecentHighColor_Activate(object sender, ActivateEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (ColorScaleModel != null)
		{
			ColorScaleModel.HighColor = ((SolidColorBrush)_recentHighColor).Color;
		}
	}

	private void RecentLowColor_Activate(object sender, ActivateEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (ColorScaleModel != null)
		{
			ColorScaleModel.LowColor = ((SolidColorBrush)_recentLowColor).Color;
		}
	}

}
