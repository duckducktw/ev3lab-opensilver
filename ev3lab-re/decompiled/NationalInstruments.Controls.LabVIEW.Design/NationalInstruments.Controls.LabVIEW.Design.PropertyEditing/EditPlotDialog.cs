using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class EditPlotDialog : BaseWindow
{



	public bool DialogOK { get; set; }

	public EditPlotDialog(XamlElement plotModel)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		InitializeComponent();
		if (plotModel == null)
		{
			((FrameworkElement)this).Loaded += CancelButtonClick;
			return;
		}
		_plotOptions.SetPlot(plotModel);
		Plot plot = plotModel.ProxiedObject as Plot;
		Title = (string)plot.Label;
		((FrameworkElement)this).Width = 450.0;
		((FrameworkElement)this).Height = 400.0;
	}

	private void OKButtonClick(object sender, RoutedEventArgs e)
	{
		DialogOK = true;
		Close();
	}

	private void CancelButtonClick(object sender, RoutedEventArgs e)
	{
		DialogOK = false;
		Close();
	}

}
