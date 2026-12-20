using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportMetadata("RestartNeeded", ChangesRequireRestart.AllRequireRestart)]
[ExportMetadata("Image", "")]
[Name(typeof(VIEditOptionsControl))]
[Export(typeof(IUserPreferencesPage))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public partial class VIEditOptionsControl : UserControl, IUserPreferencesPage
{












	public VIEditOptionsControl()
	{
		InitializeComponent();
		((ToggleButton)_startOnDiagram).IsChecked = VIDocument.StartOnDiagram;
		((ToggleButton)_startOnPanel).IsChecked = !VIDocument.StartOnDiagram;
		((ToggleButton)_diagramSnapToGrid).IsChecked = DataflowDiagramCanvas.DiagramSnapToGrid;
		((ToggleButton)_diagramSnapToObjects).IsChecked = DataflowDiagramCanvas.DiagramSnapToObjects;
		((ToggleButton)_diagramShowGridlines).IsChecked = DataflowDiagramCanvas.DiagramShowGridlines;
		((ToggleButton)_diagramShowSnaplines).IsChecked = DataflowDiagramCanvas.DiagramShowSnaplines;
		((ToggleButton)_diagramShowAdorners).IsChecked = DataflowDiagramCanvas.DiagramShowAdorners;
		((ToggleButton)_diagramAutoRouting).IsChecked = WiringTool.DiagramAutoRoutingEnabled;
		((ToggleButton)_panelSnapToObjects).IsChecked = PreferencesHelper.GetPreference(typeof(FrontPanelCanvas), "PanelSnapToObjects", defaultValue: true);
		((ToggleButton)_panelShowSnaplines).IsChecked = PreferencesHelper.GetPreference(typeof(FrontPanelCanvas), "PanelShowSnaplines", defaultValue: true);
		((ToggleButton)_panelShowAdorners).IsChecked = PreferencesHelper.GetPreference(typeof(FrontPanelCanvas), "PanelShowAdorners", defaultValue: true);
	}

	public void CommitChanges()
	{
		VIDocument.StartOnDiagram = ((ToggleButton)_startOnDiagram).IsChecked.Value;
		DataflowDiagramCanvas.DiagramSnapToGrid = ((ToggleButton)_diagramSnapToGrid).IsChecked.Value;
		DataflowDiagramCanvas.DiagramSnapToObjects = ((ToggleButton)_diagramSnapToObjects).IsChecked.Value;
		DataflowDiagramCanvas.DiagramShowGridlines = ((ToggleButton)_diagramShowGridlines).IsChecked.Value;
		DataflowDiagramCanvas.DiagramShowSnaplines = ((ToggleButton)_diagramShowSnaplines).IsChecked.Value;
		DataflowDiagramCanvas.DiagramShowAdorners = ((ToggleButton)_diagramShowAdorners).IsChecked.Value;
		WiringTool.DiagramAutoRoutingEnabled = ((ToggleButton)_diagramAutoRouting).IsChecked.Value;
		PreferencesHelper.SetPreference(typeof(FrontPanelCanvas), "PanelSnapToObjects", ((ToggleButton)_panelSnapToObjects).IsChecked.Value);
		PreferencesHelper.SetPreference(typeof(FrontPanelCanvas), "PanelShowSnaplines", ((ToggleButton)_panelShowSnaplines).IsChecked.Value);
		PreferencesHelper.SetPreference(typeof(FrontPanelCanvas), "PanelShowAdorners", ((ToggleButton)_panelShowAdorners).IsChecked.Value);
	}

	public void CancelChanges()
	{
	}

	private void HandleDiagramSnapToGridChecked(object sender, RoutedEventArgs e)
	{
		DiagramSnapToGridChecked();
	}

	private void HandleDiagramSnapToObjectsChecked(object sender, RoutedEventArgs e)
	{
		DiagramSnapToObjectsChecked();
	}

	public void DiagramSnapToGridChecked()
	{
		if (((ToggleButton)_diagramSnapToGrid).IsChecked.Value)
		{
			((ToggleButton)_diagramSnapToObjects).IsChecked = false;
		}
	}

	public void DiagramSnapToObjectsChecked()
	{
		if (((ToggleButton)_diagramSnapToObjects).IsChecked.Value)
		{
			((ToggleButton)_diagramSnapToGrid).IsChecked = false;
		}
	}

}
