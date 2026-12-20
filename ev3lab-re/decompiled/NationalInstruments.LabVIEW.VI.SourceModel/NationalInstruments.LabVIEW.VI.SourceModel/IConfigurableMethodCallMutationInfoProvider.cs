using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public interface IConfigurableMethodCallMutationInfoProvider
{
	IEnumerable<ConfigurableMethodCallTerminalMutationEntry> TerminalMutationEntries { get; }
}
