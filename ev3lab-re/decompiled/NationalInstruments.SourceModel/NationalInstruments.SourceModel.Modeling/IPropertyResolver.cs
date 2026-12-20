using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Modeling;

public interface IPropertyResolver
{
	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	void ResolveProperty(PropertyIdentifier property, object value);
}
