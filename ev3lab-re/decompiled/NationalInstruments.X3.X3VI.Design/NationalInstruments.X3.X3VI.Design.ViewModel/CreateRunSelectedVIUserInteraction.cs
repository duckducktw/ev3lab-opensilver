using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class CreateRunSelectedVIUserInteraction : LabVIEWCreateSubVIFromSelectionUserInteraction
{
	[Import]
	public ICompositionHost Host { get; set; }

	public override MethodCall CreateMethodCall()
	{
		return null;
	}

	public override void HandleSelectionValidationIssues(List<CreateSubVIFromSelectionValidationIssue> validationIssues, ContinueCreatingSubVI continueCreatingSubVICallback)
	{
		if (validationIssues.Any())
		{
			base.HandleSelectionValidationIssues(validationIssues, continueCreatingSubVICallback);
		}
		else
		{
			continueCreatingSubVICallback(CreateSubVIFromSelectionValidationIssueResponse.CreateSubVIButDoNotReplaceOriginalCode);
		}
	}
}
