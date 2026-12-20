using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class RecursionMessage : Message
{
	public List<VirtualInstrument> Cycle { get; private set; }

	public RecursionMessage(Element reportingElement, MessageSeverity severity, string category, int code, List<VirtualInstrument> cycle, params string[] arguments)
		: base(reportingElement, severity, category, code, arguments)
	{
		Cycle = cycle;
	}
}
