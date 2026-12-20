using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

public class X3CreateSubVIFromSelection : CreateSubVIFromSelection
{
	public X3CreateSubVIFromSelection(ICompositionHost host, ICreateSubVIFromSelectionUserInteraction userInteraction, CreateSubVIExecutionComplete operationCompleteCallback, LaunchWizard launchWizard)
		: base(host, userInteraction, operationCompleteCallback, launchWizard)
	{
	}

	protected override void ReactToTerminalCountDifference()
	{
	}

	protected override Document CreateNewDocument(string documentTypeIdentifier)
	{
		IDocumentManager exportedValue = Host.GetExportedValue<IDocumentManager>();
		return NewDocumentHelper.Create(exportedValue, documentTypeIdentifier, null, Host);
	}

	public void ExecuteEditMyBlock(WizardData wizardData)
	{
		LaunchWizard(PostWizardExecute, wizardData);
	}
}
