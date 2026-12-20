using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.SourceModel.Aggregation;

public class DefaultTargetGenerator : XmlModelGenerator, IModelGenerator
{
	public override void Generate(Element model, PropertyContext propertyContext)
	{
		XmlWriter.WriteStartElement("DefaultTarget", "http://www.ni.com/DefaultTarget.xsd");
		XmlWriter.WriteEndElement();
	}
}
