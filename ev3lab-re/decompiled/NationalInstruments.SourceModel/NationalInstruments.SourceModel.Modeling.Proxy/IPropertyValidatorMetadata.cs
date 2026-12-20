using System.ComponentModel;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IPropertyValidatorMetadata
{
	[DefaultValue("")]
	string ElementName { get; }

	[DefaultValue("")]
	string ElementNamespace { get; }
}
