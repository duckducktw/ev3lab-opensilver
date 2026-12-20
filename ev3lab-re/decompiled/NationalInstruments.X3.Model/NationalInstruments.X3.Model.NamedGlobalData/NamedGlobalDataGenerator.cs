using System.Globalization;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.X3.Model.NamedGlobalData;

public class NamedGlobalDataGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/X3NamedGlobalData.xsd";

	public override void Generate(Element model, PropertyContext propertyContext)
	{
		if (model is NamedGlobalDataModel)
		{
			VisitNamedGlobalDataModel((NamedGlobalDataModel)model);
		}
		XmlWriter.Flush();
	}

	public void VisitNamedGlobalDataModel(NamedGlobalDataModel dataModel)
	{
		XmlWriter.WriteStartElement("NamedGlobalData", "http://www.ni.com/X3NamedGlobalData.xsd");
		foreach (NamedGlobalDatum datum in dataModel.Data)
		{
			XmlWriter.WriteStartElement("Datum");
			XmlWriter.WriteAttributeString("Name", datum.Name);
			XmlWriter.WriteAttributeString("Kind", datum.DatumKind.ToString());
			XmlWriter.WriteAttributeString("Type", datum.DatumType.ToString());
			if (datum.Value != null)
			{
				XmlWriter.WriteAttributeString("Value", datum.Value);
			}
			if (datum.Undeletable)
			{
				XmlWriter.WriteAttributeString("Undeletable", true.ToString(CultureInfo.InvariantCulture));
			}
			XmlWriter.WriteEndElement();
		}
		XmlWriter.WriteEndElement();
	}
}
