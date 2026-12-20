using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

[Export(typeof(IUserPreferencesPage))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[Name(typeof(DesignerPropertiesPage))]
[ExportMetadata("Image", "")]
[ExportMetadata("RestartNeeded", ChangesRequireRestart.SomeRequireRestart)]
public partial class DesignerPropertiesPage : UserControl, IUserPreferencesPage
{






	public DesignerPropertiesPage()
	{
		InitializeComponent();
		((ToggleButton)_hoverSelect).IsChecked = SelectionTool.HoverSelect;
		((ToggleButton)_zoomWheel).IsChecked = !DesignerEditControl.RequireCtrlForZoom;
		((ToggleButton)_zoomCtrlWheel).IsChecked = DesignerEditControl.RequireCtrlForZoom;
		((ToggleButton)_largePaletteIcons).IsChecked = DesignerPalette.ShowLargePaletteIcons;
		((ToggleButton)_smallPaletteIcons).IsChecked = !DesignerPalette.ShowLargePaletteIcons;
	}

	public void CommitChanges()
	{
		SelectionTool.HoverSelect = ((ToggleButton)_hoverSelect).IsChecked.Value;
		DesignerEditControl.RequireCtrlForZoom = ((ToggleButton)_zoomCtrlWheel).IsChecked.Value;
		DesignerPalette.ShowLargePaletteIcons = ((ToggleButton)_largePaletteIcons).IsChecked.Value;
	}

	public void CancelChanges()
	{
	}

}
