using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[Export(typeof(IProvidePresentationResources))]
[ExportMetadata("PresentationTypes", "NationalInstruments.LabVIEW.VI.SourceModel.Primitive")]
[ExportMetadata("RootDiagramType", "NationalInstruments.LabVIEW.VI.Design.DataflowDiagramCanvas")]
public class VIDiagramPrimitivePresentationProvider : PresentationResourceProvider
{
	public VIDiagramPrimitivePresentationProvider()
		: base("Presentation/VIDiagramPrimitiveTemplates.xaml")
	{
	}
}
