using System.Collections.Generic;
using System.ComponentModel;

namespace NationalInstruments.SourceModel.Envoys;

public interface IProjectServiceMetadataView
{
	[DefaultValue(null)]
	IEnumerable<string> ProvidedInterface { get; }

	[DefaultValue(false)]
	bool ImmediateBind { get; }

	[DefaultValue(null)]
	IEnumerable<string> BindsToKeywords { get; }

	[DefaultValue(null)]
	IEnumerable<string> ExcludingKeywords { get; }

	[DefaultValue(null)]
	IEnumerable<string> BindsToModelDefinitionType { get; }
}
