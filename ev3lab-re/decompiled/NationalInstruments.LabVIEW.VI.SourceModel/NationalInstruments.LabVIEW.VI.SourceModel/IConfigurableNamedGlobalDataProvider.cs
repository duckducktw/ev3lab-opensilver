using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public interface IConfigurableNamedGlobalDataProvider
{
	IEnumerable<ConfigurableNamedGlobalDatum> Data { get; }
}
