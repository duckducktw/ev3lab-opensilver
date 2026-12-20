using System.ComponentModel.Composition;
using System.IO;
using System.Reflection;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Designer;

[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("PaletteName", "Diagram")]
[Export(typeof(IDesignerPaletteLoader))]
public class DesignerPaletteLoaderDiagram : IDesignerPaletteLoader
{
	private string ResourcePath => "NationalInstruments.LabVIEW.VI.Designer.Resources.DiagramPaletteControls.xml";

	private Assembly Assembly => GetType().Assembly;

	public Stream GetPaletteXMLStream()
	{
		return Assembly.GetManifestResourceStream(ResourcePath);
	}
}
