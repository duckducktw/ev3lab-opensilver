using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public static class VIDiagramNodeCommands
{
	public static readonly RibbonCommand BuildArraySetBuildArrayCommand = DocumentCommands.CreateRibbonCommand("Build Array", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/BuildArray_32x32.png", "Designer/Resources/BlockDiagram/BuildArray_16x16.png");

	public static readonly RibbonCommand BuildArraySetConcatenateInputsCommand = DocumentCommands.CreateRibbonCommand("Concatenate Inputs", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/ConcatenateInputs_32x32.png", "Designer/Resources/BlockDiagram/ConcatenateInputs_16x16.png");

	public static readonly RibbonCommand StructureAutoGrowCommand = DocumentCommands.CreateRibbonCommand("Auto Grow", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/auto_grow32.png", "Designer/Resources/BlockDiagram/auto_grow16.png");

	public static readonly RibbonCommand StructureRemoveStructureCommand = DocumentCommands.CreateRibbonCommand("Remove Structure", typeof(VIDiagramNodeCommands), "Designer/Resources/RemoveWhileLoop_32x32.png", "Designer/Resources/RemoveWhileLoop_32x32.png");

	public static readonly RibbonCommand LoopAddShiftRegisterCommand = DocumentCommands.CreateRibbonCommand("Add Shift Register", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/AddShiftRegister_32x32.png", "Designer/Resources/BlockDiagram/AddShiftRegister_16x16.png");

	public static readonly RibbonCommand LoopStopIfTrueCommand = DocumentCommands.CreateRibbonCommand("Stop If True", typeof(VIDiagramNodeCommands), null, "Designer/Resources/BlockDiagram/StopIfTrue.PNG");

	public static readonly RibbonCommand LoopContinueIfTrueCommand = DocumentCommands.CreateRibbonCommand("Continue If True", typeof(VIDiagramNodeCommands), null, "Designer/Resources/BlockDiagram/ContinueIfTrue.PNG");

	public static readonly RibbonCommand WhileReplaceWithForLoopCommand = DocumentCommands.CreateRibbonCommand("Replace with For Loop", typeof(VIDiagramNodeCommands), "Designer/Resources/ReplaceWithForLoop_32x32.png", "Designer/Resources/ReplaceWithForLoop_32x32.png");

	public static readonly RibbonCommand ForReplaceWithWhileLoopCommand = DocumentCommands.CreateRibbonCommand("Replace with While Loop", typeof(VIDiagramNodeCommands), "Designer/Resources/ReplaceWithWhileLoop_32x32.png", "Designer/Resources/ReplaceWithWhileLoop_32x32.png");

	public static readonly RibbonCommand CaseAddCaseAfterCommand = DocumentCommands.CreateRibbonCommand("Add Case After", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/Case_AddCaseAfter_32x32.png", "Designer/Resources/BlockDiagram/Case_AddCaseAfter_16x16.png");

	public static readonly RibbonCommand CaseAddCaseBeforeCommand = DocumentCommands.CreateRibbonCommand("Add Case Before", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/Case_AddCaseBefore_32x32.png", "Designer/Resources/BlockDiagram/Case_AddCaseBefore_16x16.png");

	public static readonly RibbonCommand CaseDuplicateCaseCommand = DocumentCommands.CreateRibbonCommand("Duplicate Case", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/Case_DuplicateCase_32x32.png", "Designer/Resources/BlockDiagram/Case_DuplicateCase_16x16.png");

	public static readonly RibbonCommand CaseDeleteCaseCommand = DocumentCommands.CreateRibbonCommand("Delete Case", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/Case_DeleteCase_32x32.png", "Designer/Resources/BlockDiagram/Case_DeleteCase_16x16.png");

	public static readonly RibbonCommand CaseMakeDefaultCommand = DocumentCommands.CreateRibbonCommand("Make This The Default Case", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/Case_MakeDefaultCase_32x32.png", "Designer/Resources/BlockDiagram/Case_MakeDefaultCase_16x16.png");

	public static readonly RibbonCommand CaseRemoveDefaultCommand = DocumentCommands.CreateRibbonCommand("Remove Default", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/Case_RemoveDefault_32x32.png", "Designer/Resources/BlockDiagram/Case_RemoveDefault_16x16.png");

	public static readonly RibbonCommand CaseDeleteEmptyCasesCommand = DocumentCommands.CreateRibbonCommand("Remove Empty Cases", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/Case_DeleteEmptyCases_32x32.png", "Designer/Resources/BlockDiagram/Case_DeleteEmptyCases_32x32.png");

	public static readonly RibbonCommand FlatAddFrameAfterCommand = DocumentCommands.CreateRibbonCommand("Add Frame After", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/add_frame_after32.png", "Designer/Resources/BlockDiagram/add_frame_after16.png");

	public static readonly RibbonCommand FlatAddFrameBeforeCommand = DocumentCommands.CreateRibbonCommand("Add Frame Before", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/add_frame_before32.png", "Designer/Resources/BlockDiagram/add_frame_before16.png");

	public static readonly RibbonCommand FlatDeleteFrameCommand = DocumentCommands.CreateRibbonCommand("Delete Frame", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/delete_frame32.png", "Designer/Resources/BlockDiagram/delete_frame16.png");

	public static readonly RibbonCommand ShiftRegisterAddHistoryCommand = DocumentCommands.CreateRibbonCommand("Add Element", typeof(VIDiagramNodeCommands), null, null);

	public static readonly RibbonCommand ShiftRegisterRemoveHistoryCommand = DocumentCommands.CreateRibbonCommand("Remove Element", typeof(VIDiagramNodeCommands), null, null);

	public static readonly RibbonCommand ShiftRegisterConvertToTunnelsCommand = DocumentCommands.CreateRibbonCommand("Replace with Tunnels", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/convert_to_tunnel32.png", "Designer/Resources/BlockDiagram/convert_to_tunnel16.png");

	public static readonly RibbonCommand DataTerminalFindControlsCommand = DocumentCommands.CreateRibbonCommand("Find Control(s)", typeof(VIDiagramNodeCommands), "Designer/Resources/FindControls_16x16.png", "Designer/Resources/FindControls_16x16.png");

	public static readonly RibbonCommand DataTerminalFindTerminalsCommand = DocumentCommands.CreateRibbonCommand("Find Terminal Accesses", typeof(VIDiagramNodeCommands), "Designer/Resources/FindTerminals_32x32.png", "Designer/Resources/FindTerminals_16x16.png");

	public static readonly RibbonCommand DataTerminalFindDataItemCommand = DocumentCommands.CreateRibbonCommand("Find Data Item", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/find_data_item16.png", "Designer/Resources/BlockDiagram/find_data_item16.png");

	public static readonly RibbonCommand DataTerminalMakeReadCommand = DocumentCommands.CreateRibbonCommand("Read", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/DataAccessorRead_16x16.png", "Designer/Resources/BlockDiagram/DataAccessorRead_16x16.png");

	public static readonly RibbonCommand DataTerminalMakeWriteCommand = DocumentCommands.CreateRibbonCommand("Write", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/DataAccessorWrite_16x16.png", "Designer/Resources/BlockDiagram/DataAccessorWrite_16x16.png");

	public static readonly RibbonCommand DataTerminalChangeToConstantCommand = DocumentCommands.CreateRibbonCommand("Change to Constant", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/change_to_constant32.png", "Designer/Resources/BlockDiagram/change_to_constant16.png");

	public static readonly RibbonCommand DataTerminalDuplicateTerminalCommand = DocumentCommands.CreateRibbonCommand("Duplicate Terminal", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/duplicateTerminal32x32.png", "Designer/Resources/BlockDiagram/duplicateTerminal16x16.png");

	public static readonly RibbonCommand DataItemConnectorPaneCommand = DocumentCommands.CreateRibbonCommand("SubVI Connection", typeof(VIDiagramNodeCommands), "Designer/Resources/bp_editconnector_32x32.png", "Designer/Resources/bp_editconnector_16x16.png");

	public static readonly RibbonCommand DataItemDataTypeCommand = DocumentCommands.CreateRibbonCommand("Type", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/data_type32.png", "Designer/Resources/BlockDiagram/data_type32.png");

	public static readonly RibbonCommand DataItemDeleteControlOnlyCommand = DocumentCommands.CreateRibbonCommand("Delete Control but not Terminals", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/deleteControlsNotTerminals32x32.png", "Designer/Resources/BlockDiagram/deleteControlsNotTerminals16x16.png");

	public static readonly RibbonCommand DataItemDeleteTerminalsOnlyCommand = DocumentCommands.CreateRibbonCommand("Delete Terminals but not Control", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/deleteTerminalsNotControls32x32.png", "Designer/Resources/BlockDiagram/deleteTerminalsNotControls16x16.png");

	public static readonly RibbonCommand DataItemNotConnectedCommand = DocumentCommands.CreateRibbonCommand("Not Connected", typeof(VIDiagramNodeCommands), "Designer/Resources/vi_not_param_16x16.png", "Designer/Resources/vi_not_param_16x16.png");

	public static readonly RibbonCommand DataItemConnectedCommand = DocumentCommands.CreateRibbonCommand("Connected", typeof(VIDiagramNodeCommands), null, null);

	public static readonly RibbonCommand LiteralChangeToTerminalCommand = DocumentCommands.CreateRibbonCommand("Change to Terminal", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/change_to_terminal32.png", "Designer/Resources/BlockDiagram/change_to_terminal16.png");

	public static readonly RibbonCommand CommentAttachCommand = DocumentCommands.CreateRibbonCommand("Attach To...", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/attach_to32.png", "Designer/Resources/BlockDiagram/attach_to16.png");

	public static readonly RibbonCommand CommentPinCommand = DocumentCommands.CreateRibbonCommand("Pin or Unpin", typeof(VIDiagramNodeCommands), null, null);

	public static readonly RibbonCommand CommentAttachStyle = DocumentCommands.CreateRibbonCommand("Attach Style", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/attach_style32x32.png", "Designer/Resources/BlockDiagram/attach_style16x16.png");

	public static readonly RibbonCommand CommentSizeMode = DocumentCommands.CreateRibbonCommand("Size Mode", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/size_mode32x32.png", "Designer/Resources/BlockDiagram/size_mode16x16.png");

	public static readonly RibbonCommand LoopTunnelAutoIndex = DocumentCommands.CreateRibbonCommand("Auto Index", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/AutoIndexTunnel32x32.png", "Designer/Resources/BlockDiagram/AutoIndexTunnel16x16.png");

	public static readonly RibbonCommand LoopTunnelReplaceWithShiftRegister = DocumentCommands.CreateRibbonCommand("Replace with Shift Register", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/ReplaceWithShift32x32.png", "Designer/Resources/BlockDiagram/ReplaceWithShift16x16.png");

	public static readonly RibbonCommand ArrayConstantInsertBeforeElement = DocumentCommands.CreateRibbonCommand("Insert Element Before", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/ArrayConstantInsertBefore16x16.png", "Designer/Resources/BlockDiagram/ArrayConstantInsertBefore16x16.png");

	public static readonly RibbonCommand ArrayConstantInsertAfterElement = DocumentCommands.CreateRibbonCommand("Insert Element After", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/ArrayConstantInsertAfter16x16.png", "Designer/Resources/BlockDiagram/ArrayConstantInsertAfter16x16.png");

	public static readonly RibbonCommand ArrayConstantDeleteElement = DocumentCommands.CreateRibbonCommand("Delete Element", typeof(VIDiagramNodeCommands), "Designer/Resources/BlockDiagram/ArrayConstantDeleteElement16x16.png", "Designer/Resources/BlockDiagram/ArrayConstantDeleteElement16x16.png");
}
