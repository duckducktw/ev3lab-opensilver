using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportMetadata("ModelDefinitionType", "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
[Export(typeof(IProvidePresentationResources))]
public class VIGlobalApplicationResources : PresentationResourceProvider
{
	public VIGlobalApplicationResources()
		: base(string.Empty, "Designer/VIGlobalApplicationResources.Silverlight.xaml")
	{
	}
}
