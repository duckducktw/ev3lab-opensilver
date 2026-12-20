using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Resources;

namespace NationalInstruments.SourceModel.Shell;

public static class DocumentCommands
{
	public static readonly RibbonCommand RunDocument = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.RunDocument, typeof(DocumentCommands), "Shell/Images/Run_32x32.png", "Shell/Images/Run_16x16.png");

	[Todo("steveno", "BUG! We can't put the keyboard shortcut directly in the help like this! Needs platform and other work!")]
	public static readonly RibbonCommand SaveDocument = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.SaveDocument, typeof(DocumentCommands), "Shell/Images/Save_32x32.png", "Shell/Images/Save_16x16.png", NationalInstruments.SourceModel.Resources.DocumentCommands.SaveDocument_Help);

	public static readonly RibbonCommand SaveAs = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.SaveAs, typeof(DocumentCommands), "Shell/Images/SaveAs32.png", "Shell/Images/SaveAs32.png");

	public static readonly RibbonCommand Magnify = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Magnify, typeof(DocumentCommands), "Shell/Images/bp_magnifier_32x32.png", "Shell/Images/bp_magnifier_32x32.png");

	[Todo("steveno", "BUG! We can't put the keyboard shortcut directly in the help like this! Needs platform and other work!")]
	public static readonly RibbonCommand Copy = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Copy, typeof(DocumentCommands), "Shell/Images/bp_copy_16x16.png", "Shell/Images/bp_copy_16x16.png", NationalInstruments.SourceModel.Resources.DocumentCommands.Copy_Help);

	[Todo("steveno", "BUG! We can't put the keyboard shortcut directly in the help like this! Needs platform and other work!")]
	public static readonly RibbonCommand Cut = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Cut, typeof(DocumentCommands), "Shell/Images/bp_cut_16x16.png", "Shell/Images/bp_cut_16x16.png", NationalInstruments.SourceModel.Resources.DocumentCommands.Cut_Help);

	[Todo("steveno", "BUG! We can't put the keyboard shortcut directly in the help like this! Needs platform and other work!")]
	public static readonly RibbonCommand Paste = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Paste, typeof(DocumentCommands), "Shell/Images/bp_paste_32x32.png", "Shell/Images/bp_paste_32x32.png", NationalInstruments.SourceModel.Resources.DocumentCommands.Paste_Help);

	[Todo("steveno", "BUG! We can't put the keyboard shortcut directly in the help like this! Needs platform and other work!")]
	public static readonly RibbonCommand Delete = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Delete, typeof(DocumentCommands), "Shell/Images/bp_delete_16x16.png", "Shell/Images/bp_delete_16x16.png", NationalInstruments.SourceModel.Resources.DocumentCommands.Delete_Help);

	public static readonly RibbonCommand PrintCommand = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.PrintCommand, typeof(DocumentCommands), null, null);

	public static readonly RibbonCommand MoveToFront = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.MoveToFront, typeof(DocumentCommands), "Shell/Images/bp_movetofront_16x16.png", "Shell/Images/bp_movetofront_16x16.png");

	public static readonly RibbonCommand BringForward = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.BringForward, typeof(DocumentCommands), "Shell/Images/BringForwardHS.png", "Shell/Images/BringForwardHS.png");

	public static readonly RibbonCommand MoveToBack = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.MoveToBack, typeof(DocumentCommands), "Shell/Images/bp_movetoback_16x16.png", "Shell/Images/bp_movetoback_16x16.png");

	public static readonly RibbonCommand SendBackwards = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.SendBackwards, typeof(DocumentCommands), "Shell/Images/SendBackwardHS.png", "Shell/Images/SendBackwardHS.png");

	[Todo("steveno", "BUG! We can't put the keyboard shortcut directly in the help like this! Needs platform and other work!")]
	public static readonly RibbonCommand Undo = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Undo, typeof(DocumentCommands), "Shell/Images/bp_undo_16x16.png", "Shell/Images/bp_undo_16x16.png", NationalInstruments.SourceModel.Resources.DocumentCommands.Undo_Help);

	[Todo("steveno", "BUG! We can't put the keyboard shortcut directly in the help like this! Needs platform and other work!")]
	public static readonly RibbonCommand Redo = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Redo, typeof(DocumentCommands), "Shell/Images/bp_redo_16x16.png", "Shell/Images/bp_redo_16x16.png", NationalInstruments.SourceModel.Resources.DocumentCommands.Redo_Help);

	[Todo("steveno", "BUG! We can't put the keyboard shortcut directly in the help like this! Needs platform and other work!")]
	public static readonly RibbonCommand SelectAll = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.SelectAll, typeof(DocumentCommands), "Shell/Images/SelectAll_16x16.png", "Shell/Images/SelectAll_16x16.png", NationalInstruments.SourceModel.Resources.DocumentCommands.SelectAll_Help);

	public static readonly RibbonCommand Download = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Download, typeof(DocumentCommands), null, null);

	public static readonly RibbonCommand NewTab = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.NewTab, typeof(DocumentCommands), "Shell/Images/NewTab_32x32.png", "Shell/Images/NewTab_16x16.png");

	public static readonly RibbonCommand Group = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Group, typeof(DocumentCommands), "Shell/Images/bp_group_16x16.png", "Shell/Images/bp_group_16x16.png");

	public static readonly RibbonCommand Ungroup = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Ungroup, typeof(DocumentCommands), "Shell/Images/bp_ungroup_16x16.png", "Shell/Images/bp_ungroup_16x16.png");

	public static readonly RibbonCommand EditToolCommand = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.EditToolCommand, typeof(DocumentCommands), "Shell/Images/edit.png", "Shell/Images/edit.png");

	public static readonly RibbonCommand OperateToolCommand = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.OperateToolCommand, typeof(DocumentCommands), "Shell/Images/operate.png", "Shell/Images/operate.png");

	public static readonly RibbonCommand NavigateToolCommand = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.NavigateToolCommand, typeof(DocumentCommands), "Shell/Images/navigate.png", "Shell/Images/navigate.png");

	public static readonly RibbonCommand PlacementToolCommand = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.PlacementToolCommand, typeof(DocumentCommands), "Shell/Images/placement.png", "Shell/Images/placement.png");

	public static readonly RibbonCommand DocumentToolCommand = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.DocumentToolCommand, typeof(DocumentCommands), "Shell/Images/document.png", "Shell/Images/document.png");

	public static readonly RibbonCommand MakeSpaceToolCommand = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.MakeSpaceToolCommand, typeof(DocumentCommands), "Shell/Images/document.png", "Shell/Images/document.png");

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Gridlines", Justification = "TODO")]
	public static readonly RibbonCommand ShowGridlines = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.ShowGridlines, typeof(DocumentCommands), null, null);

	public static readonly RibbonCommand ShowSnaplines = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.ShowSnaplines, typeof(DocumentCommands), null, null);

	public static readonly RibbonCommand SnapToGrid = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.SnapToGrid, typeof(DocumentCommands), "Shell/Images/bp_snaptogrid_32x32.png", "Shell/Images/bp_snaptogrid_32x32.png");

	public static readonly RibbonCommand SnapToObjects = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.SnapToObjects, typeof(DocumentCommands), "Shell/Images/bp_snaptobject_32x32.png", "Shell/Images/bp_snaptobject_32x32.png");

	public static readonly RibbonCommand CleanupDiagram = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.CleanupDiagram, typeof(DocumentCommands), "Shell/Images/bp_blockdiagram_cleanup_32x32.png", "Shell/Images/bp_blockdiagram_cleanup_32x32.png");

	public static readonly RibbonCommand ShowProperties = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.ShowProperties, typeof(DocumentCommands), "Shell/Images/ShowProperties_32x32.png", "Shell/Images/ShowProperties_32x32.png");

	public static readonly RibbonCommand OpenDocument = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.OpenDocument, typeof(DocumentCommands), "Shell/Images/OpenDocument_32x32.png", "Shell/Images/OpenDocument_32x32.png");

	public static readonly RibbonCommand DeleteDocument = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.DeleteDocument, typeof(DocumentCommands), "Shell/Images/DeleteDocument_32x32.png", "Shell/Images/DeleteDocument_16x16.png");

	public static readonly RibbonCommand RemoveFromProject = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.RemoveFromProject, typeof(DocumentCommands), "Shell/Images/RemoveFromProject_32x32.png", "Shell/Images/RemoveFromProject_32x32.png");

	public static readonly RibbonCommand NextDocumentEditor = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.NextDocumentEditor, typeof(DocumentCommands), null, null);

	public static readonly RibbonCommand ExportDocument = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.ExportDocument, typeof(DocumentCommands), "Shell/Images/ExportDocument_32x32.png", "Shell/Images/ExportDocument_16x16.png");

	public static readonly RibbonCommand MoveSelectedLeft = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.MoveSelectedLeft, typeof(DocumentCommands), null, null);

	public static readonly RibbonCommand MoveSelectedRight = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.MoveSelectedRight, typeof(DocumentCommands), null, null);

	public static readonly RibbonCommand MoveSelectedUp = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.MoveSelectedUp, typeof(DocumentCommands), null, null);

	public static readonly RibbonCommand MoveSelectedDown = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.MoveSelectedDown, typeof(DocumentCommands), null, null);

	public static readonly RibbonCommand AutoFitZoom = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.AutoFitZoom, typeof(DocumentCommands), "Shell/Images/bp_autofitzpp,_32x32.png", "Shell/Images/bp_autofitzpp,_32x32.png", NationalInstruments.SourceModel.Resources.DocumentCommands.AutoFitZoom_Help);

	public static readonly RibbonCommand Zoom100Percent = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.Zoom100Percent, typeof(DocumentCommands), "Shell/Images/bp_100percentzoom_32x32.png", "Shell/Images/bp_100percentzoom_32x32.png");

	public static readonly RibbonCommand ZoomIn = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.ZoomIn, typeof(DocumentCommands), "Shell/Images/bp_zoomin_16x16.png", "Shell/Images/bp_zoomin_16x16.png");

	public static readonly RibbonCommand ZoomOut = CreateRibbonCommand(NationalInstruments.SourceModel.Resources.DocumentCommands.ZoomOut, typeof(DocumentCommands), "Shell/Images/bp_zoomout_16x16.png", "Shell/Images/bp_zoomout_16x16.png");

	public static readonly RoutedCommand DocumentTabDoubleClick = new RoutedCommand("DocumentTabDoubleClick", typeof(DocumentCommands));

	public static RibbonCommand CreateRibbonCommand(string label, Type ownerType, string largeImageName, string smallImageName)
	{
		return CreateRibbonCommand(label, ownerType, largeImageName, smallImageName, string.Empty);
	}

	public static RibbonCommand CreateRibbonCommand(string label, Type ownerType, string largeImageName, string smallImageName, string tooltip)
	{
		RibbonCommand ribbonCommand = new RibbonCommand(label, ownerType);
		ribbonCommand.LabelTitle = label;
		ribbonCommand.ToolTipDescription = tooltip;
		if (string.IsNullOrEmpty(largeImageName))
		{
			largeImageName = "Shell/Images/placeholder_32x32.png";
			ribbonCommand.LargeImageSource = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(DocumentCommands), largeImageName);
		}
		else
		{
			ribbonCommand.LargeImageSource = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(ownerType, largeImageName);
		}
		if (string.IsNullOrEmpty(smallImageName))
		{
			smallImageName = "Shell/Images/placeholder_16x16.png";
			ribbonCommand.SmallImageSource = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(DocumentCommands), smallImageName);
		}
		else
		{
			ribbonCommand.SmallImageSource = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(ownerType, smallImageName);
		}
		return ribbonCommand;
	}
}
