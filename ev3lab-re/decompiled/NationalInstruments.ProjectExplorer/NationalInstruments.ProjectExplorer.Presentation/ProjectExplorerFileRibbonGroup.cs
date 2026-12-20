using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer.Presentation;

public partial class ProjectExplorerFileRibbonGroup : RibbonGroup
{
	private ICompositionHost _host;







	public ProjectExplorerFileRibbonGroup(ICompositionHost host)
	{
		_host = host;
		InitializeComponent();
		_projectEditButton.Command = ProjectExplorerCommands.EditCommand;
		_projectRemoveButton.Command = ProjectExplorerCommands.RemoveCommand;
		_projectDeleteButton.Command = ProjectExplorerCommands.DeleteCommand;
		_projectExportButton.Command = DocumentCommands.ExportDocument;
		_projectSaveButton.Command = DocumentCommands.SaveDocument;
		Project activeProject = _host.CompositionContainer.GetExportedValueOrDefault<IDocumentManager>().ActiveProject;
		if (activeProject.StorageManager != null && activeProject.StorageManager.SupportsFileBrowsing)
		{
			((UIElement)_projectRemoveButton).Visibility = (Visibility)0;
		}
	}

}
