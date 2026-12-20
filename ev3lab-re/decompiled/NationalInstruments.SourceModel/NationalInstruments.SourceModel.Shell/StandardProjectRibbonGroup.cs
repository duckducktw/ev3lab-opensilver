using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Shell;

public partial class StandardProjectRibbonGroup : RibbonGroup
{
	private ICompositionHost _host;







	public StandardProjectRibbonGroup(ICompositionHost host)
	{
		_host = host;
		InitializeComponent();
		_projectEditButton.Command = DocumentCommands.OpenDocument;
		_projectRemoveButton.Command = DocumentCommands.RemoveFromProject;
		_projectDeleteButton.Command = DocumentCommands.DeleteDocument;
		_projectExportButton.Command = DocumentCommands.ExportDocument;
		_projectSaveButton.Command = DocumentCommands.SaveDocument;
		Project activeProject = _host.CompositionContainer.GetExportedValueOrDefault<IDocumentManager>().ActiveProject;
		if (activeProject.StorageManager != null && activeProject.StorageManager.SupportsFileBrowsing)
		{
			((UIElement)_projectRemoveButton).Visibility = (Visibility)0;
		}
	}

}
