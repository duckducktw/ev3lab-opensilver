using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
public class CLRTargetGenerator : XmlModelGenerator, IModelGenerator
{
	public override void Generate(Element model, PropertyContext propertyContext)
	{
		XmlWriter.WriteStartElement("InProcessCLRTarget", "http://www.ni.com/InProcessCLRTarget.xsd");
		XmlWriter.WriteEndElement();
	}
}
