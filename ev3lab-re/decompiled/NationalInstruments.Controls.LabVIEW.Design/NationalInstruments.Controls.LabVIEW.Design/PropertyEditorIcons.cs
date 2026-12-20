using System.ComponentModel.Composition;
using System.IO;
using NationalInstruments.PropertyEditing.Design;

namespace NationalInstruments.Controls.LabVIEW.Design;

[Export(typeof(IPropertyEditorIconLoader))]
public class PropertyEditorIcons : IPropertyEditorIconLoader
{
	private const string ResourceName = "NationalInstruments.Controls.LabVIEW.Design.Resources.PropertyEditorIcons.xml";

	public Stream GetPropertyEditorIconStream()
	{
		return GetType().Assembly.GetManifestResourceStream("NationalInstruments.Controls.LabVIEW.Design.Resources.PropertyEditorIcons.xml");
	}
}
