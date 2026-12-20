using System.ComponentModel.Composition;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.X3.X3VI.Design;

public class CreateMyBlockUserInteraction : LabVIEWCreateSubVIFromSelectionUserInteraction
{
	[Import]
	public ICompositionHost Host { get; set; }

	public override MethodCall CreateMethodCall()
	{
		ConfigurableMethodCall configurableMethodCall = ConfigurableMethodCall.Create<ConfigurableMethodCall>(Host);
		configurableMethodCall.FreshlyCreatedMyBlock = true;
		return configurableMethodCall;
	}
}
