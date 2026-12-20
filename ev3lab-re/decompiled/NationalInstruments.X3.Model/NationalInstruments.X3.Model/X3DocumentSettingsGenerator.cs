using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.X3.Model;

public class X3DocumentSettingsGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/X3DocumentSettings.xsd";

	public override void Generate(Element model, PropertyContext propertyContext)
	{
		if (model is X3DocumentSettings x3DocumentSettings && (!x3DocumentSettings.ShowFileOnStartup || x3DocumentSettings.IsTeacherOnlyFile || x3DocumentSettings.IsHiddenDependency))
		{
			VisitX3DocumentSettings(x3DocumentSettings);
		}
		XmlWriter.Flush();
	}

	public void VisitX3DocumentSettings(X3DocumentSettings settings)
	{
		XmlWriter.WriteStartElement("X3DocumentSettings", "http://www.ni.com/X3DocumentSettings.xsd");
		XmlWriter.WriteAttributeString("ShowFileOnStartup", X3Serialization.Serialize(settings.ShowFileOnStartup));
		XmlWriter.WriteAttributeString("IsTeacherOnlyFile", X3Serialization.Serialize(settings.IsTeacherOnlyFile));
		XmlWriter.WriteAttributeString("IsHiddenDependency", X3Serialization.Serialize(settings.IsHiddenDependency));
		XmlWriter.WriteEndElement();
	}
}
