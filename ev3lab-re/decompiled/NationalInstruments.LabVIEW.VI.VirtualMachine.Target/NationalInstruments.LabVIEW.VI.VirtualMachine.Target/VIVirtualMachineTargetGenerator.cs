using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class VIVirtualMachineTargetGenerator : XmlModelGenerator, IModelGenerator
{
	public override void Generate(Element model, PropertyContext propertyContext)
	{
		XmlWriter.WriteStartElement("VIVMTarget", "http://www.ni.com/VIVMTarget.xsd");
		XmlWriter.WriteEndElement();
	}
}
