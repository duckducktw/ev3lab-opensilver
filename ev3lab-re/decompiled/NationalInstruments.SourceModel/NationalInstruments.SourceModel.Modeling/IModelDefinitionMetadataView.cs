using System.Collections.Generic;
using System.ComponentModel;

namespace NationalInstruments.SourceModel.Modeling;

public interface IModelDefinitionMetadataView
{
	string ModelDefinitionType { get; }

	[DefaultValue(null)]
	IEnumerable<string> StaticBindingKeywords { get; }

	[DefaultValue(null)]
	IEnumerable<string> StaticTargetedKeywords { get; }
}
