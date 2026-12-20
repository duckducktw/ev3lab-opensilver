using System.ComponentModel.Composition;
using System.IO;
using System.Reflection;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design;

[ExportMetadata("PaletteName", "Panel")]
[Export(typeof(IDesignerPaletteLoader))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class DesignerPaletteLoaderPanel : IDesignerPaletteLoader
{
	private string ResourcePath => "NationalInstruments.Controls.LabVIEW.Design.Resources.PanelPaletteControls.xml";

	private Assembly Assembly => GetType().Assembly;

	public Stream GetPaletteXMLStream()
	{
		return Assembly.GetManifestResourceStream(ResourcePath);
	}
}
