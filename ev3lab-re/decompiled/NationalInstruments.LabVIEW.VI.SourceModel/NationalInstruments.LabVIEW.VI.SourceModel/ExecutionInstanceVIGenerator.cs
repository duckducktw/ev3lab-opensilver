using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(ExecutionInstanceVIGenerator))]
public class ExecutionInstanceVIGenerator : XmlModelGenerator, IModelGenerator
{
	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void Generate(Element element, PropertyContext propertyContext)
	{
		GenerateExecutionInstanceVI((ExecutionInstanceVI)element);
		XmlWriter.Flush();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this can't be the base type")]
	public void GenerateExecutionInstanceVI(ExecutionInstanceVI vi)
	{
		XmlWriter.WriteStartElement("ExecutionInstanceVI", "http://tempuri.org/ExecutionInstanceVI.xsd");
		XmlWriter.WriteAttributeString("Name", vi.Name.ToString());
		XmlWriter.WriteEndElement();
	}
}
