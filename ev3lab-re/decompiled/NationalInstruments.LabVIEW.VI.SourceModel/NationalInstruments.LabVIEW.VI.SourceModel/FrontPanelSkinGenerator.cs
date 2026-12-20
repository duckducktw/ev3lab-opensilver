using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Export(typeof(FrontPanelSkinGenerator))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class FrontPanelSkinGenerator : XmlModelGenerator, IModelGenerator
{
	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[Export(typeof(FrontPanelSkinGenerator))]
	public override void Generate(Element element, PropertyContext propertyContext)
	{
		GenerateFrontPanelSkin((FrontPanelSkin)element);
		XmlWriter.Flush();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this can't be the base type")]
	public void GenerateFrontPanelSkin(FrontPanelSkin skin)
	{
		XmlWriter.WriteStartElement("FrontPanelSkin", "http://www.ni.com/FrontPanelSkin.xsd");
		XmlWriter.WriteAttributeString("Name", skin.SkinName.ToString());
		XmlWriter.WriteEndElement();
	}
}
