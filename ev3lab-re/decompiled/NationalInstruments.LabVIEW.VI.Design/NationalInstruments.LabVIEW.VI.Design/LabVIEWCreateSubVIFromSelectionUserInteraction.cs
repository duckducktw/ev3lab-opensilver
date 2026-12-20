using System.Collections.Generic;
using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public class LabVIEWCreateSubVIFromSelectionUserInteraction : ICreateSubVIFromSelectionUserInteraction
{
	public virtual MethodCall CreateMethodCall()
	{
		return new MethodCall();
	}

	public virtual void HandleSelectionValidationIssues(List<CreateSubVIFromSelectionValidationIssue> validationIssues, ContinueCreatingSubVI continueCreatingSubVICallback)
	{
		CreateSubVIFromSelectionValidationIssueResponse createSubVIFromSelectionValidationIssueResponse = CreateSubVIFromSelectionValidationIssueResponse.ContinueCreatingSubVI;
		foreach (CreateSubVIFromSelectionValidationIssue validationIssue in validationIssues)
		{
			switch (validationIssue)
			{
			case CreateSubVIFromSelectionValidationIssue.LoopContainsDataAccessor:
				createSubVIFromSelectionValidationIssueResponse = NotifyUserOfValidationIssue("The selection contains a front panel terminal in a For Loop or While Loop. If you create a subVI from the selection, the functionality of the original VI might change. Do you want to create the subVI?", CreateSubVIFromSelectionValidationIssueResponse.ContinueCreatingSubVI, CreateSubVIFromSelectionValidationIssueResponse.CancelCreatingSubVI);
				break;
			case CreateSubVIFromSelectionValidationIssue.CaseStructureContainsIndicator:
				createSubVIFromSelectionValidationIssueResponse = NotifyUserOfValidationIssue("The selection contains an indicator terminal in a Case structure. If you create a subVI from the selection, the functionality of the original VI might change. Do you want to create the subVI?", CreateSubVIFromSelectionValidationIssueResponse.ContinueCreatingSubVI, CreateSubVIFromSelectionValidationIssueResponse.CancelCreatingSubVI);
				break;
			case CreateSubVIFromSelectionValidationIssue.CycleWouldBeCreated:
				createSubVIFromSelectionValidationIssueResponse = NotifyUserOfValidationIssue("The SubVI resulting from the selection creates cycles when dropped on the caller vi's diagram. Do you wish to just create a new VI from this selection?", CreateSubVIFromSelectionValidationIssueResponse.CreateSubVIButDoNotReplaceOriginalCode, CreateSubVIFromSelectionValidationIssueResponse.CancelCreatingSubVI);
				break;
			}
			if (createSubVIFromSelectionValidationIssueResponse == CreateSubVIFromSelectionValidationIssueResponse.CancelCreatingSubVI)
			{
				break;
			}
		}
		continueCreatingSubVICallback(createSubVIFromSelectionValidationIssueResponse);
	}

	private CreateSubVIFromSelectionValidationIssueResponse NotifyUserOfValidationIssue(string warningText, CreateSubVIFromSelectionValidationIssueResponse okayButton, CreateSubVIFromSelectionValidationIssueResponse cancelButton)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		CreateSubVIFromSelectionValidationIssueResponse result = cancelButton;
		MessageBoxResult val = NIMessageBox.Show(warningText, "Create SubVI From Selection Warning", (MessageBoxButton)1);
		if ((int)val == 1)
		{
			result = okayButton;
		}
		return result;
	}
}
