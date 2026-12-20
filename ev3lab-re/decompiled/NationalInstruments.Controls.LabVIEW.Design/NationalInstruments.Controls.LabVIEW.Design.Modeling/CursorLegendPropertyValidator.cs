using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("CursorLegend", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class CursorLegendPropertyValidator : IPropertyValidator
{
	private const string OldCursorsPropertyName = "Cursors";

	private const string NewCursorsPropertyName = "CursorsSource";

	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RenameAttribute("Cursors", "CursorsSource");
	}
}
