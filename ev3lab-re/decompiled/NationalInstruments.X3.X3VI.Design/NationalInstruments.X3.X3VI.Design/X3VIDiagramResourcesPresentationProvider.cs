using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[Export(typeof(IProvidePresentationResources))]
[ExportMetadata("RootDiagramType", "NationalInstruments.X3.X3VI.Design.X3DataflowDiagramCanvas")]
public class X3VIDiagramResourcesPresentationProvider : PresentationResourceProvider
{
	public X3VIDiagramResourcesPresentationProvider()
		: base("Presentation/X3VIDiagramResources.xaml")
	{
	}
}
