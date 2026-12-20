using System.ComponentModel.Composition;
using System.IO;
using System.Reflection;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Designer;

[Export(typeof(IDesignerPaletteLoader))]
[ExportMetadata("PaletteName", "IconEditor")]
[PartCreationPolicy(CreationPolicy.Shared)]
public class DesignerPaletteLoaderIconEditor : IDesignerPaletteLoader
{
	private string ResourcePath => "NationalInstruments.LabVIEW.VI.Designer.Resources.IconPaletteControls.xml";

	private Assembly Assembly => GetType().Assembly;

	public Stream GetPaletteXMLStream()
	{
		return Assembly.GetManifestResourceStream(ResourcePath);
	}
}
