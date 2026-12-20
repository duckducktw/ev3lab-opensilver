using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Modeling;

public class PropertyResolveInfo
{
	public IPropertyResolver PropertyOwner { get; set; }

	public PropertyIdentifier Identifier { get; set; }

	public string PlaceholderValue { get; set; }
}
