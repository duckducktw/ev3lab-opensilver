using System.ComponentModel.Composition;
using System.IO;
using NationalInstruments.PropertyEditing.Design;

namespace NationalInstruments.LabVIEW.VI.Designer;

[Export(typeof(IAttributeTableBuilder))]
public class SystemPropertyEditorMetadata : XmlAttributeTableBuilder
{
	private const string ResourceName = "NationalInstruments.LabVIEW.VI.Designer.Resources.SystemPropertyMetadataSL.xml";

	public override Stream OpenResourceStream()
	{
		return GetType().Assembly.GetManifestResourceStream("NationalInstruments.LabVIEW.VI.Designer.Resources.SystemPropertyMetadataSL.xml");
	}
}
