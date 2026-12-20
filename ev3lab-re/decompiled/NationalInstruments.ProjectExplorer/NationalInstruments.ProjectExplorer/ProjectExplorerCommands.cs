using NationalInstruments.ProjectExplorer.Resources;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer;

public static class ProjectExplorerCommands
{
	public static readonly string NewFolderCommandLabel = NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands.NewFolderCommand;

	public static readonly RibbonCommand NewFolderCommand = DocumentCommands.CreateRibbonCommand(NewFolderCommandLabel, typeof(ProjectExplorerCommands), null, "Images/Folder.png");

	public static readonly string RenameItemCommandLabel = (RenameItemCommandLabel = NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands.RenameItemCommand);

	public static readonly RibbonCommand RenameItemCommand = DocumentCommands.CreateRibbonCommand(RenameItemCommandLabel, typeof(ProjectExplorerCommands), null, "Images/RenameItem.png");

	public static readonly string AddExistingCommandLabel = NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands.AddExistingItemCommand;

	public static readonly RibbonCommand AddExistingItemCommand = DocumentCommands.CreateRibbonCommand(AddExistingCommandLabel, typeof(ProjectExplorerCommands), null, "Images/AddExistingItem.png");

	public static readonly string RemoveCommandLabel = NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands.RemoveFromProject;

	public static readonly RibbonCommand RemoveCommand = DocumentCommands.CreateRibbonCommand(RemoveCommandLabel, typeof(ProjectExplorerCommands), "Images/RemoveFromProject_32x32.png", "Images/RemoveFromProject_32x32.png");

	public static readonly string DeleteCommandLabel = NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands.Delete;

	public static readonly RibbonCommand DeleteCommand = DocumentCommands.CreateRibbonCommand(DeleteCommandLabel, typeof(ProjectExplorerCommands), "Images/DeleteDocument_16x16.png", "Images/DeleteDocument_32x32.png");

	public static readonly string EditCommandLabel = NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands.Edit;

	public static readonly RibbonCommand EditCommand = DocumentCommands.CreateRibbonCommand(EditCommandLabel, typeof(ProjectExplorerCommands), "Images/OpenDocument_32x32.png", "Images/OpenDocument_32x32.png");

	public static readonly string CopyCommandLabel = NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands.Copy;

	public static readonly RibbonCommand Copy = DocumentCommands.CreateRibbonCommand(CopyCommandLabel, typeof(ProjectExplorerCommands), null, null);

	public static readonly string CutCommandLabel = NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands.Cut;

	public static readonly RibbonCommand Cut = DocumentCommands.CreateRibbonCommand(CutCommandLabel, typeof(ProjectExplorerCommands), null, null);

	public static readonly string PasteCommandLabel = NationalInstruments.ProjectExplorer.Resources.ProjectExplorerCommands.Paste;

	public static readonly RibbonCommand Paste = DocumentCommands.CreateRibbonCommand(PasteCommandLabel, typeof(ProjectExplorerCommands), null, null);
}
