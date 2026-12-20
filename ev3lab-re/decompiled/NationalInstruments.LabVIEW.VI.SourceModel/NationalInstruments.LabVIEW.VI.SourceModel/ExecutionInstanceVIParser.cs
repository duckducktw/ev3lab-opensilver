using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://tempuri.org/ExecutionInstanceVI.xsd")]
[Export(typeof(IModelParser))]
internal class ExecutionInstanceVIParser : XmlModelParser
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	protected override bool OnParse()
	{
		return false;
	}
}
