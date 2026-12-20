using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.X3.Model;

public class ProjectPropertiesModelGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/X3ProjectPropertiesModel.xsd";

	public override void Generate(Element model, PropertyContext propertyContext)
	{
		if (model is ProjectPropertiesModel)
		{
			ProjectPropertiesModel projectPropertiesModel = (ProjectPropertiesModel)model;
			XmlWriter.WriteStartElement("DaisyChainMode", "http://www.ni.com/X3ProjectPropertiesModel.xsd");
			XmlWriter.WriteAttributeString("On", projectPropertiesModel.DaisyChainMode.ToString());
			XmlWriter.WriteEndElement();
		}
		XmlWriter.Flush();
	}
}
