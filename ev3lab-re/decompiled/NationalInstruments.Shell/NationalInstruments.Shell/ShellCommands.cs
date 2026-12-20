using NationalInstruments.Shell.Resources;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public static class ShellCommands
{
	public static readonly RibbonCommand Close = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.Close, typeof(ShellCommands), "Images/bp_close_32x32.png", "Images/Close_16x16.png");

	public static readonly RibbonCommand CloseAll = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.CloseAll, typeof(ShellCommands), "Images/bp_close_32x32.png", "Images/CloseAll_16x16.png");

	public static readonly RibbonCommand CloseAllButCurrent = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.CloseAllButCurrent, typeof(ShellCommands), "Images/bp_close_32x32.png", "Images/CloseAllButCurrent_16x16.png");

	public static readonly RibbonCommand Exit = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.Exit, typeof(ShellCommands), "Images/exit32x32.png", "Images/exit16x16.png");

	public static readonly RibbonCommand Open = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.Open, typeof(ShellCommands), "Images/OpenDocument_32x32.png", "Images/openFile.png");

	public static readonly RibbonCommand ImportDocument = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ImportDocument, typeof(ShellCommands), "Images/openFile.png", "Images/openFile.png");

	public static readonly RibbonCommand SaveAll = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.SaveAll, typeof(ShellCommands), "Images/SaveAll_32x32.png", "Images/SaveAll_16x16.png");

	public static readonly RibbonCommand OpenProject = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ProjectOpen, typeof(ShellCommands), "Images/bp_openproject_32x32.png", "Images/bp_openproject_32x32.png");

	public static readonly RibbonCommand NewProject = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ProjectNew, typeof(ShellCommands), "Images/NewProject_32x32.png", "Images/NewProject_16x16.png");

	public static readonly RibbonCommand CloseProject = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ProjectClose, typeof(ShellCommands), "Images/CloseProject_32x32.png", "Images/CloseProject_16x16.png");

	public static readonly RibbonCommand SaveProject = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ProjectSave, typeof(ShellCommands), "Images/bp_saveproject_32x32.png", "Images/bp_saveproject_32x32.png");

	public static readonly RibbonCommand SaveProjectAs = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ProjectSaveAs, typeof(ShellCommands), "Images/SaveProjectAs_32x32.png", "Images/SaveProjectAs_16x16.png");

	public static readonly RibbonCommand SaveItemsInProject = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ProjectSaveItems, typeof(ShellCommands), null, null);

	public static readonly RibbonCommand ImportProject = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ProjectImportFromZip, typeof(ShellCommands), "Images/FileStorage_32x32.png", "Images/FileStorage_16x16.png");

	public static readonly RibbonCommand ExportProject = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ProjectExport, typeof(ShellCommands), "Images/bp_exportproject_32x32.png", "Images/bp_exportproject_16x16.png");

	public static readonly RibbonCommand ManageProjects = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ProjectsManage, typeof(ShellCommands), "Images/ManageProjects_32x32.png", "Images/ManageProjects_16x16.png");

	public static readonly RibbonCommand AddProjectReference = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.AddProjectReference, typeof(ShellCommands), "Images/bp_addreference_32x32.png", "Images/bp_addreference_32x32.png");

	public static readonly RibbonCommand Options = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.Options, typeof(ShellCommands), "Images/Options_32x32.png", "Images/Options.png");

	public static readonly RibbonCommand Help = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.Help, typeof(ShellCommands), null, null);

	public static readonly RibbonCommand ResetWorkspace = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.ResetWorkspace, typeof(ShellCommands), "Images/ResetWorkspace_32x32.png", "Images/ResetWorkspace_32x32.png");

	public static readonly RibbonCommand FloatActiveEditor = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.Float, typeof(ShellCommands), "Images/bp_float_16x16.png", "Images/bp_float_16x16.png");

	public static readonly RibbonCommand SplitTab = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.Split, typeof(ShellCommands), "Images/NewHorizontalTabGroup_32x32.png", "Images/NewHorizontalTabGroup_16x16.png");

	public static readonly RibbonCommand SwitchToDocument = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.SwitchTo, typeof(ShellCommands), null, null);

	public static readonly RibbonCommand NewDocument = DocumentCommands.CreateRibbonCommand(NationalInstruments.Shell.Resources.ShellCommands.New, typeof(ShellCommands), "Images/NewDocument_32x32.png", "Images/NewDocument_32x32.png");
}
