using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.X3.Model.ProjectOrigin;

public class ProjectOriginGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/X3ProjectOrigin.xsd";

	public override void Generate(Element model, PropertyContext propertyContext)
	{
		if (model is ProjectOriginModel)
		{
			ProjectOriginModel projectOriginModel = (ProjectOriginModel)model;
			if (projectOriginModel.Origin != null)
			{
				XmlWriter.WriteStartElement("ProjectOrigin", "http://www.ni.com/X3ProjectOrigin.xsd");
				XmlWriter.WriteAttributeString("Path", projectOriginModel.Origin);
				XmlWriter.WriteEndElement();
			}
		}
		XmlWriter.Flush();
	}
}
