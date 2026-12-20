using System.Collections.Generic;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model.Block;

[ExportProjectService("NationalInstruments.SourceModel.Modeling.ITerminalMapper")]
[BindsToModelDefinitionType("X3VIDocument")]
public class X3TerminalMapper : TerminalMapper
{
	public override IEnumerable<Mapping<Terminal>> MapTerminalsForRelink(IEnumerable<Terminal> fromTerminals, IEnumerable<Terminal> toTerminals)
	{
		return MapTerminalsCore(fromTerminals, toTerminals, TerminalMapperReason.Relink, requireExactMatch: true);
	}

	public override IEnumerable<Mapping<Terminal>> MapTerminalsForReplace(IEnumerable<Terminal> fromTerminals, IEnumerable<Terminal> toTerminals)
	{
		return MapTerminalsCore(fromTerminals, toTerminals, TerminalMapperReason.Replace, requireExactMatch: true);
	}
}
