using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class CreateRunSelectedVIFromSelection : CreateSubVIFromSelection
{
	private Document _runSelected { get; set; }

	public CreateRunSelectedVIFromSelection(ICompositionHost host, ICreateSubVIFromSelectionUserInteraction userInteraction, Document runSelected)
		: base(host, userInteraction, null, null)
	{
		_runSelected = runSelected;
	}

	protected override void ReactToTerminalCountDifference()
	{
	}

	protected override Document CreateNewDocument(string documentTypeIdentifier)
	{
		return _runSelected;
	}
}
