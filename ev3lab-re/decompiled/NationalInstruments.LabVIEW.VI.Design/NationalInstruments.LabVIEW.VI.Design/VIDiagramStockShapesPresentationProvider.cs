using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportMetadata("RootDiagramType", "NationalInstruments.LabVIEW.VI.Design.DataflowDiagramCanvas")]
[Export(typeof(IProvidePresentationResources))]
public class VIDiagramStockShapesPresentationProvider : PresentationResourceProvider
{
	public VIDiagramStockShapesPresentationProvider()
		: base(string.Empty, "Presentation/VIDiagramStockShapes.xaml")
	{
	}
}
