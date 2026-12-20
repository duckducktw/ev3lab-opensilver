using System.Collections.Generic;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public interface ICreateSubVIFromSelectionUserInteraction
{
	MethodCall CreateMethodCall();

	void HandleSelectionValidationIssues(List<CreateSubVIFromSelectionValidationIssue> validationIssues, ContinueCreatingSubVI continueCreatingSubVICallback);
}
