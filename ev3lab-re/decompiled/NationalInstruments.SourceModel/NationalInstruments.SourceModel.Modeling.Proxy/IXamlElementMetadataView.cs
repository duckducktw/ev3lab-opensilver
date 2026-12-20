using System.ComponentModel;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IXamlElementMetadataView
{
	[DefaultValue(null)]
	string XamlTypeName { get; }
}
