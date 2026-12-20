using System.ComponentModel.Composition;
using System.IO;
using NationalInstruments.PropertyEditing.Design;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

[Export(typeof(IAttributeTableBuilder))]
public class ControlsPropertyEditorMetadata : XmlAttributeTableBuilder
{
	private const string ResourceName = "NationalInstruments.Controls.LabVIEW.Design.Resources.ControlsPropertyEditorMetadataSL.xml";

	public override Stream OpenResourceStream()
	{
		return GetType().Assembly.GetManifestResourceStream("NationalInstruments.Controls.LabVIEW.Design.Resources.ControlsPropertyEditorMetadataSL.xml");
	}
}
